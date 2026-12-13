namespace QuanLySinhVien.Business.Common;

/// <summary>Công thức tính điểm tổng kết, quy đổi điểm chữ/hệ 4 và xếp loại. Đối chiếu quy chế trường.</summary>
public static class DiemHelper
{
    public const decimal TyLeQuaTrinh = 0.3m;
    public const decimal TyLeThi = 0.7m;

    /// <summary>Điểm tổng kết = 30% quá trình + 70% thi, làm tròn 1 chữ số, xa số 0 (6.65 → 6.7).</summary>
    public static decimal TinhTongKet(decimal quaTrinh, decimal thi) =>
        Math.Round(quaTrinh * TyLeQuaTrinh + thi * TyLeThi, 1, MidpointRounding.AwayFromZero);

    /// <summary>Quy đổi điểm tổng kết (thang 10) sang điểm chữ và điểm hệ 4.</summary>
    public static (string Chu, decimal He4) QuyDoi(decimal tongKet)
    {
        if (tongKet >= 8.5m) return ("A", 4.0m);
        if (tongKet >= 8.0m) return ("B+", 3.5m);
        if (tongKet >= 7.0m) return ("B", 3.0m);
        if (tongKet >= 6.5m) return ("C+", 2.5m);
        if (tongKet >= 5.5m) return ("C", 2.0m);
        if (tongKet >= 5.0m) return ("D+", 1.5m);
        if (tongKet >= 4.0m) return ("D", 1.0m);
        return ("F", 0m);
    }

    /// <summary>Xếp loại học lực theo GPA hệ 4 (ngưỡng thông dụng, đối chiếu quy chế trường).</summary>
    public static string XepLoai(decimal gpa)
    {
        if (gpa >= 3.6m) return "Xuất sắc";
        if (gpa >= 3.2m) return "Giỏi";
        if (gpa >= 2.5m) return "Khá";
        if (gpa >= 2.0m) return "Trung bình";
        return "Yếu";
    }
}