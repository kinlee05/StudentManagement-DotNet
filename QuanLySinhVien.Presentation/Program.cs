using Microsoft.Extensions.Configuration;
using QuanLySinhVien.Business.Common;          // MỚI: để dùng AppLogger
using QuanLySinhVien.DataAccess;
using QuanLySinhVien.Presentation.Helpers;     // MỚI: để dùng MessageHelper

namespace QuanLySinhVien.Presentation;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // MỚI: lỗi chưa được bắt trong sự kiện của form -> hiện thông báo thay vì sập.
        // Phải gọi trước khi tạo bất kỳ form nào.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (s, e) => MessageHelper.XuLyLoi(e.Exception);

        // MỚI: lỗi nghiêm trọng ngoài luồng giao diện -> ghi log rồi báo.
        AppDomain.CurrentDomain.UnhandledException += (s, e) =>
        {
            if (e.ExceptionObject is Exception ex) AppLogger.Write(ex);
            MessageHelper.Loi("Ứng dụng gặp lỗi nghiêm trọng và cần đóng lại. Chi tiết đã được ghi vào thư mục logs.");
        };

        try
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            DbContextFactory.Initialize(config.GetConnectionString("QuanLySinhVien")!);
        }
        catch (Exception ex)
        {
            MessageHelper.Loi("Không đọc được cấu hình kết nối:\n" + ex.Message);   // MỚI: dùng MessageHelper
            return;
        }

        Application.Run(new FrmMain());
    }
}