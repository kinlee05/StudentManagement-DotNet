using QuanLySinhVien.Business.DTOs;
using QuanLySinhVien.Business.Services;
using QuanLySinhVien.Presentation.Helpers;

namespace QuanLySinhVien.Presentation;

/// <summary>Màn hình quản lý môn học: xem, tìm kiếm, lọc theo số tín chỉ, sắp xếp, thêm, sửa, xóa, xuất Excel.</summary>
public partial class FrmMonHoc : Form
{
    private readonly MonHocService _service = new();
    private bool _dangNap;   // true khi đang nạp ComboBox, tránh kích hoạt sự kiện thay đổi lựa chọn

    public FrmMonHoc()
    {
        InitializeComponent();
    }

    // ===================== KHỞI TẠO =====================

    private void FrmMonHoc_Load(object sender, EventArgs e)
    {
        try
        {
            NapComboBox();
            NapLuoi();
            DatCheDo(dangSua: false);
        }
        catch (Exception ex)
        {
            MessageHelper.XuLyLoi(ex);
        }
    }

    private void NapComboBox()
    {
        _dangNap = true;

        // ComboBox lọc số tín chỉ: mục đầu là "Tất cả", sau đó là 1..10
        cboLocTinChi.Items.Clear();
        cboLocTinChi.Items.Add("-- Tất cả --");
        for (int tc = MonHocService.SoTinChiToiThieu; tc <= MonHocService.SoTinChiToiDa; tc++)
            cboLocTinChi.Items.Add(tc);
        cboLocTinChi.SelectedIndex = 0;

        // Thứ tự khớp với enum SapXepMonHoc
        cboSapXep.Items.Clear();
        cboSapXep.Items.AddRange(new object[] { "Mã môn", "Tên môn", "Số tín chỉ (nhiều → ít)" });
        cboSapXep.SelectedIndex = 0;

        nudSoTinChi.Minimum = MonHocService.SoTinChiToiThieu;
        nudSoTinChi.Maximum = MonHocService.SoTinChiToiDa;

        _dangNap = false;
    }

    // ===================== HIỂN THỊ DỮ LIỆU =====================

    /// <summary>Tải lại lưới theo từ khóa, số tín chỉ và cách sắp xếp đang chọn.</summary>
    private void NapLuoi()
    {
        int? soTinChi = cboLocTinChi.SelectedItem as int?;   // null khi chọn "Tất cả"
        var sapXep = (SapXepMonHoc)Math.Max(cboSapXep.SelectedIndex, 0);

        var ds = _service.Tim(txtTimKiem.Text, soTinChi, sapXep);

        dgvMonHoc.DataSource = ds;
        dgvMonHoc.ClearSelection();
        lblTongSo.Text = $"Tổng: {ds.Count} môn";
    }

    /// <summary>Đổi trạng thái giao diện: đang thêm mới hay đang sửa một môn học.</summary>
    private void DatCheDo(bool dangSua)
    {
        txtMaMon.ReadOnly = dangSua;         // không cho đổi khóa chính khi sửa
        btnThem.Enabled = !dangSua;
        btnSua.Enabled = dangSua;
        btnXoa.Enabled = dangSua;
    }

    private void XoaForm()
    {
        txtMaMon.Clear();
        txtTenMon.Clear();
        nudSoTinChi.Value = 3;
        dgvMonHoc.ClearSelection();
        DatCheDo(dangSua: false);
        txtMaMon.Focus();
    }

    /// <summary>Đọc dữ liệu các ô nhập thành DTO để gửi cho Service.</summary>
    private MonHocDto DocForm() => new()
    {
        MaMon = txtMaMon.Text,
        TenMon = txtTenMon.Text,
        SoTinChi = (int)nudSoTinChi.Value
    };

    // ===================== SỰ KIỆN: TÌM KIẾM / LỌC / SẮP XẾP / XUẤT EXCEL =====================

    private void btnTim_Click(object sender, EventArgs e) => TaiLaiLuoi();

    private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;   // tránh tiếng "bíp" của Windows
            TaiLaiLuoi();
        }
    }

    private void cboLocTinChi_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!_dangNap) TaiLaiLuoi();
    }

    private void cboSapXep_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!_dangNap) TaiLaiLuoi();
    }

    private void TaiLaiLuoi()
    {
        try { NapLuoi(); }
        catch (Exception ex) { MessageHelper.XuLyLoi(ex); }
    }

    private void btnXuatExcel_Click(object sender, EventArgs e) =>
        ExcelHelper.XuatTuLuoi(dgvMonHoc, "MonHoc", "DANH SÁCH MÔN HỌC");

    // ===================== SỰ KIỆN: CHỌN DÒNG TRÊN LƯỚI =====================

    private void dgvMonHoc_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;                       // bấm vào tiêu đề cột
        if (dgvMonHoc.Rows[e.RowIndex].DataBoundItem is not MonHocDto mon) return;

        txtMaMon.Text = mon.MaMon;
        txtTenMon.Text = mon.TenMon;
        nudSoTinChi.Value = Math.Clamp(mon.SoTinChi, MonHocService.SoTinChiToiThieu, MonHocService.SoTinChiToiDa);
        DatCheDo(dangSua: true);
    }

    // ===================== SỰ KIỆN: THÊM / SỬA / XÓA =====================

    private void btnThem_Click(object sender, EventArgs e)
    {
        try
        {
            _service.Them(DocForm());
            MessageHelper.ThongBao("Thêm môn học thành công.");
            NapLuoi();
            XoaForm();
        }
        catch (Exception ex)
        {
            MessageHelper.XuLyLoi(ex);
        }
    }

    private void btnSua_Click(object sender, EventArgs e)
    {
        try
        {
            _service.Sua(DocForm());
            MessageHelper.ThongBao("Cập nhật môn học thành công.");
            NapLuoi();
            XoaForm();
        }
        catch (Exception ex)
        {
            MessageHelper.XuLyLoi(ex);
        }
    }

    private void btnXoa_Click(object sender, EventArgs e)
    {
        if (!MessageHelper.XacNhanXoa($"môn học {txtMaMon.Text} - {txtTenMon.Text}")) return;

        try
        {
            _service.Xoa(txtMaMon.Text.Trim().ToUpperInvariant());
            MessageHelper.ThongBao("Đã xóa môn học.");
            NapLuoi();
            XoaForm();
        }
        catch (Exception ex)
        {
            MessageHelper.XuLyLoi(ex);
        }
    }

    private void btnLamMoi_Click(object sender, EventArgs e) => XoaForm();
}
