using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Business.Common;
using QuanLySinhVien.Business.DTOs;
using QuanLySinhVien.DataAccess;
using QuanLySinhVien.DataAccess.Entities;

namespace QuanLySinhVien.Business.Services;

/// <summary>Nghiệp vụ đăng ký học phần: kiểm tra điều kiện, đăng ký (transaction), hủy đăng ký.</summary>
public class DangKyService
{
    /// <summary>Giới hạn tổng số tín chỉ mỗi học kỳ. ĐỐI CHIẾU QUY CHẾ TRƯỜNG rồi sửa tại đây.</summary>
    public const int TinChiToiDa = 20;

    private const string DaDangKy = "Đã đăng ký";
    private const string DaHuy = "Đã hủy";

    // ===================== TRUY VẤN (LINQ) =====================

    public List<SinhVienItemDto> LayDanhSachSinhVien()
    {
        using var db = DbContextFactory.Create();
        return db.SinhViens.AsNoTracking()
            .OrderBy(s => s.MaSv)
            .Select(s => new SinhVienItemDto { MaSv = s.MaSv, HoTen = s.HoTen })
            .ToList();
    }

    /// <summary>Các học kỳ có mở lớp học phần, học kỳ mới nhất đứng đầu.</summary>
    public List<KyHocDto> LayDanhSachKyHoc()
    {
        using var db = DbContextFactory.Create();
        return db.LopHocPhans.AsNoTracking()
            .Select(l => new { l.HocKy, l.NamHoc })
            .Distinct()
            .OrderByDescending(x => x.NamHoc).ThenByDescending(x => x.HocKy)
            .ToList()
            .Select(x => new KyHocDto { HocKy = x.HocKy, NamHoc = x.NamHoc })
            .ToList();
    }

    /// <summary>Lớp học phần của một học kỳ, kèm cờ "sinh viên này đã đăng ký chưa".</summary>
    public List<LopHocPhanDto> LayLopHocPhanMo(int hocKy, string namHoc, string maSv)
    {
        using var db = DbContextFactory.Create();

        // Truy vấn con: các lớp mà sinh viên đang đăng ký còn hiệu lực
        var lopDaDangKy = db.DangKyHocPhans
            .Where(d => d.MaSv == maSv && d.TrangThai == DaDangKy)
            .Select(d => d.MaLhp);

        return db.LopHocPhans.AsNoTracking()
            .Where(l => l.HocKy == hocKy && l.NamHoc == namHoc)
            .OrderBy(l => l.MaLhp)
            .Select(l => new LopHocPhanDto
            {
                MaLhp = l.MaLhp,
                TenMon = l.MaMonNavigation.TenMon,
                SoTinChi = l.MaMonNavigation.SoTinChi,
                GiangVien = l.GiangVien,
                SiSoHienTai = l.SiSoHienTai,
                SiSoToiDa = l.SiSoToiDa,
                DaDangKy = lopDaDangKy.Contains(l.MaLhp)
            })
            .ToList();
    }

    /// <summary>Đăng ký của sinh viên trong học kỳ (nối 3 bảng bằng join), đăng ký còn hiệu lực xếp trước.</summary>
    public List<DangKyDto> LayDangKy(string maSv, int hocKy, string namHoc)
    {
        using var db = DbContextFactory.Create();

        var query =
            from d in db.DangKyHocPhans.AsNoTracking()
            join l in db.LopHocPhans on d.MaLhp equals l.MaLhp
            join m in db.MonHocs on l.MaMon equals m.MaMon
            where d.MaSv == maSv && l.HocKy == hocKy && l.NamHoc == namHoc
            orderby d.TrangThai == DaHuy, d.NgayDangKy
            select new DangKyDto
            {
                MaDk = d.MaDk,
                MaLhp = d.MaLhp,
                TenMon = m.TenMon,
                SoTinChi = m.SoTinChi,
                NgayDangKy = d.NgayDangKy,
                TrangThai = d.TrangThai,
                CoDiem = db.Diems.Any(x => x.MaDk == d.MaDk)
            };

        return query.ToList();
    }

    public int TongTinChi(string maSv, int hocKy, string namHoc)
    {
        using var db = DbContextFactory.Create();
        return TongTinChiTrongKy(db, maSv, hocKy, namHoc);
    }

    /// <summary>Tổng tín chỉ của các đăng ký còn hiệu lực trong học kỳ (nhóm và tổng hợp bằng LINQ).</summary>
    private static int TongTinChiTrongKy(QuanLySinhVienDbContext db, string maSv, int hocKy, string namHoc)
    {
        var tong = (from d in db.DangKyHocPhans
                    join l in db.LopHocPhans on d.MaLhp equals l.MaLhp
                    join m in db.MonHocs on l.MaMon equals m.MaMon
                    where d.MaSv == maSv && d.TrangThai == DaDangKy
                          && l.HocKy == hocKy && l.NamHoc == namHoc
                    select (int?)m.SoTinChi).Sum();
        return tong ?? 0;
    }

    // ===================== NGHIỆP VỤ: ĐĂNG KÝ =====================

