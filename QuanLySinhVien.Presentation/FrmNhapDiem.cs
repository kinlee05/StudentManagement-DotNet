using System.Globalization;
using QuanLySinhVien.Business.DTOs;
using QuanLySinhVien.Business.Services;
using QuanLySinhVien.Presentation.Helpers;

namespace QuanLySinhVien.Presentation;

/// <summary>Nhập điểm theo lớp học phần và xem bảng điểm, GPA của sinh viên.</summary>
public partial class FrmNhapDiem : Form
{
    private readonly DiemService _diemService = new();
    private readonly GpaService _gpaService = new();
    private readonly DangKyService _dangKyService = new();   // dùng lại danh sách học kỳ và sinh viên
    private bool _dangNap;   // true khi đang nạp dữ liệu, tránh kích hoạt sự kiện thay đổi lựa chọn
    private bool _daKhoiTao;

    public FrmNhapDiem()
    {
        InitializeComponent();
    }

    // ===================== KHỞI TẠO =====================

    private void FrmNhapDiem_Load(object sender, EventArgs e)
    {
        try
        {
            _dangNap = true;

            cboKyHoc.DisplayMember = nameof(KyHocDto.HienThi);
            cboKyHoc.DataSource = _dangKyService.LayDanhSachKyHoc();

            cboSinhVien.DisplayMember = nameof(SinhVienItemDto.HienThi);
            cboSinhVien.ValueMember = nameof(SinhVienItemDto.MaSv);
            cboSinhVien.DataSource = _dangKyService.LayDanhSachSinhVien();

            _dangNap = false;
            NapLopHocPhan();
            _daKhoiTao = true;
        }
        catch (Exception ex)
        {
            _dangNap = false;
            MessageHelper.XuLyLoi(ex);
        }
    }

    // ===================== TAB NHẬP ĐIỂM: TẢI DỮ LIỆU =====================

    protected override void OnActivated(EventArgs e)
    {
        base.OnActivated(e);
        if (!_daKhoiTao || _dangNap) return;

        try
        {
            _dangNap = true;
            var kyCu = cboKyHoc.SelectedItem as KyHocDto;
            var danhSachKy = _dangKyService.LayDanhSachKyHoc();

            cboKyHoc.DisplayMember = nameof(KyHocDto.HienThi);
            cboKyHoc.DataSource = danhSachKy;

            if (kyCu != null)
            {
                var kyGiongCu = danhSachKy.FirstOrDefault(k => k.HocKy == kyCu.HocKy && k.NamHoc == kyCu.NamHoc);
                if (kyGiongCu != null) cboKyHoc.SelectedItem = kyGiongCu;
            }

            _dangNap = false;
            NapLopHocPhan();
        }
        catch (Exception ex)
        {
            _dangNap = false;
            MessageHelper.XuLyLoi(ex);
        }
    }

