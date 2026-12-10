using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLySinhVien.Business.Common;

/// <summary>Ghi lỗi ra file logs/error-yyyyMMdd.log cạnh file chạy.</summary>
public static class AppLogger
{
    public static void Write(Exception ex)
    {
        try
        {
            string dir = Path.Combine(AppContext.BaseDirectory, "logs");
            Directory.CreateDirectory(dir);
            string file = Path.Combine(dir, $"error-{DateTime.Now:yyyyMMdd}.log");
            File.AppendAllText(file, $"[{DateTime.Now:HH:mm:ss}] {ex}\n\n");
        }
        catch
        {
            // Bỏ qua: không để việc ghi log gây thêm lỗi.
        }
    }
}