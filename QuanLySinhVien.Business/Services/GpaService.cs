using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Business.Common;
using QuanLySinhVien.Business.DTOs;
using QuanLySinhVien.DataAccess;

namespace QuanLySinhVien.Business.Services;

/// <summary>Tính GPA và lập bảng điểm sinh viên.</summary>
public class GpaService
{
    private const string DaDangKy = "Đã đăng ký";

    /// <summary>
    /// Bảng điểm và GPA của một sinh viên.
    /// Chỉ tính đăng ký còn hiệu lực và đã có tổng kết; mỗi môn chỉ tính một lần (học lại lấy lần điểm hệ 4 cao nhất).
    /// GPA = Σ(điểm hệ 4 × số tín chỉ) / Σ(số tín chỉ).
    /// </summary>
    public BangDiemSinhVienDto LayBangDiem(string maSv)
    {
        using var db = DbContextFactory.Create();

        // LINQ: nối 4 bảng Đăng ký, Lớp học phần, Môn học, Điểm
        var rows = (from d in db.DangKyHocPhans.AsNoTracking()
                    join l in db.LopHocPhans on d.MaLhp equals l.MaLhp
                    join m in db.MonHocs on l.MaMon equals m.MaMon
                    join diem in db.Diems on d.MaDk equals diem.MaDk
                    where d.MaSv == maSv && d.TrangThai == DaDangKy && diem.DiemTongKet != null
                    select new
                    {
                        d.MaDk,
                        m.MaMon,
                        m.TenMon,
                        m.SoTinChi,
                        l.HocKy,
                        l.NamHoc,
                        d.NgayDangKy,
                        TongKet = diem.DiemTongKet!.Value,
                        Chu = diem.DiemChu!,
                        He4 = diem.Diem4!.Value
                    }).ToList();

        // LINQ: nhóm theo môn, mỗi môn chọn đúng một lần được tính
        // (điểm hệ 4 cao nhất; đồng điểm thì tổng kết cao hơn, rồi lần đăng ký mới hơn)
        var lanDuocTinh = rows
            .GroupBy(r => r.MaMon)
            .Select(g => g.OrderByDescending(r => r.He4)
                          .ThenByDescending(r => r.TongKet)
                          .ThenByDescending(r => r.NgayDangKy)
                          .First().MaDk)
            .ToHashSet();

        var duocTinh = rows.Where(r => lanDuocTinh.Contains(r.MaDk)).ToList();

        // LINQ: tổng hợp
        int tongTinChi = duocTinh.Sum(r => r.SoTinChi);
        decimal tongDiem = duocTinh.Sum(r => r.He4 * r.SoTinChi);
        decimal gpa = tongTinChi == 0
            ? 0
            : Math.Round(tongDiem / tongTinChi, 2, MidpointRounding.AwayFromZero);

        return new BangDiemSinhVienDto
        {
            TongTinChi = tongTinChi,
            Gpa = gpa,
            XepLoai = tongTinChi == 0 ? "" : DiemHelper.XepLoai(gpa),
            CacMon = rows
                .OrderBy(r => r.NamHoc).ThenBy(r => r.HocKy).ThenBy(r => r.TenMon)
                .Select(r => new DiemMonDto
                {
                    HocKy = r.HocKy,
                    NamHoc = r.NamHoc,
                    TenMon = r.TenMon,
                    SoTinChi = r.SoTinChi,
                    DiemTongKet = r.TongKet,
                    DiemChu = r.Chu,
                    Diem4 = r.He4,
                    TinhGpa = lanDuocTinh.Contains(r.MaDk)
                })
                .ToList()
        };
    }
    public List<GpaSinhVienDto> LayGpaTatCa()
    {
        using var db = DbContextFactory.Create();

        var dsSv = db.SinhViens.AsNoTracking()
            .OrderBy(s => s.MaSv)
            .Select(s => new { s.MaSv, s.HoTen, s.MaLop, TenLop = s.MaLopNavigation.TenLop })
            .ToList();

        var rows = (from d in db.DangKyHocPhans.AsNoTracking()
                    join l in db.LopHocPhans on d.MaLhp equals l.MaLhp
                    join m in db.MonHocs on l.MaMon equals m.MaMon
                    join diem in db.Diems on d.MaDk equals diem.MaDk
                    where d.TrangThai == DaDangKy && diem.DiemTongKet != null
                    select new
                    {
                        d.MaSv,
                        m.MaMon,
                        m.SoTinChi,
                        d.NgayDangKy,
                        TongKet = diem.DiemTongKet!.Value,
                        He4 = diem.Diem4!.Value
                    }).ToList();

        // Mỗi sinh viên: nhóm theo môn, chọn lần điểm hệ 4 cao nhất
        var lanTinhTheoSv = rows
            .GroupBy(r => r.MaSv)
            .ToDictionary(
                g => g.Key,
                g => g.GroupBy(r => r.MaMon)
                      .Select(m => m.OrderByDescending(r => r.He4)
                                    .ThenByDescending(r => r.TongKet)
                                    .ThenByDescending(r => r.NgayDangKy)
                                    .First())
                      .ToList());

        return dsSv.Select(s =>
        {
            lanTinhTheoSv.TryGetValue(s.MaSv, out var cacMon);
            int tongTc = cacMon?.Sum(r => r.SoTinChi) ?? 0;
            decimal? gpa = tongTc == 0
                ? null
                : Math.Round(cacMon!.Sum(r => r.He4 * r.SoTinChi) / tongTc, 2, MidpointRounding.AwayFromZero);

            return new GpaSinhVienDto
            {
                MaSv = s.MaSv,
                HoTen = s.HoTen,
                MaLop = s.MaLop,
                TenLop = s.TenLop,
                TongTinChi = tongTc,
                Gpa = gpa,
                XepLoai = gpa == null ? "Chưa có điểm" : DiemHelper.XepLoai(gpa.Value)
            };
        }).ToList();
    }

}