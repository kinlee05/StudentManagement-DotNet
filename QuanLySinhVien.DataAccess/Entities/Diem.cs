using System;
using System.Collections.Generic;

namespace QuanLySinhVien.DataAccess.Entities;

public partial class Diem
{
    public int MaDk { get; set; }

    public string TrangThaiDk { get; set; } = null!;

    public decimal? DiemQuaTrinh { get; set; }

    public decimal? DiemThi { get; set; }

    public decimal? DiemTongKet { get; set; }

    public string? DiemChu { get; set; }

    public decimal? Diem4 { get; set; }

    public virtual DangKyHocPhan DangKyHocPhan { get; set; } = null!;
}
