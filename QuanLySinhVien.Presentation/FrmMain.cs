using QuanLySinhVien.Presentation.Helpers;

namespace QuanLySinhVien.Presentation;

/// <summary>Form chính: chứa menu điều hướng và mở các form chức năng dạng MDI.</summary>
public partial class FrmMain : Form
{
    public FrmMain()
    {
        InitializeComponent();
        BuildMenu();
    }

    /// <summary>Dựng menu điều hướng bằng code để dễ đọc và dễ thêm mục mới.</summary>
    private void BuildMenu()
    {
        var menu = new MenuStrip();

        var heThong = new ToolStripMenuItem("&Hệ thống");
        heThong.DropDownItems.Add(Item("&Thoát", (s, e) => Close()));

        var danhMuc = new ToolStripMenuItem("&Danh mục");
        danhMuc.DropDownItems.Add(Item("&Khoa", (s, e) => MoForm<FrmKhoa>()));
        danhMuc.DropDownItems.Add(Item("&Lớp", (s, e) => MoForm<FrmLop>()));
        danhMuc.DropDownItems.Add(Item("&Môn học", (s, e) => MoForm<FrmMonHoc>()));

        var sinhVien = new ToolStripMenuItem("&Sinh viên");
        sinhVien.DropDownItems.Add(Item("&Quản lý sinh viên", (s, e) => MoForm<FrmSinhVien>()));
        sinhVien.DropDownItems.Add(Item("&Tra cứu sinh viên", (s, e) => MoForm<FrmTraCuuSinhVien>()));

        var hocPhan = new ToolStripMenuItem("&Học phần");
        hocPhan.DropDownItems.Add(Item("&Lớp học phần", (s, e) => MoForm<FrmLopHocPhan>()));
        hocPhan.DropDownItems.Add(Item("&Đăng ký học phần", (s, e) => MoForm<FrmDangKy>()));
        hocPhan.DropDownItems.Add(Item("&Nhập điểm", (s, e) => MoForm<FrmNhapDiem>()));

        var thongKe = Item("T&hống kê", (s, e) => MoForm<FrmThongKe>());

        menu.Items.AddRange(new ToolStripItem[] { heThong, danhMuc, sinhVien, hocPhan, thongKe });
        MainMenuStrip = menu;
        Controls.Add(menu);
    }

    private static ToolStripMenuItem Item(string text, EventHandler onClick)
    {
        var item = new ToolStripMenuItem(text);
        item.Click += onClick;
        return item;
    }

    /// <summary>
    /// Mở form con trong khung chính. Nếu form đó đã mở thì chỉ đưa lên trước,
    /// không mở trùng.
    /// </summary>
    private void MoForm<T>() where T : Form, new()
    {
        try
        {
            var daMo = MdiChildren.OfType<T>().FirstOrDefault();
            if (daMo != null)
            {
                daMo.Activate();
                return;
            }

            var form = new T { MdiParent = this };
            form.WindowState = FormWindowState.Maximized;
            form.Show();
        }
        catch (Exception ex)
        {
            MessageHelper.XuLyLoi(ex);
        }
    }

    /// <summary>Hỏi xác nhận trước khi đóng ứng dụng.</summary>
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.UserClosing &&
            !MessageHelper.XacNhan("Bạn có chắc muốn thoát chương trình?"))
        {
            e.Cancel = true;
        }
        base.OnFormClosing(e);
    }
}