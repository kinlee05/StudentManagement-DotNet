using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Business.Common;
using QuanLySinhVien.Business.DTOs;
using QuanLySinhVien.DataAccess;
using QuanLySinhVien.DataAccess.Entities;
using System.Text.RegularExpressions;

namespace QuanLySinhVien.Business.Services;

/// <summary>Các tiêu chí sắp xếp danh sách môn học.</summary>
public enum SapXepMonHoc { MaMon, TenMon, SoTinChiGiamDan }

/// <summary>Xử lý nghiệp vụ quản lý môn học: validate, thêm, sửa, xóa, tìm kiếm.</summary>
public class MonHocService
{
    /// <summary>Giới hạn số tín chỉ, khớp với ràng buộc CK_MonHoc_SoTinChi trong database.</summary>
    public const int SoTinChiToiThieu = 1;
    public const int SoTinChiToiDa = 10;

    // ===================== TRUY VẤN (LINQ) =====================

    /// <summary>
    /// Tìm kiếm, lọc theo số tín chỉ và sắp xếp. Trả về DTO sẵn sàng hiển thị lên lưới.
    /// </summary>
    public List<MonHocDto> Tim(string? tuKhoa, int? soTinChi, SapXepMonHoc sapXep)
    {
        using var db = DbContextFactory.Create();

        IQueryable<MonHoc> query = db.MonHocs.AsNoTracking();

        // LINQ - Lọc (Where): theo từ khóa (mã hoặc tên môn) và theo số tín chỉ
        tuKhoa = tuKhoa?.Trim();
        if (!string.IsNullOrEmpty(tuKhoa))
            query = query.Where(m => m.MaMon.Contains(tuKhoa) || m.TenMon.Contains(tuKhoa));

        if (soTinChi.HasValue)
            query = query.Where(m => m.SoTinChi == soTinChi.Value);

        // LINQ - Sắp xếp (OrderBy / OrderByDescending / ThenBy)
        query = sapXep switch
        {
            SapXepMonHoc.TenMon => query.OrderBy(m => m.TenMon),
            SapXepMonHoc.SoTinChiGiamDan => query.OrderByDescending(m => m.SoTinChi).ThenBy(m => m.MaMon),
            _ => query.OrderBy(m => m.MaMon)
        };

        // LINQ - Chọn sang DTO, đếm số lớp học phần đã mở của từng môn
        return query.Select(m => new MonHocDto
        {
            MaMon = m.MaMon,
            TenMon = m.TenMon,
            SoTinChi = m.SoTinChi,
            SoLopHocPhan = m.LopHocPhans.Count
        }).ToList();
    }

    // ===================== THÊM / SỬA / XÓA =====================

    public void Them(MonHocDto dto)
    {
        ChuanHoa(dto);
        using var db = DbContextFactory.Create();
        KiemTra(dto, db, laThemMoi: true);

        db.MonHocs.Add(new MonHoc
        {
            MaMon = dto.MaMon,
            TenMon = dto.TenMon,
            SoTinChi = dto.SoTinChi
        });
        db.SaveChanges();
    }

    public void Sua(MonHocDto dto)
    {
        ChuanHoa(dto);
        using var db = DbContextFactory.Create();

        var mon = db.MonHocs.Find(dto.MaMon)
            ?? throw new BusinessException("Môn học không còn tồn tại. Vui lòng tải lại danh sách.");

        KiemTra(dto, db, laThemMoi: false);

        // Không đổi mã môn (khóa chính)
        mon.TenMon = dto.TenMon;
        mon.SoTinChi = dto.SoTinChi;
        db.SaveChanges();
    }

    public void Xoa(string maMon)
    {
        using var db = DbContextFactory.Create();

        var mon = db.MonHocs.Find(maMon)
            ?? throw new BusinessException("Môn học không còn tồn tại. Vui lòng tải lại danh sách.");

        // Kiểm tra trước để có thông báo rõ ràng (FK trong SQL vẫn là lớp bảo vệ cuối)
        if (db.LopHocPhans.Any(l => l.MaMon == maMon))
            throw new BusinessException("Không thể xóa môn học vì đã có lớp học phần.");

        db.MonHocs.Remove(mon);
        db.SaveChanges();
    }

    // ===================== CHUẨN HÓA VÀ VALIDATE =====================

    /// <summary>Cắt khoảng trắng, đổi mã thành chữ hoa trước khi kiểm tra và lưu.</summary>
    private static void ChuanHoa(MonHocDto dto)
    {
        dto.MaMon = (dto.MaMon ?? "").Trim().ToUpperInvariant();
        dto.TenMon = Regex.Replace((dto.TenMon ?? "").Trim(), @"\s+", " ");
    }

    /// <summary>Kiểm tra dữ liệu: các quy tắc khớp với ràng buộc CHECK/UNIQUE trong database.</summary>
    private static void KiemTra(MonHocDto dto, QuanLySinhVienDbContext db, bool laThemMoi)
    {
        if (dto.MaMon.Length == 0)
            throw new BusinessException("Mã môn không được để trống.");
        if (dto.MaMon.Length > 10 || !Regex.IsMatch(dto.MaMon, "^[A-Z0-9]+$"))
            throw new BusinessException("Mã môn chỉ gồm chữ không dấu và số, tối đa 10 ký tự.");

        if (dto.TenMon.Length == 0)
            throw new BusinessException("Tên môn không được để trống.");
        if (dto.TenMon.Length > 100)
            throw new BusinessException("Tên môn tối đa 100 ký tự.");

        if (dto.SoTinChi < SoTinChiToiThieu || dto.SoTinChi > SoTinChiToiDa)
            throw new BusinessException($"Số tín chỉ phải từ {SoTinChiToiThieu} đến {SoTinChiToiDa}.");

        // Kiểm tra trùng
        if (laThemMoi && db.MonHocs.Any(m => m.MaMon == dto.MaMon))
            throw new BusinessException($"Mã môn {dto.MaMon} đã tồn tại.");
        if (db.MonHocs.Any(m => m.TenMon == dto.TenMon && m.MaMon != dto.MaMon))
            throw new BusinessException("Tên môn học đã được dùng cho môn khác.");
    }
}
