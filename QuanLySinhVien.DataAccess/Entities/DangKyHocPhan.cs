using System;
using System.Collections.Generic;

namespace QuanLySinhVien.DataAccess.Entities;

public partial class DangKyHocPhan
{
    public int MaDk { get; set; }

    public string MaSv { get; set; } = null!;

    public string MaLhp { get; set; } = null!;

    public DateTime NgayDangKy { get; set; }

    public string TrangThai { get; set; } = null!;

    public DateTime? NgayHuy { get; set; }

    public virtual ICollection<Diem> Diems { get; set; } = new List<Diem>();

    public virtual LopHocPhan MaLhpNavigation { get; set; } = null!;

    public virtual SinhVien MaSvNavigation { get; set; } = null!;
}
