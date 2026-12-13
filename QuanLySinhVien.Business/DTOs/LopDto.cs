using System.ComponentModel;

namespace QuanLySinhVien.Business.DTOs;

/// <summary>
/// Dữ liệu lớp dùng để hiển thị lên DataGridView và truyền giữa Form và Service.
/// </summary>
public class LopDto
{
    [DisplayName("Mã lớp")]
    public string MaLop { get; set; } = "";

    [DisplayName("Tên lớp")]
    public string TenLop { get; set; } = "";

    [Browsable(false)]               // ẩn khỏi lưới, chỉ dùng để chọn lại khoa trong ComboBox
    public string MaKhoa { get; set; } = "";

    [DisplayName("Khoa")]
    public string TenKhoa { get; set; } = "";

    [DisplayName("Số sinh viên")]
    public int SoSinhVien { get; set; }     // chỉ để hiển thị, không dùng khi thêm/sửa
}
