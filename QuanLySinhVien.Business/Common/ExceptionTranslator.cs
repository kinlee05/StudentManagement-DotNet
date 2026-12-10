using System;
using System.Collections.Generic;
using System.Text;

using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace QuanLySinhVien.Business.Common;

/// <summary>Chuyển exception kỹ thuật (SQL Server, EF Core) thành thông báo tiếng Việt.</summary>
public static class ExceptionTranslator
{
    // Mã lỗi SqlException khi không kết nối được / không đăng nhập được
    private static readonly HashSet<int> ConnectionErrors = new() { -1, 2, 53, 40, 233, 258, 10060, 10061 };

    // Tên ràng buộc (đúng như trong script SQL) -> thông báo
    private static readonly Dictionary<string, string> DuplicateMessages = new()
    {
        ["PK_Khoa"] = "Mã khoa đã tồn tại.",
        ["UQ_Khoa_TenKhoa"] = "Tên khoa đã tồn tại.",
        ["PK_Lop"] = "Mã lớp đã tồn tại.",
        ["UQ_Lop_Khoa_TenLop"] = "Tên lớp đã tồn tại trong khoa này.",
        ["PK_SinhVien"] = "Mã sinh viên đã tồn tại.",
        ["UQ_SinhVien_Email"] = "Email này đã được sử dụng.",
        ["PK_MonHoc"] = "Mã môn học đã tồn tại.",
        ["UQ_MonHoc_TenMon"] = "Tên môn học đã tồn tại.",
        ["PK_LopHocPhan"] = "Mã lớp học phần đã tồn tại.",
        ["UX_DK_SV_LHP_ConHieuLuc"] = "Sinh viên đã đăng ký lớp học phần này rồi.",
        ["PK_Diem"] = "Đăng ký này đã có bản ghi điểm.",
    };

    private static readonly Dictionary<string, string> CheckMessages = new()
    {
        ["CK_Khoa_Ten"] = "Tên khoa không được để trống.",
        ["CK_Lop_Ten"] = "Tên lớp không được để trống.",
        ["CK_MonHoc_Ten"] = "Tên môn học không được để trống.",
        ["CK_SinhVien_HoTen"] = "Họ tên không được để trống.",
        ["CK_SinhVien_GioiTinh"] = "Giới tính chỉ nhận Nam hoặc Nữ.",
        ["CK_SinhVien_NgaySinh"] = "Ngày sinh phải từ 01/01/1960 đến 31/12/2012.",
        ["CK_SinhVien_Email"] = "Email không đúng định dạng.",
        ["CK_MonHoc_SoTinChi"] = "Số tín chỉ phải từ 1 đến 10.",
        ["CK_LHP_GiangVien"] = "Tên giảng viên không được để trống.",
        ["CK_LHP_HocKy"] = "Học kỳ chỉ nhận giá trị 1, 2 hoặc 3.",
        ["CK_LHP_NamHoc"] = "Năm học phải có dạng 2025-2026 (năm sau hơn năm trước 1).",
        ["CK_LHP_SiSoToiDa"] = "Sĩ số tối đa phải lớn hơn 0.",
        ["CK_LHP_SiSoHienTai"] = "Lớp học phần đã hết chỗ (hoặc sĩ số tối đa nhỏ hơn số sinh viên đã đăng ký).",
        ["CK_DK_TrangThai"] = "Trạng thái đăng ký không hợp lệ.",
        ["CK_DK_NgayHuy"] = "Thông tin hủy đăng ký không hợp lệ (ngày hủy phải từ ngày đăng ký trở đi).",
        ["CK_Diem_QuaTrinh"] = "Điểm quá trình phải nằm trong khoảng 0–10.",
        ["CK_Diem_Thi"] = "Điểm thi phải nằm trong khoảng 0–10.",
        ["CK_Diem_TongKet"] = "Điểm tổng kết phải nằm trong khoảng 0–10.",
        ["CK_Diem_Diem4"] = "Điểm hệ 4 phải nằm trong khoảng 0–4.",
        ["CK_Diem_NhatQuan"] = "Điểm tổng kết, điểm chữ và điểm hệ 4 không khớp công thức tính (lỗi tính toán).",
        ["CK_Diem_TrangThaiDK"] = "Chỉ nhập điểm cho đăng ký còn hiệu lực.",
    };

