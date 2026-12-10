using Microsoft.EntityFrameworkCore;

namespace QuanLySinhVien.DataAccess;

/// <summary>Tạo DbContext từ chuỗi kết nối cấu hình một lần khi khởi động.</summary>
public static class DbContextFactory
{
    private static string? _connectionString;

    public static void Initialize(string connectionString) => _connectionString = connectionString;

    public static QuanLySinhVienDbContext Create()
    {
        if (string.IsNullOrEmpty(_connectionString))
            throw new InvalidOperationException("Chưa cấu hình chuỗi kết nối.");

        var options = new DbContextOptionsBuilder<QuanLySinhVienDbContext>()
            .UseSqlServer(_connectionString)
            .Options;
        return new QuanLySinhVienDbContext(options);
    }
}