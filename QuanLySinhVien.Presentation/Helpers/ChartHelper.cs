using System.Drawing.Drawing2D;
using System.Reflection;

namespace QuanLySinhVien.Presentation.Helpers;

/// <summary>Vẽ biểu đồ cột và biểu đồ tròn bằng GDI+, dùng trong sự kiện Paint của Panel.</summary>
public static class ChartHelper
{
    private static readonly Color[] BangMau =
    {
        Color.SteelBlue, Color.SeaGreen, Color.Goldenrod, Color.IndianRed,
        Color.MediumPurple, Color.Teal, Color.SlateGray, Color.Chocolate
    };

    /// <summary>Gọi một lần cho mỗi Panel vẽ biểu đồ: chống nhấp nháy và vẽ lại khi đổi kích thước.</summary>
    public static void ChuanBi(Control c)
    {
        typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
            ?.SetValue(c, true);
        c.Resize += (s, e) => c.Invalidate();
    }

    /// <summary>
    /// Biểu đồ cột. giaTriToiDa = null thì trục tự lấy theo dữ liệu (làm tròn lên bội của 4).
    /// </summary>
    public static void VeCot(Graphics g, Rectangle vung, string tieuDe,
        IReadOnlyList<(string Nhan, decimal GiaTri)> diem, string dinhDang = "0", decimal? giaTriToiDa = null)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.White);
        VeTieuDe(g, vung, tieuDe);

        if (diem.Count == 0 || diem.All(d => d.GiaTri == 0))
        {
            VeThongBao(g, vung, "Chưa có dữ liệu");
            return;
        }

        const int leTrai = 50, lePhai = 20, leTren = 45, leDuoi = 50;
        var plot = new Rectangle(vung.X + leTrai, vung.Y + leTren,
            vung.Width - leTrai - lePhai, vung.Height - leTren - leDuoi);
        if (plot.Width < 60 || plot.Height < 60) return;

        decimal toiDa = giaTriToiDa ?? Math.Max(4m, Math.Ceiling(diem.Max(d => d.GiaTri) / 4m) * 4m);

        using var font = new Font("Segoe UI", 9F);
        using var luoi = new Pen(Color.Gainsboro);
        var canPhai = new StringFormat { Alignment = StringAlignment.Far };
        var canGiua = new StringFormat { Alignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };

        // Lưới ngang và nhãn trục tung
        for (int i = 0; i <= 4; i++)
        {
            float y = plot.Bottom - plot.Height * i / 4f;
            g.DrawLine(luoi, plot.Left, y, plot.Right, y);
            g.DrawString((toiDa * i / 4).ToString(dinhDang), font, Brushes.Gray,
                new RectangleF(vung.X, y - 8, leTrai - 6, 16), canPhai);
        }

        // Các cột
        float rongO = (float)plot.Width / diem.Count;
        float rongCot = Math.Min(rongO * 0.6f, 80f);
        for (int i = 0; i < diem.Count; i++)
        {
            float cao = (float)(diem[i].GiaTri / toiDa) * plot.Height;
            var cot = new RectangleF(plot.Left + rongO * i + (rongO - rongCot) / 2, plot.Bottom - cao, rongCot, cao);

            using (var co = new SolidBrush(BangMau[i % BangMau.Length]))
                g.FillRectangle(co, cot);

            // Giá trị trên đầu cột và nhãn dưới trục hoành
            g.DrawString(diem[i].GiaTri.ToString(dinhDang), font, Brushes.Black,
                new RectangleF(plot.Left + rongO * i, cot.Top - 18, rongO, 16), canGiua);
            g.DrawString(diem[i].Nhan, font, Brushes.Black,
                new RectangleF(plot.Left + rongO * i, plot.Bottom + 4, rongO, 34), canGiua);
        }
        g.DrawLine(Pens.Black, plot.Left, plot.Bottom, plot.Right, plot.Bottom);
    }

    /// <summary>Biểu đồ tròn kèm chú thích bên phải (nhãn, giá trị, phần trăm).</summary>
    public static void VeTron(Graphics g, Rectangle vung, string tieuDe,
        IReadOnlyList<(string Nhan, decimal GiaTri)> diem)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.White);
        VeTieuDe(g, vung, tieuDe);

        decimal tong = diem.Sum(d => d.GiaTri);
        if (diem.Count == 0 || tong <= 0)
        {
            VeThongBao(g, vung, "Chưa có dữ liệu");
            return;
        }

        int canh = Math.Min(vung.Width - 240, vung.Height - 70);
        if (canh < 80) canh = Math.Max(Math.Min(vung.Width, vung.Height) - 70, 0);
        if (canh < 40) return;

        var hinh = new Rectangle(vung.X + 20, vung.Y + 50, canh, canh);
        float gocBatDau = -90f;   // bắt đầu từ đỉnh, đi theo chiều kim đồng hồ
        for (int i = 0; i < diem.Count; i++)
        {
            float goc = (float)(diem[i].GiaTri / tong) * 360f;
            if (goc <= 0) continue;
            using var co = new SolidBrush(BangMau[i % BangMau.Length]);
            g.FillPie(co, hinh, gocBatDau, goc);
            g.DrawPie(Pens.White, hinh, gocBatDau, goc);
            gocBatDau += goc;
        }

        // Chú thích
        using var font = new Font("Segoe UI", 9.5F);
        float x = hinh.Right + 24, y = vung.Y + 60;
        for (int i = 0; i < diem.Count; i++)
        {
            using (var co = new SolidBrush(BangMau[i % BangMau.Length]))
                g.FillRectangle(co, x, y + 2, 14, 14);
            g.DrawString($"{diem[i].Nhan}: {diem[i].GiaTri:0} ({diem[i].GiaTri / tong:P0})",
                font, Brushes.Black, x + 22, y);
            y += 26;
        }
    }

    private static void VeTieuDe(Graphics g, Rectangle vung, string tieuDe)
    {
        using var font = new Font("Segoe UI", 11F, FontStyle.Bold);
        g.DrawString(tieuDe, font, Brushes.Black,
            new RectangleF(vung.X, vung.Y + 8, vung.Width, 26),
            new StringFormat { Alignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter });
    }

    private static void VeThongBao(Graphics g, Rectangle vung, string noiDung)
    {
        using var font = new Font("Segoe UI", 10F, FontStyle.Italic);
        g.DrawString(noiDung, font, Brushes.Gray,
            new RectangleF(vung.X, vung.Y + vung.Height / 2f - 10, vung.Width, 20),
            new StringFormat { Alignment = StringAlignment.Center });
    }
}