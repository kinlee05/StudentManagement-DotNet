namespace QuanLySinhVien.Presentation.Helpers;

/// <summary>Các hàm dựng giao diện dùng chung.</summary>
public static class UiHelper
{
    public static Label Nhan(string text) =>
        new() { Text = text, AutoSize = true, Margin = new Padding(12, 7, 3, 0) };

    /// <summary>Cấu hình lưới chỉ đọc, chọn cả dòng, tự chia đều cột.</summary>
    public static void CauHinhLuoi(DataGridView dgv)
    {
        dgv.Dock = DockStyle.Fill;
        dgv.ReadOnly = true;
        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.MultiSelect = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.RowHeadersVisible = false;
        dgv.BackgroundColor = SystemColors.Window;
    }
}