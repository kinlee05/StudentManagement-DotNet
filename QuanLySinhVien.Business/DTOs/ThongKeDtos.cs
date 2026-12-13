using System.ComponentModel;

namespace QuanLySinhVien.Business.DTOs;

/// <summary>GPA của một sinh viên (dùng nội bộ cho các thống kê). Gpa = null nghĩa là chưa có điểm.</summary>
public class GpaSinhVienDto
{
    public string MaSv { get; set; } = "";
    public string HoTen { get; set; } = "";
    public string MaLop { get; set; } = "";
    public string TenLop { get; set; } = "";
    public int TongTinChi { get; set; }
    public decimal? Gpa { get; set; }
    public string XepLoai { get; set; } = "";
}

public class ThongKeLopDto
{
    [Browsable(false)] public string MaLop { get; set; } = "";
    [DisplayName("Lớp")] public string TenLop { get; set; } = "";
    [DisplayName("Số SV có điểm")] public int SoSinhVien { get; set; }
    [DisplayName("GPA trung bình")] public decimal GpaTrungBinh { get; set; }
    [DisplayName("GPA cao nhất")] public decimal GpaCaoNhat { get; set; }
    [DisplayName("GPA thấp nhất")] public decimal GpaThapNhat { get; set; }
}

public class PhoDiemDto
{
    [DisplayName("Điểm chữ")] public string DiemChu { get; set; } = "";
    [DisplayName("Thang 10")] public string KhoangDiem { get; set; } = "";
    [DisplayName("Số lượt điểm")] public int SoLuong { get; set; }
    [DisplayName("Tỉ lệ (%)")] public decimal TyLe { get; set; }
}

public class XepLoaiDto
{
    [DisplayName("Xếp loại")] public string XepLoai { get; set; } = "";
    [DisplayName("Số sinh viên")] public int SoSinhVien { get; set; }
    [DisplayName("Tỉ lệ (%)")] public decimal TyLe { get; set; }
}

public class TopSinhVienDto
{
    [DisplayName("Hạng")] public int Hang { get; set; }
    [DisplayName("Mã SV")] public string MaSv { get; set; } = "";
    [DisplayName("Họ tên")] public string HoTen { get; set; } = "";
    [DisplayName("Lớp")] public string TenLop { get; set; } = "";
    [DisplayName("Tín chỉ")] public int TongTinChi { get; set; }
    [DisplayName("GPA")] public decimal Gpa { get; set; }
    [DisplayName("Xếp loại")] public string XepLoai { get; set; } = "";
}