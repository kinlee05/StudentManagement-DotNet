namespace QuanLySinhVien.Business.Common;

public static class XepLoaiHelper
{
    public const string ChuaCoDiem = "Chưa có điểm";

    public static IReadOnlyList<string> DanhSach { get; } = new[]
    {
        "Xuất sắc",
        "Giỏi",
        "Khá",
        "Trung bình",
        "Yếu",
        "Kém",
        ChuaCoDiem
    };

    public static string TinhXepLoai(decimal? gpa) => gpa switch
    {
        null => ChuaCoDiem,
        >= 3.6m => "Xuất sắc",
        >= 3.2m => "Giỏi",
        >= 2.5m => "Khá",
        >= 2.0m => "Trung bình",
        >= 1.0m => "Yếu",
        _ => "Kém"
    };
}
