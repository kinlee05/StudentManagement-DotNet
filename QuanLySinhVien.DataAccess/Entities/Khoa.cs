using System;
using System.Collections.Generic;

namespace QuanLySinhVien.DataAccess.Entities;

public partial class Khoa
{
    public string MaKhoa { get; set; } = null!;

    public string TenKhoa { get; set; } = null!;

    public virtual ICollection<Lop> Lops { get; set; } = new List<Lop>();
}