    private void cboKyHoc_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!_dangNap) NapLopHocPhan();
    }

    private void cboLopHocPhan_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!_dangNap) NapBangDiem();
    }

    private void NapLopHocPhan()
    {
        try
        {
            if (cboKyHoc.SelectedItem is not KyHocDto ky) return;

            _dangNap = true;
            cboLopHocPhan.DisplayMember = nameof(LopHocPhanItemDto.HienThi);
            cboLopHocPhan.ValueMember = nameof(LopHocPhanItemDto.MaLhp);
            cboLopHocPhan.DataSource = _diemService.LayLopHocPhanTheoKy(ky.HocKy, ky.NamHoc);
            _dangNap = false;

            NapBangDiem();
        }
        catch (Exception ex)
        {
            _dangNap = false;
            MessageHelper.XuLyLoi(ex);
        }
    }

    /// <summary>Tải lưới điểm của lớp học phần đang chọn, rồi chọn sẵn dòng chỉ định.</summary>
    private void NapBangDiem(int chonDong = 0)
    {
        try
        {
            _dangNap = true;
            dgvDiem.DataSource = cboLopHocPhan.SelectedValue is string maLhp
                ? _diemService.LayBangDiem(maLhp)
                : null;

            DinhDang(dgvDiem, nameof(DiemDto.DiemQuaTrinh), "0.0#");
            DinhDang(dgvDiem, nameof(DiemDto.DiemThi), "0.0#");
            DinhDang(dgvDiem, nameof(DiemDto.DiemTongKet), "0.0");
            DinhDang(dgvDiem, nameof(DiemDto.Diem4), "0.0");
            _dangNap = false;

            if (dgvDiem.Rows.Count > 0)
                ChonDong(Math.Min(chonDong, dgvDiem.Rows.Count - 1));
            else
                DienO(null);
        }
        catch (Exception ex)
        {
            _dangNap = false;
            MessageHelper.XuLyLoi(ex);
        }
    }

    private static void DinhDang(DataGridView dgv, string tenCot, string dinhDang)
    {
        var cot = dgv.Columns[tenCot];
        if (cot != null) cot.DefaultCellStyle.Format = dinhDang;
    }

    private void ChonDong(int chiSo)
    {
        _dangNap = true;
        dgvDiem.ClearSelection();
        dgvDiem.Rows[chiSo].Selected = true;
        dgvDiem.CurrentCell = dgvDiem.Rows[chiSo].Cells[0];
        _dangNap = false;

        DienO(dgvDiem.Rows[chiSo].DataBoundItem as DiemDto);
    }

    private void dgvDiem_SelectionChanged(object sender, EventArgs e)
    {
        if (_dangNap) return;
        if (dgvDiem.SelectedRows.Count > 0)
            DienO(dgvDiem.SelectedRows[0].DataBoundItem as DiemDto);
    }

    /// <summary>Đưa điểm của sinh viên đang chọn vào các ô nhập; null nghĩa là chưa chọn ai.</summary>
    private void DienO(DiemDto? d)
    {
        bool coChon = d != null;
        txtQuaTrinh.Enabled = coChon;
        txtThi.Enabled = coChon;
        btnLuu.Enabled = coChon;
        btnXoa.Enabled = coChon && (d!.DiemQuaTrinh != null || d.DiemThi != null);

        lblSinhVien.Text = d == null ? "Chưa chọn sinh viên" : $"{d.MaSv} - {d.HoTen}";
        txtQuaTrinh.Text = d?.DiemQuaTrinh?.ToString("0.##", CultureInfo.InvariantCulture) ?? "";
        txtThi.Text = d?.DiemThi?.ToString("0.##", CultureInfo.InvariantCulture) ?? "";
    }

    // ===================== TAB NHẬP ĐIỂM: LƯU / XÓA =====================

    // Enter ở ô điểm quá trình: nhảy sang ô điểm thi
    private void txtQuaTrinh_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;   // tránh tiếng "bíp" của Windows
        txtThi.Focus();
    }

    // Enter ở ô điểm thi: lưu và chuyển sang sinh viên kế tiếp (nhập nhanh cả lớp)
    private void txtThi_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        btnLuu.PerformClick();
    }

    private void btnLuu_Click(object sender, EventArgs e)
    {
        if (dgvDiem.SelectedRows.Count == 0 || dgvDiem.SelectedRows[0].DataBoundItem is not DiemDto d)
        {
            MessageHelper.CanhBao("Vui lòng chọn sinh viên cần nhập điểm.");
            return;
        }

        int chiSo = dgvDiem.SelectedRows[0].Index;
        try
        {
            _diemService.LuuDiem(d.MaDk, txtQuaTrinh.Text, txtThi.Text);
        }
        catch (Exception ex)
        {
            MessageHelper.XuLyLoi(ex);
            return;
        }

        // Thành công: chuyển sang sinh viên kế tiếp để nhập nhanh cả lớp
        NapBangDiem(chiSo + 1);
        txtQuaTrinh.Focus();
    }

    private void btnXoa_Click(object sender, EventArgs e)
    {
        if (dgvDiem.SelectedRows.Count == 0 || dgvDiem.SelectedRows[0].DataBoundItem is not DiemDto d) return;

        if (!MessageHelper.XacNhanXoa($"điểm của sinh viên {d.MaSv} - {d.HoTen}")) return;

        int chiSo = dgvDiem.SelectedRows[0].Index;
        try
        {
            _diemService.XoaDiem(d.MaDk);
            MessageHelper.ThongBao("Đã xóa điểm.");
        }
        catch (Exception ex)
        {
            MessageHelper.XuLyLoi(ex);
        }
        NapBangDiem(chiSo);
    }

    // ===================== TAB BẢNG ĐIỂM VÀ GPA =====================

    // Mở tab bảng điểm thì tải lại để thấy điểm vừa nhập
    private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (tabMain.SelectedTab == tabBangDiem) NapBangDiemSinhVien();
    }

    private void cboSinhVien_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!_dangNap) NapBangDiemSinhVien();
    }

    private void NapBangDiemSinhVien()
    {
        try
        {
            if (cboSinhVien.SelectedValue is not string maSv) return;

            var kq = _gpaService.LayBangDiem(maSv);
            dgvBangDiem.DataSource = kq.CacMon;

            DinhDang(dgvBangDiem, nameof(DiemMonDto.DiemTongKet), "0.0");
            DinhDang(dgvBangDiem, nameof(DiemMonDto.Diem4), "0.0");

            // Tô màu: môn không được tính vào GPA (đã học lại) xám; điểm F đỏ
            foreach (DataGridViewRow r in dgvBangDiem.Rows)
            {
                if (r.DataBoundItem is not DiemMonDto m) continue;
                if (!m.TinhGpa) r.DefaultCellStyle.ForeColor = Color.Gray;
                else if (m.DiemChu == "F") r.DefaultCellStyle.ForeColor = Color.Firebrick;
            }
            dgvBangDiem.ClearSelection();

            lblGpa.Text = kq.TongTinChi == 0
                ? "Sinh viên chưa có điểm môn nào."
                : $"Tổng tín chỉ tích lũy: {kq.TongTinChi}     GPA: {kq.Gpa:0.00}     Xếp loại: {kq.XepLoai}";
        }
        catch (Exception ex)
        {
            MessageHelper.XuLyLoi(ex);
        }
    }
}