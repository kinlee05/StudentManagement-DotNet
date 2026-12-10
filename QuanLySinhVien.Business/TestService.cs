using QuanLySinhVien.Business.Common;
using QuanLySinhVien.DataAccess;
using QuanLySinhVien.DataAccess.Entities;

namespace QuanLySinhVien.Business;

/// <summary>TẠM THỜI: chỉ để kiểm thử xử lý lỗi, xóa sau khi test xong.</summary>
public class TestService
{
    /// <summary>Thêm sinh viên với dữ liệu tùy ý để cố ý gây lỗi.</summary>
    public void ThemSinhVien(string maSv, string hoTen, string gioiTinh, string email, string maLop)
    {
        using var db = DbContextFactory.Create();
        db.SinhViens.Add(new SinhVien
        {
            MaSv = maSv,
            HoTen = hoTen,
            NgaySinh = new DateOnly(2004, 1, 1),
            GioiTinh = gioiTinh,
            Email = email,
            MaLop = maLop
        });
        db.SaveChanges();
    }

    public int DemSinhVien()
    {
        using var db = DbContextFactory.Create();
        return db.SinhViens.Count();
    }

    public void NemLoiNghiepVu() =>
        throw new BusinessException("Đây là lỗi nghiệp vụ thử nghiệm.");
}