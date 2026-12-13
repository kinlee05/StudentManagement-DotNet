using QuanLySinhVien.Business.DTOs;
using QuanLySinhVien.Business.Services;
using QuanLySinhVien.Presentation.Helpers;

namespace QuanLySinhVien.Presentation;

/// <summary>Màn hình quản lý khoa: xem, tìm kiếm, sắp xếp, thêm, sửa, xóa, xuất Excel.</summary>
public partial class FrmKhoa : Form
{
    private readonly KhoaService _service = new();
    private bool _dangNap;   // true khi đang nạp ComboBox, tránh kích hoạt sự kiện thay đổi lựa chọn

    public FrmKhoa()
    {
        InitializeComponent();
    }

    // ===================== KHỞI TẠO =====================

    private void FrmKhoa_Load(object sender, EventArgs e)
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

        // Thứ tự khớp với enum SapXepKhoa
        cboSapXep.Items.Clear();
        cboSapXep.Items.AddRange(new object[] { "Mã khoa", "Tên khoa", "Số lớp (nhiều → ít)" });
        cboSapXep.SelectedIndex = 0;

        _dangNap = false;
    }

    // ===================== HIỂN THỊ DỮ LIỆU =====================

    /// <summary>Tải lại lưới theo từ khóa và cách sắp xếp đang chọn.</summary>
    private void NapLuoi()
    {
        var sapXep = (SapXepKhoa)Math.Max(cboSapXep.SelectedIndex, 0);

        var ds = _service.Tim(txtTimKiem.Text, sapXep);

        dgvKhoa.DataSource = ds;
        dgvKhoa.ClearSelection();
        lblTongSo.Text = $"Tổng: {ds.Count} khoa";
    }

    /// <summary>Đổi trạng thái giao diện: đang thêm mới hay đang sửa một khoa.</summary>
    private void DatCheDo(bool dangSua)
    {
        txtMaKhoa.ReadOnly = dangSua;        // không cho đổi khóa chính khi sửa
        btnThem.Enabled = !dangSua;
        btnSua.Enabled = dangSua;
        btnXoa.Enabled = dangSua;
    }

    private void XoaForm()
    {
        txtMaKhoa.Clear();
        txtTenKhoa.Clear();
        dgvKhoa.ClearSelection();
        DatCheDo(dangSua: false);
        txtMaKhoa.Focus();
    }

    /// <summary>Đọc dữ liệu các ô nhập thành DTO để gửi cho Service.</summary>
    private KhoaDto DocForm() => new()
    {
        MaKhoa = txtMaKhoa.Text,
        TenKhoa = txtTenKhoa.Text
    };

    // ===================== SỰ KIỆN: TÌM KIẾM / SẮP XẾP / XUẤT EXCEL =====================

    private void btnTim_Click(object sender, EventArgs e) => TaiLaiLuoi();

    private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;   // tránh tiếng "bíp" của Windows
            TaiLaiLuoi();
        }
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
        ExcelHelper.XuatTuLuoi(dgvKhoa, "Khoa", "DANH SÁCH KHOA");

    // ===================== SỰ KIỆN: CHỌN DÒNG TRÊN LƯỚI =====================

    private void dgvKhoa_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;                       // bấm vào tiêu đề cột
        if (dgvKhoa.Rows[e.RowIndex].DataBoundItem is not KhoaDto khoa) return;

        txtMaKhoa.Text = khoa.MaKhoa;
        txtTenKhoa.Text = khoa.TenKhoa;
        DatCheDo(dangSua: true);
    }

    // ===================== SỰ KIỆN: THÊM / SỬA / XÓA =====================

    private void btnThem_Click(object sender, EventArgs e)
    {
        try
        {
            _service.Them(DocForm());
            MessageHelper.ThongBao("Thêm khoa thành công.");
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
            MessageHelper.ThongBao("Cập nhật khoa thành công.");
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
        if (!MessageHelper.XacNhanXoa($"khoa {txtMaKhoa.Text} - {txtTenKhoa.Text}")) return;

        try
        {
            _service.Xoa(txtMaKhoa.Text.Trim().ToUpperInvariant());
            MessageHelper.ThongBao("Đã xóa khoa.");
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
