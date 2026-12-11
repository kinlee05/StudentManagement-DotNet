using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Business.Common;
using QuanLySinhVien.Business.DTOs;
using QuanLySinhVien.DataAccess;
using QuanLySinhVien.DataAccess.Entities;
using System.Text.RegularExpressions;

namespace QuanLySinhVien.Business.Services;

/// <summary>Các tiêu chí sắp xếp danh sách sinh viên.</summary>
public enum SapXepSinhVien { MaSv, HoTen, Lop, NgaySinh }

/// <summary>Xử lý nghiệp vụ quản lý sinh viên: validate, thêm, sửa, xóa, tìm kiếm.</summary>
public class SinhVienService
{
    private static readonly DateOnly NgaySinhMin = new(1960, 1, 1);
    private static readonly DateOnly NgaySinhMax = new(2012, 12, 31);

    // ===================== TRUY VẤN (LINQ) =====================

    /// <summary>
    /// Tìm kiếm, lọc theo lớp và sắp xếp. Trả về DTO sẵn sàng hiển thị lên lưới.
    /// </summary>
    public List<SinhVienDto> Tim(string? tuKhoa, string? maLop, SapXepSinhVien sapXep)
    {
        using var db = DbContextFactory.Create();

        IQueryable<SinhVien> query = db.SinhViens.AsNoTracking();

        // LINQ - Lọc: theo từ khóa (mã hoặc họ tên) và theo lớp
        tuKhoa = tuKhoa?.Trim();
        if (!string.IsNullOrEmpty(tuKhoa))
            query = query.Where(s => s.MaSv.Contains(tuKhoa) || s.HoTen.Contains(tuKhoa));

        if (!string.IsNullOrEmpty(maLop))
            query = query.Where(s => s.MaLop == maLop);

        // LINQ - Sắp xếp
        query = sapXep switch
        {
            SapXepSinhVien.HoTen => query.OrderBy(s => s.HoTen),
            SapXepSinhVien.Lop => query.OrderBy(s => s.MaLopNavigation.TenLop).ThenBy(s => s.MaSv),
            SapXepSinhVien.NgaySinh => query.OrderByDescending(s => s.NgaySinh),
            _ => query.OrderBy(s => s.MaSv)
        };

        // LINQ - Chọn/chuyển đổi sang DTO, lấy thêm tên lớp và tên khoa (truy vấn 3 bảng)
        return query.Select(s => new SinhVienDto
        {
            MaSv = s.MaSv,
            HoTen = s.HoTen,
            NgaySinh = s.NgaySinh,
            GioiTinh = s.GioiTinh,
            Email = s.Email,
            MaLop = s.MaLop,
            TenLop = s.MaLopNavigation.TenLop,
            TenKhoa = s.MaLopNavigation.MaKhoaNavigation.TenKhoa
        }).ToList();
    }

    /// <summary>Danh sách lớp để nạp ComboBox.</summary>
    public List<LopItemDto> LayDanhSachLop()
    {
        using var db = DbContextFactory.Create();
        return db.Lops.AsNoTracking()
            .OrderBy(l => l.MaLop)
            .Select(l => new LopItemDto { MaLop = l.MaLop, TenLop = l.TenLop })
            .ToList();
    }

    // ===================== THÊM / SỬA / XÓA =====================

    public void Them(SinhVienDto dto)
    {
        ChuanHoa(dto);
        using var db = DbContextFactory.Create();
        KiemTra(dto, db, laThemMoi: true);

        db.SinhViens.Add(new SinhVien
        {
            MaSv = dto.MaSv,
            HoTen = dto.HoTen,
            NgaySinh = dto.NgaySinh,
            GioiTinh = dto.GioiTinh,
            Email = dto.Email,
            MaLop = dto.MaLop
        });
        db.SaveChanges();
    }

