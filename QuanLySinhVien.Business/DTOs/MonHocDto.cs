using System.ComponentModel;

namespace QuanLySinhVien.Business.DTOs;

/// <summary>
/// Dữ liệu môn học dùng để hiển thị lên DataGridView và truyền giữa Form và Service.
/// </summary>
public class MonHocDto
{
    [DisplayName("Mã môn")]
    public string MaMon { get; set; } = "";

    [DisplayName("Tên môn")]
    public string TenMon { get; set; } = "";

    [DisplayName("Số tín chỉ")]
    public int SoTinChi { get; set; }

    [DisplayName("Số lớp học phần")]
    public int SoLopHocPhan { get; set; }   // chỉ để hiển thị, không dùng khi thêm/sửa
}
