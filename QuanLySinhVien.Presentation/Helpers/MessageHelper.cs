using System;
using System.Collections.Generic;
using System.Text;

using QuanLySinhVien.Business.Common;

namespace QuanLySinhVien.Presentation.Helpers;

/// <summary>Các hàm hiển thị thông báo dùng chung cho toàn bộ form.</summary>
public static class MessageHelper
{
    private const string AppTitle = "Quản lý sinh viên";

    public static void ThongBao(string message) =>
        MessageBox.Show(message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void CanhBao(string message) =>
        MessageBox.Show(message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static void Loi(string message) =>
        MessageBox.Show(message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);

    /// <summary>Hỏi Yes/No; mặc định chọn No để tránh bấm nhầm.</summary>
    public static bool XacNhan(string message) =>
        MessageBox.Show(message, "Xác nhận", MessageBoxButtons.YesNo,
            MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    public static bool XacNhanXoa(string doiTuong) =>
        XacNhan($"Bạn có chắc muốn xóa {doiTuong}?\nThao tác này không thể hoàn tác.");

    /// <summary>Điểm vào duy nhất để xử lý mọi exception trong form.</summary>
    public static void XuLyLoi(Exception ex)
    {
        if (ex is BusinessException)
        {
            CanhBao(ex.Message);   // lỗi do người dùng nhập/vi phạm quy tắc: không cần log
            return;
        }

        AppLogger.Write(ex);       // lỗi kỹ thuật: ghi log để debug
        Loi(ExceptionTranslator.ToMessage(ex));
    }
}