    public void Sua(SinhVienDto dto)
    {
        ChuanHoa(dto);
        using var db = DbContextFactory.Create();

        var sv = db.SinhViens.Find(dto.MaSv)
            ?? throw new BusinessException("Sinh viên không còn tồn tại. Vui lòng tải lại danh sách.");

        KiemTra(dto, db, laThemMoi: false);

        // Không đổi mã SV (khóa chính)
        sv.HoTen = dto.HoTen;
        sv.NgaySinh = dto.NgaySinh;
        sv.GioiTinh = dto.GioiTinh;
        sv.Email = dto.Email;
        sv.MaLop = dto.MaLop;
        db.SaveChanges();
    }

    public void Xoa(string maSv)
    {
        using var db = DbContextFactory.Create();

        var sv = db.SinhViens.Find(maSv)
            ?? throw new BusinessException("Sinh viên không còn tồn tại. Vui lòng tải lại danh sách.");

        // Kiểm tra trước để có thông báo rõ ràng (FK trong SQL vẫn là lớp bảo vệ cuối)
        if (db.DangKyHocPhans.Any(d => d.MaSv == maSv))
            throw new BusinessException("Không thể xóa sinh viên vì đã có đăng ký học phần.");

        db.SinhViens.Remove(sv);
        db.SaveChanges();
    }

    // ===================== CHUẨN HÓA VÀ VALIDATE =====================

    /// <summary>Cắt khoảng trắng, chuẩn hóa chữ hoa/thường trước khi kiểm tra và lưu.</summary>
    private static void ChuanHoa(SinhVienDto dto)
    {
        dto.MaSv = (dto.MaSv ?? "").Trim().ToUpperInvariant();
        dto.HoTen = Regex.Replace((dto.HoTen ?? "").Trim(), @"\s+", " ");
        dto.GioiTinh = (dto.GioiTinh ?? "").Trim();
        dto.Email = (dto.Email ?? "").Trim().ToLowerInvariant();
        dto.MaLop = (dto.MaLop ?? "").Trim();
    }

    /// <summary>Kiểm tra dữ liệu: các quy tắc khớp với ràng buộc CHECK/UNIQUE trong database.</summary>
    private static void KiemTra(SinhVienDto dto, QuanLySinhVienDbContext db, bool laThemMoi)
    {
        if (dto.MaSv.Length == 0)
            throw new BusinessException("Mã sinh viên không được để trống.");
        if (dto.MaSv.Length > 10 || !Regex.IsMatch(dto.MaSv, "^[A-Z0-9]+$"))
            throw new BusinessException("Mã sinh viên chỉ gồm chữ không dấu và số, tối đa 10 ký tự.");

        if (dto.HoTen.Length == 0)
            throw new BusinessException("Họ tên không được để trống.");
        if (dto.HoTen.Length > 100)
            throw new BusinessException("Họ tên tối đa 100 ký tự.");

        if (dto.NgaySinh < NgaySinhMin || dto.NgaySinh > NgaySinhMax)
            throw new BusinessException("Ngày sinh phải từ 01/01/1960 đến 31/12/2012.");

        if (dto.GioiTinh != "Nam" && dto.GioiTinh != "Nữ")
            throw new BusinessException("Vui lòng chọn giới tính Nam hoặc Nữ.");

        if (dto.Email.Length == 0)
            throw new BusinessException("Email không được để trống.");
        if (dto.Email.Length > 100 ||
            !Regex.IsMatch(dto.Email, @"^[A-Za-z0-9._%+\-]+@[A-Za-z0-9\-]+(\.[A-Za-z0-9\-]+)+$"))
            throw new BusinessException("Email không đúng định dạng (ví dụ: ten@truong.edu.vn).");

        if (dto.MaLop.Length == 0)
            throw new BusinessException("Vui lòng chọn lớp.");
        if (!db.Lops.Any(l => l.MaLop == dto.MaLop))
            throw new BusinessException("Lớp được chọn không tồn tại.");

        // Kiểm tra trùng
        if (laThemMoi && db.SinhViens.Any(s => s.MaSv == dto.MaSv))
            throw new BusinessException($"Mã sinh viên {dto.MaSv} đã tồn tại.");
        if (db.SinhViens.Any(s => s.Email == dto.Email && s.MaSv != dto.MaSv))
            throw new BusinessException("Email này đã được sinh viên khác sử dụng.");
    }
}