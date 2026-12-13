using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Business.Common;
using QuanLySinhVien.Business.DTOs;
using QuanLySinhVien.DataAccess;
using QuanLySinhVien.DataAccess.Entities;

namespace QuanLySinhVien.Business.Services;

public sealed class TraCuuSinhVienService
{
    public List<KhoaTraCuuDto> LayDanhSachKhoa()
    {
        using var db = DbContextFactory.Create();
        return db.Khoas.AsNoTracking()
            .OrderBy(k => k.TenKhoa)
            .Select(k => new KhoaTraCuuDto { MaKhoa = k.MaKhoa, TenKhoa = k.TenKhoa })
            .ToList();
    }

    public List<LopTraCuuDto> LayDanhSachLop(string? maKhoa)
    {
        using var db = DbContextFactory.Create();
        var query = db.Lops.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(maKhoa))
            query = query.Where(l => l.MaKhoa == maKhoa);

        return query.OrderBy(l => l.MaLop)
            .Select(l => new LopTraCuuDto { MaLop = l.MaLop, TenLop = l.TenLop })
            .ToList();
    }

    public List<SinhVienTraCuuDto> TraCuu(TieuChiTraCuu tieuChi)
    {
        ArgumentNullException.ThrowIfNull(tieuChi);
        using var db = DbContextFactory.Create();

        IQueryable<SinhVien> sinhVienQuery = db.SinhViens.AsNoTracking();
        var maSv = tieuChi.MaSv?.Trim();
        var hoTen = tieuChi.HoTen?.Trim();

        if (!string.IsNullOrEmpty(maSv))
            sinhVienQuery = sinhVienQuery.Where(s => s.MaSv.Contains(maSv));
        if (!string.IsNullOrEmpty(hoTen))
            sinhVienQuery = sinhVienQuery.Where(s => s.HoTen.Contains(hoTen));
        if (!string.IsNullOrWhiteSpace(tieuChi.MaKhoa))
            sinhVienQuery = sinhVienQuery.Where(s => s.MaLopNavigation.MaKhoa == tieuChi.MaKhoa);
        if (!string.IsNullOrWhiteSpace(tieuChi.MaLop))
            sinhVienQuery = sinhVienQuery.Where(s => s.MaLop == tieuChi.MaLop);

        var ketQua = sinhVienQuery
            .Select(s => new SinhVienTraCuuDto
            {
                MaSv = s.MaSv,
                HoTen = s.HoTen,
                GioiTinh = s.GioiTinh,
                NgaySinh = s.NgaySinh,
                TenLop = s.MaLopNavigation.TenLop,
                TenKhoa = s.MaLopNavigation.MaKhoaNavigation.TenKhoa
            })
            .ToList();

        var maSinhViens = sinhVienQuery.Select(s => s.MaSv);
        var ketQuaDiem = db.DangKyHocPhans.AsNoTracking()
            .Where(d => d.TrangThai == "Đã đăng ký"
                && maSinhViens.Contains(d.MaSv)
                && d.Diems.Any(diem => diem.Diem4.HasValue))
            .Select(d => new
            {
                d.MaSv,
                SoTinChi = d.MaLhpNavigation.MaMonNavigation.SoTinChi,
                Diem4 = d.Diems.Where(diem => diem.Diem4.HasValue)
                    .Select(diem => diem.Diem4)
                    .FirstOrDefault()
            })
            .ToList();

        foreach (var sinhVien in ketQua)
        {
            var diemCuaSinhVien = ketQuaDiem.Where(d => d.MaSv == sinhVien.MaSv).ToList();
            sinhVien.TongTinChi = diemCuaSinhVien.Sum(d => d.SoTinChi);
            var tongTinChiCoDiem = diemCuaSinhVien
                .Where(d => d.Diem4.HasValue)
                .Sum(d => d.SoTinChi);
            sinhVien.Gpa = tongTinChiCoDiem == 0
                ? null
                : diemCuaSinhVien.Sum(d => d.SoTinChi * d.Diem4!.Value) / tongTinChiCoDiem;
            sinhVien.XepLoai = XepLoaiHelper.TinhXepLoai(sinhVien.Gpa);
        }

        if (!string.IsNullOrWhiteSpace(tieuChi.XepLoai))
            ketQua = ketQua.Where(s => s.XepLoai == tieuChi.XepLoai).ToList();

        return tieuChi.SapXep switch
        {
            KieuSapXep.GpaTangDan => ketQua.OrderBy(s => s.Gpa.HasValue ? 0 : 1)
                .ThenBy(s => s.Gpa).ThenBy(s => s.MaSv).ToList(),
            KieuSapXep.TenAZ => ketQua.OrderBy(s => s.HoTen).ThenBy(s => s.MaSv).ToList(),
            KieuSapXep.TenZA => ketQua.OrderByDescending(s => s.HoTen).ThenBy(s => s.MaSv).ToList(),
            _ => ketQua.OrderBy(s => s.Gpa.HasValue ? 0 : 1)
                .ThenByDescending(s => s.Gpa).ThenBy(s => s.MaSv).ToList()
        };
    }
}

public sealed class KhoaTraCuuDto
{
    public string MaKhoa { get; set; } = "";
    public string TenKhoa { get; set; } = "";
}

public sealed class LopTraCuuDto
{
    public string MaLop { get; set; } = "";
    public string TenLop { get; set; } = "";
}
