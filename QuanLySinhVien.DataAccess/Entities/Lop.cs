using System;
using System.Collections.Generic;

namespace QuanLySinhVien.DataAccess.Entities;

public partial class Lop
{
    public string MaLop { get; set; } = null!;

    public string TenLop { get; set; } = null!;

    public string MaKhoa { get; set; } = null!;

    public virtual Khoa MaKhoaNavigation { get; set; } = null!;

    public virtual ICollection<SinhVien> SinhViens { get; set; } = new List<SinhVien>();
}
