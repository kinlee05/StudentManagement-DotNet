using QuanLySinhVien.Business.DTOs;
using QuanLySinhVien.Business.Services;
using QuanLySinhVien.Presentation.Helpers;

namespace QuanLySinhVien.Presentation;

/// <summary>Màn hình quản lý lớp: xem, tìm kiếm, lọc theo khoa, sắp xếp, thêm, sửa, xóa, xuất Excel.</summary>
public partial class FrmLop : Form
{
    private readonly LopService _service = new();
    private bool _dangNap;   // true khi đang nạp ComboBox, tránh kích hoạt sự kiện thay đổi lựa chọn

    public FrmLop()
    {
        InitializeComponent();
    }

    // ===================== KHỞI TẠO =====================

    private void FrmLop_Load(object sender, EventArgs e)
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

        var dsKhoa = _service.LayDanhSachKhoa();

        // ComboBox lọc: thêm mục "Tất cả khoa" (MaKhoa rỗng) lên đầu
        var dsLoc = new List<KhoaItemDto> { new() { MaKhoa = "", TenKhoa = "-- Tất cả khoa --" } };
        dsLoc.AddRange(dsKhoa);
        cboLocKhoa.DataSource = dsLoc;
        cboLocKhoa.DisplayMember = nameof(KhoaItemDto.HienThi);
        cboLocKhoa.ValueMember = nameof(KhoaItemDto.MaKhoa);

        // ComboBox nhập liệu: dùng danh sách riêng để hai ComboBox không chọn chung nhau
        cboKhoa.DataSource = new List<KhoaItemDto>(dsKhoa);
        cboKhoa.DisplayMember = nameof(KhoaItemDto.HienThi);
        cboKhoa.ValueMember = nameof(KhoaItemDto.MaKhoa);

        // Thứ tự khớp với enum SapXepLop
        cboSapXep.Items.Clear();
        cboSapXep.Items.AddRange(new object[] { "Mã lớp", "Tên lớp", "Khoa", "Số sinh viên (nhiều → ít)" });
        cboSapXep.SelectedIndex = 0;

        _dangNap = false;
    }

    // ===================== HIỂN THỊ DỮ LIỆU =====================

    /// <summary>Tải lại lưới theo từ khóa, khoa và cách sắp xếp đang chọn.</summary>
    private void NapLuoi()
    {
        string? maKhoa = cboLocKhoa.SelectedValue as string;
        var sapXep = (SapXepLop)Math.Max(cboSapXep.SelectedIndex, 0);

        var ds = _service.Tim(txtTimKiem.Text, maKhoa, sapXep);

        dgvLop.DataSource = ds;
        dgvLop.ClearSelection();
        lblTongSo.Text = $"Tổng: {ds.Count} lớp";
    }

    /// <summary>Đổi trạng thái giao diện: đang thêm mới hay đang sửa một lớp.</summary>
    private void DatCheDo(bool dangSua)
    {
        txtMaLop.ReadOnly = dangSua;         // không cho đổi khóa chính khi sửa
        btnThem.Enabled = !dangSua;
        btnSua.Enabled = dangSua;
        btnXoa.Enabled = dangSua;
    }

    private void XoaForm()
    {
        txtMaLop.Clear();
        txtTenLop.Clear();
        cboKhoa.SelectedIndex = cboKhoa.Items.Count > 0 ? 0 : -1;
        dgvLop.ClearSelection();
        DatCheDo(dangSua: false);
        txtMaLop.Focus();
    }

    /// <summary>Đọc dữ liệu các ô nhập thành DTO để gửi cho Service.</summary>
    private LopDto DocForm() => new()
    {
        MaLop = txtMaLop.Text,
        TenLop = txtTenLop.Text,
        MaKhoa = cboKhoa.SelectedValue as string ?? ""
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

    private void cboLocKhoa_SelectedIndexChanged(object sender, EventArgs e)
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
        ExcelHelper.XuatTuLuoi(dgvLop, "Lop", "DANH SÁCH LỚP");

    // ===================== SỰ KIỆN: CHỌN DÒNG TRÊN LƯỚI =====================

    private void dgvLop_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;                       // bấm vào tiêu đề cột
        if (dgvLop.Rows[e.RowIndex].DataBoundItem is not LopDto lop) return;

        txtMaLop.Text = lop.MaLop;
        txtTenLop.Text = lop.TenLop;
        cboKhoa.SelectedValue = lop.MaKhoa;
        DatCheDo(dangSua: true);
    }

    // ===================== SỰ KIỆN: THÊM / SỬA / XÓA =====================

    private void btnThem_Click(object sender, EventArgs e)
    {
        try
        {
            _service.Them(DocForm());
            MessageHelper.ThongBao("Thêm lớp thành công.");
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
            MessageHelper.ThongBao("Cập nhật lớp thành công.");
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
        if (!MessageHelper.XacNhanXoa($"lớp {txtMaLop.Text} - {txtTenLop.Text}")) return;

        try
        {
            _service.Xoa(txtMaLop.Text.Trim().ToUpperInvariant());
            MessageHelper.ThongBao("Đã xóa lớp.");
            NapLuoi();
            XoaForm();
        }
        catch (Exception ex)
        {
            MessageHelper.XuLyLoi(ex);
        }
    }

    /// <summary>Làm trống ô nhập và nạp lại danh sách khoa (phòng khi vừa thêm khoa ở form Khoa).</summary>
    private void btnLamMoi_Click(object sender, EventArgs e)
    {
        try
        {
            NapComboBox();
            NapLuoi();
        }
        catch (Exception ex)
        {
            MessageHelper.XuLyLoi(ex);
        }
        XoaForm();
    }
}
