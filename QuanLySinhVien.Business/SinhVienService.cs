using QuanLySinhVien.DataAccess;
using QuanLySinhVien.DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLySinhVien.Business;
public class SinhVienService
{
    /// <summary>Đếm số sinh viên (dùng để kiểm tra kết nối).</summary>
    public int DemSinhVien()
    {
        using var db = DbContextFactory.Create();
        return db.SinhViens.Count();
    }
    public void ThemThuTrung()
    {
        using var db = DbContextFactory.Create();
        db.SinhViens.Add(new SinhVien
        {
            MaSv = "SV001",
            HoTen = "Test",
            NgaySinh = new DateOnly(2004, 1, 1),
            GioiTinh = "Nam",
            Email = "test@x.com",
            MaLop = "CNTT01"
        });
        db.SaveChanges();
    }
}