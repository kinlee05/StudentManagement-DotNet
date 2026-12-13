using System.Diagnostics;
using ClosedXML.Excel;

namespace QuanLySinhVien.Presentation.Helpers;

/// <summary>
/// Xuất dữ liệu đang hiển thị trên DataGridView ra file Excel (.xlsx) bằng thư viện ClosedXML.
/// Chỉ xuất các cột đang hiện, đúng thứ tự và tiêu đề cột trên lưới (lấy từ [DisplayName] của DTO).
/// </summary>
public static class ExcelHelper
{
    public static void XuatTuLuoi(DataGridView dgv, string tenSheet, string tieuDe)
    {
        if (dgv.Rows.Count == 0)
        {
            MessageHelper.CanhBao("Không có dữ liệu để xuất.");
            return;
        }

        using var hopThoai = new SaveFileDialog
        {
            Title = "Lưu file Excel",
            Filter = "Excel Workbook (*.xlsx)|*.xlsx",
            FileName = $"{tenSheet}_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
        };
        if (hopThoai.ShowDialog() != DialogResult.OK) return;

        // LINQ: lấy các cột đang hiển thị, sắp theo thứ tự hiển thị trên lưới
        var cacCot = dgv.Columns.Cast<DataGridViewColumn>()
            .Where(c => c.Visible)
            .OrderBy(c => c.DisplayIndex)
            .ToList();

        int soDongDaXuat = 0;

        try
        {
            using var workbook = new XLWorkbook();
            var sheet = workbook.Worksheets.Add(tenSheet);

            // Dòng 1: tiêu đề; dòng 2: ngày xuất
            sheet.Cell(1, 1).Value = tieuDe;
            sheet.Range(1, 1, 1, cacCot.Count).Merge()
                .Style.Font.SetBold().Font.SetFontSize(14)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            sheet.Cell(2, 1).Value = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}";
            sheet.Cell(2, 1).Style.Font.SetItalic();

            // Dòng 3: tiêu đề cột
            const int dongTieuDe = 3;
            for (int i = 0; i < cacCot.Count; i++)
                sheet.Cell(dongTieuDe, i + 1).Value = cacCot[i].HeaderText;

            // Từ dòng 4: dữ liệu
            int dong = dongTieuDe + 1;
            foreach (DataGridViewRow hang in dgv.Rows)
            {
                if (hang.IsNewRow) continue;
                for (int i = 0; i < cacCot.Count; i++)
                    sheet.Cell(dong, i + 1).Value = ChuyenGiaTri(hang.Cells[cacCot[i].Index].Value);
                dong++;
                soDongDaXuat++;
            }

            // Định dạng bảng: kẻ viền, in đậm tiêu đề cột, tự giãn cột
            sheet.Range(dongTieuDe, 1, dong - 1, cacCot.Count).Style
                .Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Border.SetInsideBorder(XLBorderStyleValues.Thin);
            sheet.Range(dongTieuDe, 1, dongTieuDe, cacCot.Count).Style
                .Font.SetBold()
                .Fill.SetBackgroundColor(XLColor.LightGray);
            sheet.Columns().AdjustToContents();

            workbook.SaveAs(hopThoai.FileName);
        }
        catch (IOException)
        {
            MessageHelper.CanhBao("Không ghi được file. Có thể file đang mở trong Excel, hãy đóng file rồi thử lại.");
            return;
        }
        catch (Exception ex)
        {
            MessageHelper.XuLyLoi(ex);
            return;
        }

        if (MessageHelper.XacNhan($"Đã xuất {soDongDaXuat} dòng ra file:\n{hopThoai.FileName}\n\nMở file ngay?"))
        {
            try
            {
                Process.Start(new ProcessStartInfo(hopThoai.FileName) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageHelper.XuLyLoi(ex);
            }
        }
    }

    /// <summary>Giữ đúng kiểu số/ngày khi ghi vào ô Excel, còn lại ghi dạng chữ.</summary>
    private static XLCellValue ChuyenGiaTri(object? giaTri) => giaTri switch
    {
        null => Blank.Value,
        int so => (double)so,
        long so => (double)so,
        decimal so => (double)so,
        double so => so,
        DateTime ngay => ngay,
        DateOnly ngay => ngay.ToDateTime(TimeOnly.MinValue),
        bool b => b,
        _ => giaTri.ToString() ?? string.Empty
    };
}
