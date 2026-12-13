using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Business.Common;
using QuanLySinhVien.Business.DTOs;
using QuanLySinhVien.DataAccess;
using QuanLySinhVien.DataAccess.Entities;
using System.Text.RegularExpressions;

namespace QuanLySinhVien.Business.Services;

/// <summary>Các tiêu chí sắp xếp danh sách lớp.</summary>
public enum SapXepLop { MaLop, TenLop, Khoa, SoSinhVienGiamDan }

/// <summary>Xử lý nghiệp vụ quản lý lớp: validate, thêm, sửa, xóa, tìm kiếm.</summary>
public class LopService
{
    // ===================== TRUY VẤN (LINQ) =====================

    /// <summary>
    /// Tìm kiếm, lọc theo khoa và sắp xếp. Trả về DTO sẵn sàng hiển thị lên lưới.
    /// </summary>
    public List<LopDto> Tim(string? tuKhoa, string? maKhoa, SapXepLop sapXep)
    {
        using var db = DbContextFactory.Create();

        IQueryable<Lop> query = db.Lops.AsNoTracking();

        // LINQ - Lọc (Where): theo từ khóa (mã hoặc tên lớp) và theo khoa
        tuKhoa = tuKhoa?.Trim();
        if (!string.IsNullOrEmpty(tuKhoa))
            query = query.Where(l => l.MaLop.Contains(tuKhoa) || l.TenLop.Contains(tuKhoa));

        if (!string.IsNullOrEmpty(maKhoa))
            query = query.Where(l => l.MaKhoa == maKhoa);

        // LINQ - Sắp xếp (OrderBy / ThenBy / OrderByDescending)
        query = sapXep switch
        {
            SapXepLop.TenLop => query.OrderBy(l => l.TenLop),
            SapXepLop.Khoa => query.OrderBy(l => l.MaKhoaNavigation.TenKhoa).ThenBy(l => l.MaLop),
            SapXepLop.SoSinhVienGiamDan => query.OrderByDescending(l => l.SinhViens.Count).ThenBy(l => l.MaLop),
            _ => query.OrderBy(l => l.MaLop)
        };

        // LINQ - Chọn sang DTO, lấy thêm tên khoa và đếm số sinh viên
        return query.Select(l => new LopDto
        {
            MaLop = l.MaLop,
            TenLop = l.TenLop,
            MaKhoa = l.MaKhoa,
            TenKhoa = l.MaKhoaNavigation.TenKhoa,
            SoSinhVien = l.SinhViens.Count
        }).ToList();
    }

    /// <summary>Danh sách khoa để nạp ComboBox.</summary>
    public List<KhoaItemDto> LayDanhSachKhoa()
    {
        using var db = DbContextFactory.Create();
        return db.Khoas.AsNoTracking()
            .OrderBy(k => k.MaKhoa)
            .Select(k => new KhoaItemDto { MaKhoa = k.MaKhoa, TenKhoa = k.TenKhoa })
            .ToList();
    }

    // ===================== THÊM / SỬA / XÓA =====================

    public void Them(LopDto dto)
    {
        ChuanHoa(dto);
        using var db = DbContextFactory.Create();
        KiemTra(dto, db, laThemMoi: true);

        db.Lops.Add(new Lop
        {
            MaLop = dto.MaLop,
            TenLop = dto.TenLop,
            MaKhoa = dto.MaKhoa
        });
        db.SaveChanges();
    }

    public void Sua(LopDto dto)
    {
        ChuanHoa(dto);
        using var db = DbContextFactory.Create();

        var lop = db.Lops.Find(dto.MaLop)
            ?? throw new BusinessException("Lớp không còn tồn tại. Vui lòng tải lại danh sách.");

        KiemTra(dto, db, laThemMoi: false);

        // Không đổi mã lớp (khóa chính)
        lop.TenLop = dto.TenLop;
        lop.MaKhoa = dto.MaKhoa;
        db.SaveChanges();
    }

    public void Xoa(string maLop)
    {
        using var db = DbContextFactory.Create();

        var lop = db.Lops.Find(maLop)
            ?? throw new BusinessException("Lớp không còn tồn tại. Vui lòng tải lại danh sách.");

        // Kiểm tra trước để có thông báo rõ ràng (FK trong SQL vẫn là lớp bảo vệ cuối)
        if (db.SinhViens.Any(s => s.MaLop == maLop))
            throw new BusinessException("Không thể xóa lớp vì vẫn còn sinh viên.");

        db.Lops.Remove(lop);
        db.SaveChanges();
    }

    // ===================== CHUẨN HÓA VÀ VALIDATE =====================

    /// <summary>Cắt khoảng trắng, đổi mã thành chữ hoa trước khi kiểm tra và lưu.</summary>
    private static void ChuanHoa(LopDto dto)
    {
        dto.MaLop = (dto.MaLop ?? "").Trim().ToUpperInvariant();
        dto.TenLop = Regex.Replace((dto.TenLop ?? "").Trim(), @"\s+", " ");
        dto.MaKhoa = (dto.MaKhoa ?? "").Trim();
    }

    /// <summary>Kiểm tra dữ liệu: các quy tắc khớp với ràng buộc CHECK/UNIQUE trong database.</summary>
    private static void KiemTra(LopDto dto, QuanLySinhVienDbContext db, bool laThemMoi)
    {
        if (dto.MaLop.Length == 0)
            throw new BusinessException("Mã lớp không được để trống.");
        if (dto.MaLop.Length > 10 || !Regex.IsMatch(dto.MaLop, "^[A-Z0-9]+$"))
            throw new BusinessException("Mã lớp chỉ gồm chữ không dấu và số, tối đa 10 ký tự.");

        if (dto.TenLop.Length == 0)
            throw new BusinessException("Tên lớp không được để trống.");
        if (dto.TenLop.Length > 100)
            throw new BusinessException("Tên lớp tối đa 100 ký tự.");

        if (dto.MaKhoa.Length == 0)
            throw new BusinessException("Vui lòng chọn khoa.");
        if (!db.Khoas.Any(k => k.MaKhoa == dto.MaKhoa))
            throw new BusinessException("Khoa được chọn không tồn tại.");

        // Kiểm tra trùng (tên lớp chỉ cần không trùng trong cùng một khoa)
        if (laThemMoi && db.Lops.Any(l => l.MaLop == dto.MaLop))
            throw new BusinessException($"Mã lớp {dto.MaLop} đã tồn tại.");
        if (db.Lops.Any(l => l.MaKhoa == dto.MaKhoa && l.TenLop == dto.TenLop && l.MaLop != dto.MaLop))
            throw new BusinessException("Tên lớp đã tồn tại trong khoa này.");
    }
}