    /// <summary>
    /// Đăng ký học phần. Kiểm tra điều kiện và lưu nằm trong cùng một transaction;
    /// có lỗi ở bất kỳ bước nào thì toàn bộ bị hủy (rollback).
    /// </summary>
    public void DangKy(string maSv, string maLhp)
    {
        using var db = DbContextFactory.Create();
        using var tran = db.Database.BeginTransaction();   // Dispose mà chưa Commit => tự rollback

        // 1. Sinh viên và lớp học phần phải tồn tại
        if (!db.SinhViens.Any(s => s.MaSv == maSv))
            throw new BusinessException("Sinh viên không tồn tại.");

        var lhp = db.LopHocPhans
            .Where(l => l.MaLhp == maLhp)
            .Select(l => new
            {
                l.MaLhp,
                l.MaMon,
                l.HocKy,
                l.NamHoc,
                l.SiSoHienTai,
                l.SiSoToiDa,
                TenMon = l.MaMonNavigation.TenMon,
                TinChi = l.MaMonNavigation.SoTinChi
            })
            .FirstOrDefault()
            ?? throw new BusinessException("Lớp học phần không tồn tại.");

        // 2. Lớp đã kết thúc (đã có ai đó được nhập điểm) thì không nhận đăng ký
        bool daKetThuc = (from d in db.DangKyHocPhans
                          where d.MaLhp == maLhp && db.Diems.Any(x => x.MaDk == d.MaDk)
                          select d.MaDk).Any();
        if (daKetThuc)
            throw new BusinessException($"Lớp học phần {maLhp} đã kết thúc (đã nhập điểm), không thể đăng ký.");

        // 3. Đã đăng ký đúng lớp này rồi
        if (db.DangKyHocPhans.Any(d => d.MaSv == maSv && d.MaLhp == maLhp && d.TrangThai == DaDangKy))
            throw new BusinessException("Sinh viên đã đăng ký lớp học phần này rồi.");

        // 4. Trùng môn trong cùng học kỳ (đăng ký lớp khác của cùng một môn)
        var lopTrungMon = (from d in db.DangKyHocPhans
                           join l in db.LopHocPhans on d.MaLhp equals l.MaLhp
                           where d.MaSv == maSv && d.TrangThai == DaDangKy
                                 && l.MaMon == lhp.MaMon && l.HocKy == lhp.HocKy && l.NamHoc == lhp.NamHoc
                           select l.MaLhp).FirstOrDefault();
        if (lopTrungMon != null)
            throw new BusinessException($"Sinh viên đã đăng ký môn {lhp.TenMon} trong học kỳ này (lớp {lopTrungMon}).");

        // 5. Còn chỗ không
        if (lhp.SiSoHienTai >= lhp.SiSoToiDa)
            throw new BusinessException($"Lớp học phần {maLhp} đã hết chỗ ({lhp.SiSoHienTai}/{lhp.SiSoToiDa}).");

        // 6. Giới hạn tổng tín chỉ trong học kỳ
        int daDangKy = TongTinChiTrongKy(db, maSv, lhp.HocKy, lhp.NamHoc);
        if (daDangKy + lhp.TinChi > TinChiToiDa)
            throw new BusinessException(
                $"Vượt giới hạn tín chỉ: đã đăng ký {daDangKy}, môn này {lhp.TinChi}, tối đa {TinChiToiDa} tín chỉ/học kỳ.");

        // 7. Lưu. Trigger TR_DangKy_CapNhatSiSo tự cập nhật SiSoHienTai trong cùng transaction.
        db.DangKyHocPhans.Add(new DangKyHocPhan
        {
            MaSv = maSv,
            MaLhp = maLhp,
            NgayDangKy = DateTime.Now,
            TrangThai = DaDangKy
        });
        db.SaveChanges();
        tran.Commit();
    }

    // ===================== NGHIỆP VỤ: HỦY ĐĂNG KÝ =====================

    /// <summary>Hủy đăng ký: đổi trạng thái sang "Đã hủy", ghi ngày hủy, giữ lại lịch sử.</summary>
    public void Huy(int maDk)
    {
        using var db = DbContextFactory.Create();
        using var tran = db.Database.BeginTransaction();

        var dk = db.DangKyHocPhans.AsNoTracking()
            .Where(d => d.MaDk == maDk)
            .Select(d => new { d.TrangThai, d.NgayDangKy })
            .FirstOrDefault()
            ?? throw new BusinessException("Đăng ký không tồn tại. Vui lòng tải lại danh sách.");

        if (dk.TrangThai == DaHuy)
            throw new BusinessException("Đăng ký này đã được hủy trước đó.");

        if (db.Diems.Any(x => x.MaDk == maDk))
            throw new BusinessException("Không thể hủy đăng ký vì học phần này đã có điểm.");

        // Ngày hủy không được trước ngày đăng ký (ràng buộc CK_DK_NgayHuy)
        var ngayHuy = DateTime.Now < dk.NgayDangKy ? dk.NgayDangKy : DateTime.Now;

        // ExecuteUpdate chạy thẳng UPDATE, không qua theo dõi thay đổi của EF
        // (TrangThai là một phần của khóa tham chiếu từ bảng Diem nên không nên sửa qua entity).
        int soDong = db.DangKyHocPhans
            .Where(d => d.MaDk == maDk && d.TrangThai == DaDangKy)
            .ExecuteUpdate(s => s
                .SetProperty(d => d.TrangThai, DaHuy)
                .SetProperty(d => d.NgayHuy, (DateTime?)ngayHuy));

        if (soDong == 0)
            throw new BusinessException("Trạng thái đăng ký vừa bị thay đổi. Vui lòng tải lại danh sách.");

        tran.Commit();   // trigger đã tự trả lại 1 chỗ cho lớp học phần
    }
}