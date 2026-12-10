using System;
using System.Collections.Generic;

namespace QuanLySinhVien.DataAccess.Entities;

public partial class LopHocPhan
{
    public string MaLhp { get; set; } = null!;

    public string MaMon { get; set; } = null!;

    public int HocKy { get; set; }

    public string NamHoc { get; set; } = null!;

    public string GiangVien { get; set; } = null!;

    public int SiSoToiDa { get; set; }

    public int SiSoHienTai { get; set; }

    public virtual ICollection<DangKyHocPhan> DangKyHocPhans { get; set; } = new List<DangKyHocPhan>();

    public virtual MonHoc MaMonNavigation { get; set; } = null!;
}
