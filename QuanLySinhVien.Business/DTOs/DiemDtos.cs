using System.ComponentModel;

namespace QuanLySinhVien.Business.DTOs;

/// <summary>Một lớp học phần trong ComboBox chọn lớp để nhập điểm.</summary>
public class LopHocPhanItemDto
{
    public string MaLhp { get; set; } = "";
    public string TenMon { get; set; } = "";
    public string GiangVien { get; set; } = "";
    public string HienThi => $"{MaLhp} - {TenMon} ({GiangVien})";
}

/// <summary>Một sinh viên trong lớp học phần cùng điểm hiện có (null nghĩa là chưa nhập).</summary>
public class DiemDto
{
    [Browsable(false)] public int MaDk { get; set; }
    [DisplayName("Mã SV")] public string MaSv { get; set; } = "";
    [DisplayName("Họ tên")] public string HoTen { get; set; } = "";
    [DisplayName("Điểm quá trình")] public decimal? DiemQuaTrinh { get; set; }
    [DisplayName("Điểm thi")] public decimal? DiemThi { get; set; }
    [DisplayName("Tổng kết")] public decimal? DiemTongKet { get; set; }
    [DisplayName("Điểm chữ")] public string? DiemChu { get; set; }
    [DisplayName("Hệ 4")] public decimal? Diem4 { get; set; }
}

/// <summary>Một môn trong bảng điểm của sinh viên.</summary>
public class DiemMonDto
{
    [DisplayName("Học kỳ")] public int HocKy { get; set; }
    [DisplayName("Năm học")] public string NamHoc { get; set; } = "";
    [DisplayName("Môn học")] public string TenMon { get; set; } = "";
    [DisplayName("Tín chỉ")] public int SoTinChi { get; set; }
    [DisplayName("Tổng kết")] public decimal DiemTongKet { get; set; }
    [DisplayName("Điểm chữ")] public string DiemChu { get; set; } = "";
    [DisplayName("Hệ 4")] public decimal Diem4 { get; set; }
    [DisplayName("Tính GPA")] public bool TinhGpa { get; set; }   // false: đã học lại và có lần điểm cao hơn
}

/// <summary>Bảng điểm đầy đủ của sinh viên kèm GPA.</summary>
public class BangDiemSinhVienDto
{
    public List<DiemMonDto> CacMon { get; set; } = new();
    public int TongTinChi { get; set; }
    public decimal Gpa { get; set; }
    public string XepLoai { get; set; } = "";
}