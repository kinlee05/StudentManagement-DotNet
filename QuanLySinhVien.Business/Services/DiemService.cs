using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Business.Common;
using QuanLySinhVien.Business.DTOs;
using QuanLySinhVien.DataAccess;
using QuanLySinhVien.DataAccess.Entities;
using System.Globalization;

namespace QuanLySinhVien.Business.Services;

/// <summary>Nghiệp vụ nhập điểm: validate, tính tổng kết, điểm chữ, hệ 4 rồi lưu.</summary>
public class DiemService
{
    private const string DaDangKy = "Đã đăng ký";

    // ===================== TRUY VẤN (LINQ) =====================

    /// <summary>Các lớp học phần của một học kỳ, kèm tên môn (nối 2 bảng).</summary>
    public List<LopHocPhanItemDto> LayLopHocPhanTheoKy(int hocKy, string namHoc)
    {
        using var db = DbContextFactory.Create();
        return db.LopHocPhans.AsNoTracking()
            .Where(l => l.HocKy == hocKy && l.NamHoc == namHoc)
            .OrderBy(l => l.MaLhp)
            .Select(l => new LopHocPhanItemDto
            {
                MaLhp = l.MaLhp,
                TenMon = l.MaMonNavigation.TenMon,
                GiangVien = l.GiangVien
            })
            .ToList();
    }

    /// <summary>
    /// Danh sách sinh viên đang đăng ký (còn hiệu lực) trong lớp học phần, kèm điểm nếu đã nhập.
    /// Dùng LEFT JOIN vì sinh viên chưa có điểm thì chưa có dòng trong bảng Diem.
    /// </summary>
    public List<DiemDto> LayBangDiem(string maLhp)
    {
        using var db = DbContextFactory.Create();

        var query =
            from d in db.DangKyHocPhans.AsNoTracking()
            join sv in db.SinhViens on d.MaSv equals sv.MaSv
            join x in db.Diems on d.MaDk equals x.MaDk into nhomDiem
            from diem in nhomDiem.DefaultIfEmpty()
            where d.MaLhp == maLhp && d.TrangThai == DaDangKy
            orderby sv.MaSv
            select new DiemDto
            {
                MaDk = d.MaDk,
                MaSv = sv.MaSv,
                HoTen = sv.HoTen,
                DiemQuaTrinh = diem!.DiemQuaTrinh,
                DiemThi = diem.DiemThi,
                DiemTongKet = diem.DiemTongKet,
                DiemChu = diem.DiemChu,
                Diem4 = diem.Diem4
            };

        return query.ToList();
    }

    // ===================== NGHIỆP VỤ: LƯU / XÓA ĐIỂM =====================

    /// <summary>
    /// Lưu điểm của một đăng ký (thêm mới hoặc cập nhật). Cho phép nhập từng phần:
    /// có đủ cả hai điểm thì tự tính tổng kết, điểm chữ, hệ 4; chưa đủ thì để trống các cột đó.
    /// </summary>
    public void LuuDiem(int maDk, string? quaTrinhText, string? thiText)
    {
        decimal? quaTrinh = PhanTichDiem(quaTrinhText, "Điểm quá trình");
        decimal? thi = PhanTichDiem(thiText, "Điểm thi");

        if (quaTrinh == null && thi == null)
            throw new BusinessException("Vui lòng nhập ít nhất một loại điểm (hoặc dùng nút Xóa điểm).");

        using var db = DbContextFactory.Create();

        string trangThai = db.DangKyHocPhans
            .Where(d => d.MaDk == maDk)
            .Select(d => d.TrangThai)
            .FirstOrDefault()
            ?? throw new BusinessException("Đăng ký không tồn tại. Vui lòng tải lại danh sách.");

        if (trangThai != DaDangKy)
            throw new BusinessException("Không thể nhập điểm cho đăng ký đã hủy.");

        var diem = db.Diems.Find(maDk);
        bool laMoi = diem == null;
        diem ??= new Diem { MaDk = maDk, TrangThaiDk = DaDangKy };

        diem.DiemQuaTrinh = quaTrinh;
        diem.DiemThi = thi;

        if (quaTrinh != null && thi != null)
        {
            decimal tongKet = DiemHelper.TinhTongKet(quaTrinh.Value, thi.Value);
            var (chu, he4) = DiemHelper.QuyDoi(tongKet);
            diem.DiemTongKet = tongKet;
            diem.DiemChu = chu;
            diem.Diem4 = he4;
        }
        else
        {
            // Chưa đủ điểm thành phần: ba cột kết quả phải cùng để trống (CK_Diem_NhatQuan)
            diem.DiemTongKet = null;
            diem.DiemChu = null;
            diem.Diem4 = null;
        }

        if (laMoi) db.Diems.Add(diem);
        db.SaveChanges();   // SaveChanges tự bọc trong một transaction
    }

    public void XoaDiem(int maDk)
    {
        using var db = DbContextFactory.Create();
        var diem = db.Diems.Find(maDk)
            ?? throw new BusinessException("Sinh viên này chưa có điểm.");
        db.Diems.Remove(diem);
        db.SaveChanges();
    }

    // ===================== VALIDATE =====================

    /// <summary>Chuyển chuỗi nhập thành số điểm; chuỗi rỗng trả về null.</summary>
    private static decimal? PhanTichDiem(string? text, string tenDiem)
    {
        text = text?.Trim();
        if (string.IsNullOrEmpty(text)) return null;

        // Windows tiếng Việt dùng dấu phẩy thập phân, người dùng có thể gõ 7,5 hoặc 7.5
        text = text.Replace(',', '.');

        if (!decimal.TryParse(text, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out decimal giaTri))
            throw new BusinessException($"{tenDiem} phải là một số (ví dụ 7.5).");

        if (giaTri < 0 || giaTri > 10)
            throw new BusinessException($"{tenDiem} phải nằm trong khoảng 0–10.");

        if (decimal.Round(giaTri, 2) != giaTri)
            throw new BusinessException($"{tenDiem} chỉ được tối đa 2 chữ số thập phân.");

        return giaTri;
    }
}