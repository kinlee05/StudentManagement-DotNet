using QuanLySinhVien.Business.DTOs;
using QuanLySinhVien.Business.Services;
using QuanLySinhVien.Presentation.Helpers;

namespace QuanLySinhVien.Presentation;

/// <summary>Màn hình quản lý sinh viên: xem, tìm kiếm, thêm, sửa, xóa. Là mẫu cho các form CRUD khác.</summary>
public partial class FrmSinhVien : Form
{
    private readonly SinhVienService _service = new();
    private bool _dangNap;   // true khi đang nạp ComboBox, tránh kích hoạt sự kiện thay đổi lựa chọn

    public FrmSinhVien()
    {
        InitializeComponent();
    }

    // ===================== KHỞI TẠO =====================

    private void FrmSinhVien_Load(object sender, EventArgs e)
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

        var dsLop = _service.LayDanhSachLop();

        // ComboBox lọc: thêm mục "Tất cả lớp" (MaLop rỗng) lên đầu
        var dsLoc = new List<LopItemDto> { new() { MaLop = "", TenLop = "-- Tất cả lớp --" } };
        dsLoc.AddRange(dsLop);
        cboLocLop.DataSource = dsLoc;
        cboLocLop.DisplayMember = nameof(LopItemDto.HienThi);
        cboLocLop.ValueMember = nameof(LopItemDto.MaLop);

        // ComboBox nhập liệu: dùng danh sách riêng để hai ComboBox không chọn chung nhau
        cboLop.DataSource = new List<LopItemDto>(dsLop);
        cboLop.DisplayMember = nameof(LopItemDto.HienThi);
        cboLop.ValueMember = nameof(LopItemDto.MaLop);

        cboGioiTinh.Items.Clear();
        cboGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ" });

        // Thứ tự khớp với enum SapXepSinhVien
        cboSapXep.Items.Clear();
        cboSapXep.Items.AddRange(new object[] { "Mã SV", "Họ tên", "Lớp", "Ngày sinh (mới → cũ)" });
        cboSapXep.SelectedIndex = 0;

        _dangNap = false;
    }

    // ===================== HIỂN THỊ DỮ LIỆU =====================

    /// <summary>Tải lại lưới theo từ khóa, lớp và cách sắp xếp đang chọn.</summary>
    private void NapLuoi()
    {
        string? maLop = cboLocLop.SelectedValue as string;
        var sapXep = (SapXepSinhVien)Math.Max(cboSapXep.SelectedIndex, 0);

        var ds = _service.Tim(txtTimKiem.Text, maLop, sapXep);

        dgvSinhVien.DataSource = ds;
        dgvSinhVien.Columns[nameof(SinhVienDto.NgaySinh)].DefaultCellStyle.Format = "dd/MM/yyyy";
        dgvSinhVien.ClearSelection();
        lblTongSo.Text = $"Tổng: {ds.Count} sinh viên";
    }

    /// <summary>Đổi trạng thái giao diện: đang thêm mới hay đang sửa một sinh viên.</summary>
    private void DatCheDo(bool dangSua)
    {
        txtMaSV.ReadOnly = dangSua;          // không cho đổi khóa chính khi sửa
        btnThem.Enabled = !dangSua;
        btnSua.Enabled = dangSua;
        btnXoa.Enabled = dangSua;
    }

    private void XoaForm()
    {
        txtMaSV.Clear();
        txtHoTen.Clear();
        txtEmail.Clear();
        dtpNgaySinh.Value = new DateTime(2004, 1, 1);
        cboGioiTinh.SelectedIndex = -1;
        cboLop.SelectedIndex = cboLop.Items.Count > 0 ? 0 : -1;
        dgvSinhVien.ClearSelection();
        DatCheDo(dangSua: false);
        txtMaSV.Focus();
    }

    /// <summary>Đọc dữ liệu các ô nhập thành DTO để gửi cho Service.</summary>
    private SinhVienDto DocForm() => new()
    {
        MaSv = txtMaSV.Text,
        HoTen = txtHoTen.Text,
        NgaySinh = DateOnly.FromDateTime(dtpNgaySinh.Value),
        GioiTinh = cboGioiTinh.Text,
        Email = txtEmail.Text,
        MaLop = cboLop.SelectedValue as string ?? ""
    };

    // ===================== SỰ KIỆN: TÌM KIẾM / LỌC / SẮP XẾP =====================

    private void btnTim_Click(object sender, EventArgs e) => TaiLaiLuoi();

    private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;   // tránh tiếng "bíp" của Windows
            TaiLaiLuoi();
        }
    }

    private void cboLocLop_SelectedIndexChanged(object sender, EventArgs e)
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

    // ===================== SỰ KIỆN: CHỌN DÒNG TRÊN LƯỚI =====================

    private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;                       // bấm vào tiêu đề cột
        if (dgvSinhVien.Rows[e.RowIndex].DataBoundItem is not SinhVienDto sv) return;

        txtMaSV.Text = sv.MaSv;
        txtHoTen.Text = sv.HoTen;
        dtpNgaySinh.Value = sv.NgaySinh.ToDateTime(TimeOnly.MinValue);
        cboGioiTinh.Text = sv.GioiTinh;
        txtEmail.Text = sv.Email;
        cboLop.SelectedValue = sv.MaLop;
        DatCheDo(dangSua: true);
    }

    // ===================== SỰ KIỆN: THÊM / SỬA / XÓA =====================

    private void btnThem_Click(object sender, EventArgs e)
    {
        try
        {
            _service.Them(DocForm());
            MessageHelper.ThongBao("Thêm sinh viên thành công.");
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
            MessageHelper.ThongBao("Cập nhật sinh viên thành công.");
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
        if (!MessageHelper.XacNhanXoa($"sinh viên {txtMaSV.Text} - {txtHoTen.Text}")) return;

        try
        {
            _service.Xoa(txtMaSV.Text.Trim().ToUpperInvariant());
            MessageHelper.ThongBao("Đã xóa sinh viên.");
            NapLuoi();
            XoaForm();
        }
        catch (Exception ex)
        {
            MessageHelper.XuLyLoi(ex);
        }
    }

    private void btnLamMoi_Click(object sender, EventArgs e) => XoaForm();

    private void dgvSinhVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {

    }
}