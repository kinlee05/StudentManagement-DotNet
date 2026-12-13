using QuanLySinhVien.Business.DTOs;
using QuanLySinhVien.Business.Services;
using QuanLySinhVien.Presentation.Helpers;

namespace QuanLySinhVien.Presentation;

/// <summary>Màn hình đăng ký học phần: chọn sinh viên và học kỳ, đăng ký hoặc hủy lớp học phần.</summary>
public partial class FrmDangKy : Form
{
    private readonly DangKyService _service = new();
    private bool _dangNap;   // true khi đang nạp ComboBox, tránh kích hoạt tải dữ liệu nhiều lần

    private readonly ComboBox cboSinhVien = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 280 };
    private readonly Label lblTongTinChi = new()
    {
        AutoSize = true,
        Font = new Font("Segoe UI", 10F, FontStyle.Bold),
        Margin = new Padding(24, 6, 3, 0)
    };
    private readonly DataGridView dgvLop = new();
    private readonly DataGridView dgvDangKy = new();
    private readonly Button btnDangKy = new() { Text = "Đăng ký lớp đã chọn" };
    private readonly Button btnHuy = new() { Text = "Hủy đăng ký đã chọn" };

    public FrmDangKy()
    {
        InitializeComponent();
        BuildUi();
    }

    // ===================== DỰNG GIAO DIỆN =====================

    private void BuildUi()
    {
        Text = "Đăng ký học phần";

        // Khung gốc: 3 hàng (thanh chọn | lưới lớp học phần | lưới đã đăng ký)
        var goc = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(8)
        };
        goc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        goc.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        goc.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        Controls.Add(goc);

        var thanhTren = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = false };
        thanhTren.Controls.Add(Nhan("Sinh viên:"));
        thanhTren.Controls.Add(cboSinhVien);
        thanhTren.Controls.Add(Nhan("Học kỳ:"));
        thanhTren.Controls.Add(cboKyHoc);
        thanhTren.Controls.Add(lblTongTinChi);

        goc.Controls.Add(thanhTren, 0, 0);
        goc.Controls.Add(TaoKhu("Lớp học phần đang mở trong học kỳ", dgvLop, btnDangKy), 0, 1);
        goc.Controls.Add(TaoKhu("Học phần đã đăng ký của sinh viên", dgvDangKy, btnHuy), 0, 2);

        cboSinhVien.SelectedIndexChanged += (s, e) => { if (!_dangNap) TaiDuLieu(); };
        cboKyHoc.SelectedIndexChanged += (s, e) => { if (!_dangNap) TaiDuLieu(); };
        btnDangKy.Click += btnDangKy_Click;
        btnHuy.Click += btnHuy_Click;
        Load += FrmDangKy_Load;
    }

    private static Label Nhan(string text) =>
        new() { Text = text, AutoSize = true, Margin = new Padding(12, 7, 3, 0) };

    /// <summary>Một khu gồm tiêu đề, lưới dữ liệu và nút thao tác bên dưới.</summary>
    private static GroupBox TaoKhu(string tieuDe, DataGridView dgv, Button nut)
    {
        CauHinhLuoi(dgv);
        nut.AutoSize = true;
        nut.Padding = new Padding(8, 2, 8, 2);

        var bang = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        bang.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        bang.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        bang.Controls.Add(dgv, 0, 0);
        bang.Controls.Add(nut, 0, 1);

        var khu = new GroupBox { Text = tieuDe, Dock = DockStyle.Fill };
        khu.Controls.Add(bang);
        return khu;
    }

    private static void CauHinhLuoi(DataGridView dgv)
    {
        dgv.Dock = DockStyle.Fill;
        dgv.ReadOnly = true;
        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.MultiSelect = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.RowHeadersVisible = false;
        dgv.BackgroundColor = SystemColors.Window;
    }

    // ===================== TẢI DỮ LIỆU =====================

    private void FrmDangKy_Load(object? sender, EventArgs e)
    {
        try
        {
            _dangNap = true;

            cboSinhVien.DisplayMember = nameof(SinhVienItemDto.HienThi);
            cboSinhVien.ValueMember = nameof(SinhVienItemDto.MaSv);
            cboSinhVien.DataSource = _service.LayDanhSachSinhVien();

            cboKyHoc.DisplayMember = nameof(KyHocDto.HienThi);
            cboKyHoc.DataSource = _service.LayDanhSachKyHoc();   // học kỳ mới nhất nằm đầu và được chọn sẵn

            _dangNap = false;
            TaiDuLieu();
        }
        catch (Exception ex)
        {
            _dangNap = false;
            MessageHelper.XuLyLoi(ex);
        }
    }

    /// <summary>Tải lại cả hai lưới và tổng tín chỉ theo sinh viên và học kỳ đang chọn.</summary>
    private void TaiDuLieu()
    {
        try
        {
            if (cboSinhVien.SelectedValue is not string maSv || cboKyHoc.SelectedItem is not KyHocDto ky)
                return;

            dgvLop.DataSource = _service.LayLopHocPhanMo(ky.HocKy, ky.NamHoc, maSv);
            dgvDangKy.DataSource = _service.LayDangKy(maSv, ky.HocKy, ky.NamHoc);

            var cotNgay = dgvDangKy.Columns[nameof(DangKyDto.NgayDangKy)];
            if (cotNgay != null) cotNgay.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

            TaoMauDong();
            dgvLop.ClearSelection();
            dgvDangKy.ClearSelection();

            int tong = _service.TongTinChi(maSv, ky.HocKy, ky.NamHoc);
            lblTongTinChi.Text = $"Tổng tín chỉ đang đăng ký: {tong}/{DangKyService.TinChiToiDa}";
            lblTongTinChi.ForeColor = tong >= DangKyService.TinChiToiDa ? Color.Firebrick : SystemColors.ControlText;
        }
        catch (Exception ex)
        {
            MessageHelper.XuLyLoi(ex);
        }
    }

    /// <summary>Tô màu: lớp đã đăng ký (xanh nhạt), lớp hết chỗ (xám); đăng ký đã hủy (chữ xám).</summary>
    private void TaoMauDong()
    {
        foreach (DataGridViewRow r in dgvLop.Rows)
        {
            if (r.DataBoundItem is LopHocPhanDto l)
                r.DefaultCellStyle.BackColor = l.DaDangKy ? Color.Honeydew
                                             : l.HetCho ? Color.Gainsboro
                                             : Color.Empty;
        }
        foreach (DataGridViewRow r in dgvDangKy.Rows)
        {
            if (r.DataBoundItem is DangKyDto d && d.TrangThai == "Đã hủy")
                r.DefaultCellStyle.ForeColor = Color.Gray;
        }
    }

    // ===================== SỰ KIỆN: ĐĂNG KÝ / HỦY =====================

    private void btnDangKy_Click(object? sender, EventArgs e)
    {
        if (cboSinhVien.SelectedValue is not string maSv) return;

        if (dgvLop.SelectedRows.Count == 0 || dgvLop.SelectedRows[0].DataBoundItem is not LopHocPhanDto lop)
        {
            MessageHelper.CanhBao("Vui lòng chọn lớp học phần cần đăng ký.");
            return;
        }

        if (!MessageHelper.XacNhan($"Đăng ký lớp {lop.MaLhp} - {lop.TenMon} cho sinh viên {cboSinhVien.Text}?"))
            return;

        try
        {
            _service.DangKy(maSv, lop.MaLhp);
            MessageHelper.ThongBao("Đăng ký học phần thành công.");
        }
        catch (Exception ex)
        {
            MessageHelper.XuLyLoi(ex);
        }
        TaiDuLieu();   // tải lại dù thành công hay lỗi để sĩ số hiển thị luôn đúng
    }

    private void btnHuy_Click(object? sender, EventArgs e)
    {
        if (dgvDangKy.SelectedRows.Count == 0 || dgvDangKy.SelectedRows[0].DataBoundItem is not DangKyDto dk)
        {
            MessageHelper.CanhBao("Vui lòng chọn đăng ký cần hủy.");
            return;
        }

        if (!MessageHelper.XacNhan($"Hủy đăng ký môn {dk.TenMon} (lớp {dk.MaLhp})?")) return;

        try
        {
            _service.Huy(dk.MaDk);
            MessageHelper.ThongBao("Đã hủy đăng ký.");
        }
        catch (Exception ex)
        {
            MessageHelper.XuLyLoi(ex);
        }
        TaiDuLieu();
    }


}