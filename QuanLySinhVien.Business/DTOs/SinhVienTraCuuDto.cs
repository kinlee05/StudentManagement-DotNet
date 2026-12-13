using System.ComponentModel;

namespace QuanLySinhVien.Business.DTOs;

public sealed class TieuChiTraCuu
{
    public string? MaSv { get; set; }
    public string? HoTen { get; set; }
    public string? MaKhoa { get; set; }
    public string? MaLop { get; set; }
    public string? XepLoai { get; set; }
    public KieuSapXep SapXep { get; set; } = KieuSapXep.GpaGiamDan;
}

public enum KieuSapXep
{
    GpaGiamDan,
    GpaTangDan,
    TenAZ,
    TenZA
}

public sealed class SinhVienTraCuuDto
{
    [DisplayName("Mã SV")]
    public string MaSv { get; set; } = "";

    [DisplayName("Họ tên")]
    public string HoTen { get; set; } = "";

    [DisplayName("Giới tính")]
    public string GioiTinh { get; set; } = "";

    [DisplayName("Ngày sinh")]
    public DateOnly NgaySinh { get; set; }

    [DisplayName("Lớp")]
    public string TenLop { get; set; } = "";

    [DisplayName("Khoa")]
    public string TenKhoa { get; set; } = "";

    [DisplayName("Tổng TC")]
    public int TongTinChi { get; set; }

    [Browsable(false)]
    public decimal? Gpa { get; set; }

    [DisplayName("GPA (hệ 4)")]
    public string GpaHienThi => Gpa?.ToString("0.00") ?? "--";

    [DisplayName("Xếp loại")]
    public string XepLoai { get; set; } = "";
}
