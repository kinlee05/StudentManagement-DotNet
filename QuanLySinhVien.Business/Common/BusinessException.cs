using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLySinhVien.Business.Common;

/// <summary>Lỗi nghiệp vụ/validate; Message đã là câu tiếng Việt hiển thị trực tiếp cho người dùng.</summary>
public class BusinessException : Exception
{
    public BusinessException(string message) : base(message) { }
    public BusinessException(string message, Exception inner) : base(message, inner) { }
}