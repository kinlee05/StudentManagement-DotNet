using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Business.DTOs;
using QuanLySinhVien.DataAccess;

namespace QuanLySinhVien.Business.Services;

/// <summary>Các thống kê, báo cáo: GPA theo lớp, phổ điểm, tỉ lệ xếp loại, top sinh viên.</summary>
public class ThongKeService
{
    private const string DaDangKy = "Đã đăng ký";

    private static readonly string[] ThuTuDiemChu = { "A", "B+", "B", "C+", "C", "D+", "D", "F" };
    private static readonly string[] KhoangDiemThang10 =
        { "8.5 – 10", "8.0 – 8.4", "7.0 – 7.9", "6.5 – 6.9", "5.5 – 6.4", "5.0 – 5.4", "4.0 – 4.9", "dưới 4.0" };
    private static readonly string[] ThuTuXepLoai = { "Xuất sắc", "Giỏi", "Khá", "Trung bình", "Yếu" };

    private readonly GpaService _gpaService = new();

    /// <summary>GPA trung bình, cao nhất, thấp nhất của từng lớp (chỉ tính sinh viên đã có điểm).</summary>
    public List<ThongKeLopDto> GpaTheoLop()
    {
        return _gpaService.LayGpaTatCa()
            .Where(s => s.Gpa != null)
            .GroupBy(s => new { s.MaLop, s.TenLop })               // LINQ: nhóm theo lớp
            .Select(g => new ThongKeLopDto
            {
                MaLop = g.Key.MaLop,
                TenLop = g.Key.TenLop,
                SoSinhVien = g.Count(),
                GpaTrungBinh = Math.Round(g.Average(s => s.Gpa!.Value), 2, MidpointRounding.AwayFromZero),
                GpaCaoNhat = g.Max(s => s.Gpa!.Value),
                GpaThapNhat = g.Min(s => s.Gpa!.Value)
            })
            .OrderByDescending(x => x.GpaTrungBinh).ThenBy(x => x.MaLop)
            .ToList();
    }

    /// <summary>
    /// Phổ điểm: số lượt điểm theo từng điểm chữ. hocKy = null nghĩa là tất cả học kỳ.
    /// Luôn trả về đủ 8 mức điểm (mức không có ai thì số lượng 0).
    /// </summary>
    public List<PhoDiemDto> PhoDiem(int? hocKy, string? namHoc)
    {
        using var db = DbContextFactory.Create();

        // LINQ: nối 3 bảng, lọc, nhóm theo điểm chữ rồi đếm
        var dem = (from d in db.DangKyHocPhans.AsNoTracking()
                   join l in db.LopHocPhans on d.MaLhp equals l.MaLhp
                   join diem in db.Diems on d.MaDk equals diem.MaDk
                   where d.TrangThai == DaDangKy && diem.DiemChu != null
                         && (hocKy == null || (l.HocKy == hocKy && l.NamHoc == namHoc))
                   group diem by diem.DiemChu into g
                   select new { DiemChu = g.Key, SoLuong = g.Count() })
                  .ToDictionary(x => x.DiemChu!, x => x.SoLuong);

        int tong = dem.Values.Sum();

        return ThuTuDiemChu.Select((chu, i) => new PhoDiemDto
        {
            DiemChu = chu,
            KhoangDiem = KhoangDiemThang10[i],
            SoLuong = dem.GetValueOrDefault(chu),
            TyLe = tong == 0 ? 0 : Math.Round(dem.GetValueOrDefault(chu) * 100m / tong, 1)
        }).ToList();
    }

    /// <summary>Tỉ lệ xếp loại theo GPA. Trả thêm số sinh viên chưa có điểm (không tính vào tỉ lệ).</summary>
    public (List<XepLoaiDto> Dong, int ChuaCoDiem) TiLeXepLoai()
    {
        var tatCa = _gpaService.LayGpaTatCa();
        var coDiem = tatCa.Where(s => s.Gpa != null).ToList();

        var dem = coDiem.GroupBy(s => s.XepLoai).ToDictionary(g => g.Key, g => g.Count());   // LINQ: nhóm
        int tong = coDiem.Count;

        var dong = ThuTuXepLoai.Select(x => new XepLoaiDto
        {
            XepLoai = x,
            SoSinhVien = dem.GetValueOrDefault(x),
            TyLe = tong == 0 ? 0 : Math.Round(dem.GetValueOrDefault(x) * 100m / tong, 1)
        }).ToList();

        return (dong, tatCa.Count - tong);
    }

    /// <summary>Top N sinh viên có GPA cao nhất, có thể lọc theo lớp.</summary>
    public List<TopSinhVienDto> TopSinhVien(int soLuong, string? maLop)
    {
        var ds = _gpaService.LayGpaTatCa().Where(s => s.Gpa != null);

        if (!string.IsNullOrEmpty(maLop))
            ds = ds.Where(s => s.MaLop == maLop);

        return ds
            .OrderByDescending(s => s.Gpa)
            .ThenByDescending(s => s.TongTinChi)
            .ThenBy(s => s.MaSv)
            .Take(soLuong)
            .Select((s, i) => new TopSinhVienDto
            {
                Hang = i + 1,
                MaSv = s.MaSv,
                HoTen = s.HoTen,
                TenLop = s.TenLop,
                TongTinChi = s.TongTinChi,
                Gpa = s.Gpa!.Value,
                XepLoai = s.XepLoai
            })
            .ToList();
    }
}