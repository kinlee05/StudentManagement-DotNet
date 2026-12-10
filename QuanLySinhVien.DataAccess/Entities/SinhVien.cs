using System;
using System.Collections.Generic;

namespace QuanLySinhVien.DataAccess.Entities;

public partial class SinhVien
{
    public string MaSv { get; set; } = null!;

    public string HoTen { get; set; } = null!;

    public DateOnly NgaySinh { get; set; }

    public string GioiTinh { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string MaLop { get; set; } = null!;

    public virtual ICollection<DangKyHocPhan> DangKyHocPhans { get; set; } = new List<DangKyHocPhan>();

    public virtual Lop MaLopNavigation { get; set; } = null!;
}
