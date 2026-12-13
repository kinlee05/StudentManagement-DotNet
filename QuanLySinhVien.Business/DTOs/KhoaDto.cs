using System.ComponentModel;

namespace QuanLySinhVien.Business.DTOs;

/// <summary>
/// Dữ liệu khoa dùng để hiển thị lên DataGridView và truyền giữa Form và Service.
/// </summary>
public class KhoaDto
{
    [DisplayName("Mã khoa")]
    public string MaKhoa { get; set; } = "";

    [DisplayName("Tên khoa")]
    public string TenKhoa { get; set; } = "";

    [DisplayName("Số lớp")]
    public int SoLop { get; set; }          // chỉ để hiển thị, không dùng khi thêm/sửa
}

/// <summary>Một dòng trong ComboBox chọn khoa.</summary>
public class KhoaItemDto
{
    public string MaKhoa { get; set; } = "";
    public string TenKhoa { get; set; } = "";
    public string HienThi => string.IsNullOrEmpty(MaKhoa) ? TenKhoa : $"{MaKhoa} - {TenKhoa}";
}