    // Khóa ngoại: (thông báo khi XÓA, thông báo khi THÊM/SỬA)
    private static readonly Dictionary<string, (string Xoa, string Khac)> ForeignKeyMessages = new()
    {
        ["FK_Lop_Khoa"] = ("Không thể xóa khoa vì vẫn còn lớp thuộc khoa này.", "Khoa được chọn không tồn tại."),
        ["FK_SinhVien_Lop"] = ("Không thể xóa lớp vì vẫn còn sinh viên.", "Lớp được chọn không tồn tại."),
        ["FK_LHP_MonHoc"] = ("Không thể xóa môn học vì đã có lớp học phần.", "Môn học được chọn không tồn tại."),
        ["FK_DK_SinhVien"] = ("Không thể xóa sinh viên vì đã có đăng ký học phần.", "Sinh viên được chọn không tồn tại."),
        ["FK_DK_LHP"] = ("Không thể xóa lớp học phần vì đã có sinh viên đăng ký.", "Lớp học phần được chọn không tồn tại."),
        ["FK_Diem_DK"] = ("Đăng ký này đang có điểm.",
                          "Không thể nhập điểm cho đăng ký đã hủy, và không thể hủy đăng ký đã có điểm."),
    };

    /// <summary>Trả về thông báo tiếng Việt phù hợp với exception.</summary>
    public static string ToMessage(Exception ex)
    {
        if (ex is BusinessException) return ex.Message;

        if (ex is DbUpdateConcurrencyException)
            return "Dữ liệu đã bị người khác thay đổi hoặc xóa. Vui lòng tải lại danh sách rồi thử lại.";

        // Lỗi SQL có thể nằm sâu trong DbUpdateException/InvalidOperationException
        if (ex.GetBaseException() is SqlException sql) return FromSql(sql);

        if (ex is DbUpdateException)
            return "Không lưu được dữ liệu vào cơ sở dữ liệu. Vui lòng thử lại.";

        return "Đã xảy ra lỗi không mong muốn. Vui lòng thử lại hoặc liên hệ người phụ trách.";
    }

    private static string FromSql(SqlException sql)
    {
        if (ConnectionErrors.Contains(sql.Number))
            return "Không kết nối được tới SQL Server. Hãy kiểm tra SQL Server đã chạy chưa và chuỗi kết nối trong appsettings.json.";

        return sql.Number switch
        {
            2627 or 2601 => FromDuplicate(sql),
            547 => FromConstraint(sql),
            515 => "Thiếu dữ liệu bắt buộc, vui lòng nhập đầy đủ các trường.",
            2628 or 8152 => "Dữ liệu nhập quá dài so với độ dài cho phép.",
            4060 => "Không mở được cơ sở dữ liệu QuanLySinhVien. Hãy chạy script SQL để tạo database.",
            18456 => "Đăng nhập SQL Server thất bại. Hãy kiểm tra thông tin trong chuỗi kết nối.",
            1205 => "Hệ thống đang bận xử lý đồng thời. Vui lòng thử lại.",
            -2 => "Truy vấn quá thời gian chờ. Vui lòng thử lại.",
            _ => $"Lỗi cơ sở dữ liệu (mã {sql.Number}). Vui lòng thử lại.",
        };
    }

    private static string FromDuplicate(SqlException sql)
    {
        string? name = ExtractConstraintName(sql.Message);
        return name != null && DuplicateMessages.TryGetValue(name, out var msg)
            ? msg
            : "Dữ liệu bị trùng với bản ghi đã có.";
    }

    private static string FromConstraint(SqlException sql)
    {
        string? name = ExtractConstraintName(sql.Message);
        if (name != null)
        {
            if (CheckMessages.TryGetValue(name, out var check)) return check;
            if (ForeignKeyMessages.TryGetValue(name, out var fk))
                return sql.Message.Contains("DELETE statement", StringComparison.OrdinalIgnoreCase) ? fk.Xoa : fk.Khac;
        }
        return "Dữ liệu vi phạm ràng buộc của cơ sở dữ liệu.";
    }

    /// <summary>Lấy tên ràng buộc (PK_, UQ_, UX_, FK_, CK_) trong câu thông báo của SQL Server.</summary>
    private static string? ExtractConstraintName(string message)
    {
        var m = Regex.Match(message, @"['""]((?:PK|UQ|UX|FK|CK)_\w+)['""]");
        return m.Success ? m.Groups[1].Value : null;
    }
}