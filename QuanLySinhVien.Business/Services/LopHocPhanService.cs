using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Business.Common;
using QuanLySinhVien.DataAccess;
using QuanLySinhVien.DataAccess.Entities;

namespace QuanLySinhVien.Business.Services;

public sealed class LopHocPhanService
{
    public List<MonHoc> LayDanhSachMon()
    {
        using var db = DbContextFactory.Create();
        return db.MonHocs.AsNoTracking()
            .OrderBy(m => m.MaMon)
            .ToList();
    }

    public List<LopHocPhanRow> TimKiem(string? tuKhoa)
    {
        using var db = DbContextFactory.Create();
        IQueryable<LopHocPhan> query = db.LopHocPhans.AsNoTracking();
        var tuKhoaDaTrim = tuKhoa?.Trim();

        if (!string.IsNullOrEmpty(tuKhoaDaTrim))
        {
            query = query.Where(l => l.MaLhp.Contains(tuKhoaDaTrim)
                || l.MaMon.Contains(tuKhoaDaTrim)
                || l.MaMonNavigation.TenMon.Contains(tuKhoaDaTrim)
                || l.GiangVien.Contains(tuKhoaDaTrim));
        }

        return query.OrderBy(l => l.NamHoc)
            .ThenBy(l => l.HocKy)
            .ThenBy(l => l.MaLhp)
            .Select(l => new LopHocPhanRow
            {
                MaLhp = l.MaLhp,
                MaMon = l.MaMon,
                TenMon = l.MaMonNavigation.TenMon,
                SoTinChi = l.MaMonNavigation.SoTinChi,
                HocKy = l.HocKy,
                NamHoc = l.NamHoc,
                GiangVien = l.GiangVien,
                SiSoToiDa = l.SiSoToiDa,
                SiSoHienTai = l.SiSoHienTai
            })
            .ToList();
    }

    public void Them(LopHocPhan lopHocPhan)
    {
        ChuanHoaVaKiemTra(lopHocPhan);
        using var db = DbContextFactory.Create();
        KiemTraMonHoc(db, lopHocPhan.MaMon);

        if (db.LopHocPhans.Any(l => l.MaLhp == lopHocPhan.MaLhp))
            throw new BusinessException($"Mã lớp học phần {lopHocPhan.MaLhp} đã tồn tại.");

        lopHocPhan.SiSoHienTai = 0;
        db.LopHocPhans.Add(lopHocPhan);
        db.SaveChanges();
    }

    public void Sua(LopHocPhan lopHocPhan)
    {
        ChuanHoaVaKiemTra(lopHocPhan);
        using var db = DbContextFactory.Create();
        var lopHocPhanHienTai = db.LopHocPhans.Find(lopHocPhan.MaLhp)
            ?? throw new BusinessException("Lớp học phần không còn tồn tại. Vui lòng tải lại danh sách.");

        KiemTraMonHoc(db, lopHocPhan.MaMon);
        if (lopHocPhan.SiSoToiDa < lopHocPhanHienTai.SiSoHienTai)
            throw new BusinessException("Sĩ số tối đa không được nhỏ hơn số sinh viên đã đăng ký.");

        lopHocPhanHienTai.MaMon = lopHocPhan.MaMon;
        lopHocPhanHienTai.HocKy = lopHocPhan.HocKy;
        lopHocPhanHienTai.NamHoc = lopHocPhan.NamHoc;
        lopHocPhanHienTai.GiangVien = lopHocPhan.GiangVien;
        lopHocPhanHienTai.SiSoToiDa = lopHocPhan.SiSoToiDa;
        db.SaveChanges();
    }

    public void Xoa(string maLhp)
    {
        using var db = DbContextFactory.Create();
        var lopHocPhan = db.LopHocPhans.Find(maLhp)
            ?? throw new BusinessException("Lớp học phần không còn tồn tại. Vui lòng tải lại danh sách.");

        db.LopHocPhans.Remove(lopHocPhan);
        db.SaveChanges();
    }

    private static void KiemTraMonHoc(QuanLySinhVienDbContext db, string maMon)
    {
        if (!db.MonHocs.Any(m => m.MaMon == maMon))
            throw new BusinessException("Môn học được chọn không tồn tại.");
    }

    private static void ChuanHoaVaKiemTra(LopHocPhan lopHocPhan)
    {
        ArgumentNullException.ThrowIfNull(lopHocPhan);
        lopHocPhan.MaLhp = (lopHocPhan.MaLhp ?? "").Trim().ToUpperInvariant();
        lopHocPhan.MaMon = (lopHocPhan.MaMon ?? "").Trim();
        lopHocPhan.NamHoc = (lopHocPhan.NamHoc ?? "").Trim();
        lopHocPhan.GiangVien = (lopHocPhan.GiangVien ?? "").Trim();

        if (lopHocPhan.MaLhp.Length == 0 || lopHocPhan.MaLhp.Length > 15)
            throw new BusinessException("Mã lớp học phần không được để trống và tối đa 15 ký tự.");
        if (lopHocPhan.MaMon.Length == 0)
            throw new BusinessException("Vui lòng chọn môn học.");
        if (lopHocPhan.HocKy is < 1 or > 3)
            throw new BusinessException("Học kỳ chỉ nhận giá trị 1, 2 hoặc 3.");
        if (!Regex.IsMatch(lopHocPhan.NamHoc, @"^\d{4}-\d{4}$")
            || !int.TryParse(lopHocPhan.NamHoc[..4], out var namBatDau)
            || !int.TryParse(lopHocPhan.NamHoc[5..], out var namKetThuc)
            || namKetThuc != namBatDau + 1)
            throw new BusinessException("Năm học phải có dạng 2025-2026 (năm sau hơn năm trước 1).");
        if (lopHocPhan.GiangVien.Length == 0 || lopHocPhan.GiangVien.Length > 100)
            throw new BusinessException("Tên giảng viên không được để trống và tối đa 100 ký tự.");
        if (lopHocPhan.SiSoToiDa <= 0)
            throw new BusinessException("Sĩ số tối đa phải lớn hơn 0.");
    }
}

public sealed class LopHocPhanRow
{
    public string MaLhp { get; set; } = "";
    public string MaMon { get; set; } = "";
    public string TenMon { get; set; } = "";
    public int SoTinChi { get; set; }
    public int HocKy { get; set; }
    public string NamHoc { get; set; } = "";
    public string GiangVien { get; set; } = "";
    public int SiSoToiDa { get; set; }
    public int SiSoHienTai { get; set; }
}
