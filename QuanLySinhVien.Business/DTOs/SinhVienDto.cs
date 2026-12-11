using System.ComponentModel;

namespace QuanLySinhVien.Business.DTOs;

/// <summary>
/// Dữ liệu sinh viên dùng để hiển thị lên DataGridView và truyền giữa Form và Service.
/// Form không làm việc trực tiếp với entity của EF Core.
/// </summary>
public class SinhVienDto
{
    [DisplayName("Mã SV")]
    public string MaSv { get; set; } = "";

    [DisplayName("Họ tên")]
    public string HoTen { get; set; } = "";

    [DisplayName("Ngày sinh")]
    public DateOnly NgaySinh { get; set; }

    [DisplayName("Giới tính")]
    public string GioiTinh { get; set; } = "";

    [DisplayName("Email")]
    public string Email { get; set; } = "";

    [Browsable(false)]               // ẩn khỏi lưới, chỉ dùng để chọn lại lớp trong ComboBox
    public string MaLop { get; set; } = "";

    [DisplayName("Lớp")]
    public string TenLop { get; set; } = "";

    [DisplayName("Khoa")]
    public string TenKhoa { get; set; } = "";
}

/// <summary>Một dòng trong ComboBox chọn lớp.</summary>
public class LopItemDto
{
    public string MaLop { get; set; } = "";
    public string TenLop { get; set; } = "";
    public string HienThi => string.IsNullOrEmpty(MaLop) ? TenLop : $"{MaLop} - {TenLop}";
}