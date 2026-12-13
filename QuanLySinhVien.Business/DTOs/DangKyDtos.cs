using System.ComponentModel;

namespace QuanLySinhVien.Business.DTOs;

/// <summary>Một dòng trong ComboBox chọn sinh viên.</summary>
public class SinhVienItemDto
{
    public string MaSv { get; set; } = "";
    public string HoTen { get; set; } = "";
    public string HienThi => $"{MaSv} - {HoTen}";
}

/// <summary>Một học kỳ (học kỳ + năm học) trong ComboBox.</summary>
public class KyHocDto
{
    public int HocKy { get; set; }
    public string NamHoc { get; set; } = "";
    public string HienThi => HocKy == 0
    ? "-- Tất cả học kỳ --"
    : $"Học kỳ {HocKy} - Năm học {NamHoc}";
}

/// <summary>Lớp học phần đang mở, hiển thị ở lưới phía trên.</summary>
public class LopHocPhanDto
{
    [DisplayName("Mã LHP")] public string MaLhp { get; set; } = "";
    [DisplayName("Môn học")] public string TenMon { get; set; } = "";
    [DisplayName("Tín chỉ")] public int SoTinChi { get; set; }
    [DisplayName("Giảng viên")] public string GiangVien { get; set; } = "";
    [DisplayName("Sĩ số")] public string SiSo => $"{SiSoHienTai}/{SiSoToiDa}";
    [DisplayName("Trạng thái")]
    public string TrangThai => DaDangKy ? "Đã đăng ký" : (HetCho ? "Hết chỗ" : "Còn chỗ");

    [Browsable(false)] public int SiSoHienTai { get; set; }
    [Browsable(false)] public int SiSoToiDa { get; set; }
    [Browsable(false)] public bool DaDangKy { get; set; }
    [Browsable(false)] public bool HetCho => SiSoHienTai >= SiSoToiDa;
}

/// <summary>Đăng ký học phần của một sinh viên, hiển thị ở lưới phía dưới.</summary>
public class DangKyDto
{
    [Browsable(false)] public int MaDk { get; set; }
    [DisplayName("Mã LHP")] public string MaLhp { get; set; } = "";
    [DisplayName("Môn học")] public string TenMon { get; set; } = "";
    [DisplayName("Tín chỉ")] public int SoTinChi { get; set; }
    [DisplayName("Ngày đăng ký")] public DateTime NgayDangKy { get; set; }
    [DisplayName("Trạng thái")] public string TrangThai { get; set; } = "";
    [DisplayName("Điểm")] public string Diem => CoDiem ? "Đã có điểm" : "";

    [Browsable(false)] public bool CoDiem { get; set; }
}