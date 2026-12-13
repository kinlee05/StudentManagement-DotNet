using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Business.Common;
using QuanLySinhVien.Business.DTOs;
using QuanLySinhVien.DataAccess;
using QuanLySinhVien.DataAccess.Entities;
using System.Text.RegularExpressions;

namespace QuanLySinhVien.Business.Services;

/// <summary>Các tiêu chí sắp xếp danh sách khoa.</summary>
public enum SapXepKhoa { MaKhoa, TenKhoa, SoLopGiamDan }

/// <summary>Xử lý nghiệp vụ quản lý khoa: validate, thêm, sửa, xóa, tìm kiếm.</summary>
public class KhoaService
{
    // ===================== TRUY VẤN (LINQ) =====================

    /// <summary>Tìm kiếm và sắp xếp. Trả về DTO sẵn sàng hiển thị lên lưới.</summary>
    public List<KhoaDto> Tim(string? tuKhoa, SapXepKhoa sapXep)
    {
        using var db = DbContextFactory.Create();

        IQueryable<Khoa> query = db.Khoas.AsNoTracking();

        // LINQ - Lọc (Where): theo mã hoặc tên khoa
        tuKhoa = tuKhoa?.Trim();
        if (!string.IsNullOrEmpty(tuKhoa))
            query = query.Where(k => k.MaKhoa.Contains(tuKhoa) || k.TenKhoa.Contains(tuKhoa));

        // LINQ - Sắp xếp (OrderBy / OrderByDescending)
        query = sapXep switch
        {
            SapXepKhoa.TenKhoa => query.OrderBy(k => k.TenKhoa),
            SapXepKhoa.SoLopGiamDan => query.OrderByDescending(k => k.Lops.Count).ThenBy(k => k.MaKhoa),
            _ => query.OrderBy(k => k.MaKhoa)
        };

        // LINQ - Chọn sang DTO, đếm số lớp của từng khoa
        return query.Select(k => new KhoaDto
        {
            MaKhoa = k.MaKhoa,
            TenKhoa = k.TenKhoa,
            SoLop = k.Lops.Count
        }).ToList();
    }

    // ===================== THÊM / SỬA / XÓA =====================

    public void Them(KhoaDto dto)
    {
        ChuanHoa(dto);
        using var db = DbContextFactory.Create();
        KiemTra(dto, db, laThemMoi: true);

        db.Khoas.Add(new Khoa
        {
            MaKhoa = dto.MaKhoa,
            TenKhoa = dto.TenKhoa
        });
        db.SaveChanges();
    }

    public void Sua(KhoaDto dto)
    {
        ChuanHoa(dto);
        using var db = DbContextFactory.Create();

        var khoa = db.Khoas.Find(dto.MaKhoa)
            ?? throw new BusinessException("Khoa không còn tồn tại. Vui lòng tải lại danh sách.");

        KiemTra(dto, db, laThemMoi: false);

        // Không đổi mã khoa (khóa chính)
        khoa.TenKhoa = dto.TenKhoa;
        db.SaveChanges();
    }

    public void Xoa(string maKhoa)
    {
        using var db = DbContextFactory.Create();

        var khoa = db.Khoas.Find(maKhoa)
            ?? throw new BusinessException("Khoa không còn tồn tại. Vui lòng tải lại danh sách.");

        // Kiểm tra trước để có thông báo rõ ràng (FK trong SQL vẫn là lớp bảo vệ cuối)
        if (db.Lops.Any(l => l.MaKhoa == maKhoa))
            throw new BusinessException("Không thể xóa khoa vì vẫn còn lớp thuộc khoa này.");

        db.Khoas.Remove(khoa);
        db.SaveChanges();
    }

    // ===================== CHUẨN HÓA VÀ VALIDATE =====================

    /// <summary>Cắt khoảng trắng, đổi mã thành chữ hoa trước khi kiểm tra và lưu.</summary>
    private static void ChuanHoa(KhoaDto dto)
    {
        dto.MaKhoa = (dto.MaKhoa ?? "").Trim().ToUpperInvariant();
        dto.TenKhoa = Regex.Replace((dto.TenKhoa ?? "").Trim(), @"\s+", " ");
    }

    /// <summary>Kiểm tra dữ liệu: các quy tắc khớp với ràng buộc CHECK/UNIQUE trong database.</summary>
    private static void KiemTra(KhoaDto dto, QuanLySinhVienDbContext db, bool laThemMoi)
    {
        if (dto.MaKhoa.Length == 0)
            throw new BusinessException("Mã khoa không được để trống.");
        if (dto.MaKhoa.Length > 10 || !Regex.IsMatch(dto.MaKhoa, "^[A-Z0-9]+$"))
            throw new BusinessException("Mã khoa chỉ gồm chữ không dấu và số, tối đa 10 ký tự.");

        if (dto.TenKhoa.Length == 0)
            throw new BusinessException("Tên khoa không được để trống.");
        if (dto.TenKhoa.Length > 100)
            throw new BusinessException("Tên khoa tối đa 100 ký tự.");

        // Kiểm tra trùng
        if (laThemMoi && db.Khoas.Any(k => k.MaKhoa == dto.MaKhoa))
            throw new BusinessException($"Mã khoa {dto.MaKhoa} đã tồn tại.");
        if (db.Khoas.Any(k => k.TenKhoa == dto.TenKhoa && k.MaKhoa != dto.MaKhoa))
            throw new BusinessException("Tên khoa đã được dùng cho khoa khác.");
    }
}
