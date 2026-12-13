using QuanLySinhVien.Business.Services;
using QuanLySinhVien.DataAccess.Entities;
using QuanLySinhVien.Presentation.Helpers;
using System;

namespace QuanLySinhVien.Presentation;
public partial class FrmLopHocPhan : Form
{
    private readonly LopHocPhanService _svc = new();

    private string? _maDangChon;   // mã LHP của dòng đang chọn; null = đang nhập mới
    private bool _dangNap;         // true khi đang nạp dữ liệu, để bỏ qua sự kiện chọn dòng
    private bool _daKhoiTao;

    public FrmLopHocPhan()
    {
        InitializeComponent();
    }

    // ------------------------------------------------------------ NẠP DỮ LIỆU

    private void FrmLopHocPhan_Load(object? sender, EventArgs e)
    {
        try
        {
            _dangNap = true;
            cboMonHoc.DisplayMember = nameof(MucMon.HienThi);
            cboMonHoc.ValueMember = nameof(MucMon.MaMon);
            cboMonHoc.DataSource = _svc.LayDanhSachMon()
                .Select(m => new MucMon(m.MaMon, $"{m.MaMon} - {m.TenMon} ({m.SoTinChi} TC)"))
                .ToList();
            _dangNap = false;

            TaiLai(null);
            _daKhoiTao = true;
        }
        catch (Exception ex)
        {
            _dangNap = false;
            MessageHelper.XuLyLoi(ex);
        }
    }

    protected override void OnActivated(EventArgs e)
    {
        base.OnActivated(e);
        if (!_daKhoiTao || _dangNap) return;

        try
        {
            TaiLai(_maDangChon);
        }
        catch (Exception ex)
        {
            MessageHelper.XuLyLoi(ex);
        }
    }

    /// Nạp lại lưới theo ô tìm kiếm; nếu chonMa có giá trị thì chọn lại dòng đó.
    private void TaiLai(string? chonMa)
    {
        var ds = _svc.TimKiem(txtTimKiem.Text);

        _dangNap = true;
        dgvLopHocPhan.DataSource = ds;
        dgvLopHocPhan.CurrentCell = null;
        dgvLopHocPhan.ClearSelection();
        _dangNap = false;

        DataGridViewRow? dong = null;
        if (chonMa != null)
            dong = dgvLopHocPhan.Rows.Cast<DataGridViewRow>()
                .FirstOrDefault(r => (r.DataBoundItem as LopHocPhanRow)?.MaLhp == chonMa);

        if (dong != null)
        {
            dgvLopHocPhan.CurrentCell = dong.Cells[0];
            dong.Selected = true;
            KhiChonDong();
        }
        else NhapMoi();
    }

    // SỰ KIỆN

    private void txtTimKiem_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        btnTim_Click(sender, EventArgs.Empty);
    }

    private void btnTim_Click(object? sender, EventArgs e)
    {
        try { TaiLai(null); }
        catch (Exception ex) { MessageHelper.XuLyLoi(ex); }
    }

    private void btnTatCa_Click(object? sender, EventArgs e)
    {
        try
        {
            txtTimKiem.Clear();
            TaiLai(null);
        }
        catch (Exception ex) { MessageHelper.XuLyLoi(ex); }
    }

    private void dgvLopHocPhan_SelectionChanged(object? sender, EventArgs e) => KhiChonDong();

    private void btnNhapMoi_Click(object? sender, EventArgs e) => NhapMoi();

    private void btnThem_Click(object? sender, EventArgs e)
    {
        try
        {
            if (_maDangChon != null)
            {
                MessageHelper.ThongBao("Đang chọn một lớp học phần. Hãy bấm \"Nhập mới\" trước khi thêm.");
                return;
            }

            var l = DocForm();
            _svc.Them(l);

            txtTimKiem.Clear();        // tránh bộ lọc che mất dòng vừa thêm
            TaiLai(l.MaLhp);
            MessageHelper.ThongBao("Đã thêm lớp học phần.");
        }
        catch (Exception ex) { MessageHelper.XuLyLoi(ex); }
    }

    private void btnSua_Click(object? sender, EventArgs e)
    {
        try
        {
            if (_maDangChon == null)
            {
                MessageHelper.ThongBao("Hãy chọn một lớp học phần trong danh sách để sửa.");
                return;
            }

            var l = DocForm();
            l.MaLhp = _maDangChon;
            _svc.Sua(l);

            TaiLai(_maDangChon);
            MessageHelper.ThongBao("Đã cập nhật lớp học phần.");
        }
        catch (Exception ex) { MessageHelper.XuLyLoi(ex); }
    }

    private void btnXoa_Click(object? sender, EventArgs e)
    {
        try
        {
            if (_maDangChon == null)
            {
                MessageHelper.ThongBao("Hãy chọn một lớp học phần trong danh sách để xóa.");
                return;
            }

            if (!MessageHelper.XacNhanXoa($"lớp học phần '{_maDangChon}'")) return;

            _svc.Xoa(_maDangChon);
            TaiLai(null);
            MessageHelper.ThongBao("Đã xóa lớp học phần.");
        }
        catch (Exception ex) { MessageHelper.XuLyLoi(ex); }
    }

    //  HỖ TRỢ

    private void KhiChonDong()
    {
        if (_dangNap || dgvLopHocPhan.SelectedRows.Count == 0) return;
        if (dgvLopHocPhan.SelectedRows[0].DataBoundItem is not LopHocPhanRow r) return;

        _maDangChon = r.MaLhp;
        txtMaLhp.Text = r.MaLhp;
        txtMaLhp.ReadOnly = true;      // mã là khóa chính, không đổi khi sửa
        cboMonHoc.SelectedValue = r.MaMon;
        cboHocKy.SelectedItem = r.HocKy;
        txtNamHoc.Text = r.NamHoc;
        txtGiangVien.Text = r.GiangVien;
        nudSiSoToiDa.Value = Math.Clamp(r.SiSoToiDa, (int)nudSiSoToiDa.Minimum, (int)nudSiSoToiDa.Maximum);
        txtSiSoHienTai.Text = r.SiSoHienTai.ToString();
    }

    private void NhapMoi()
    {
        _maDangChon = null;
        dgvLopHocPhan.ClearSelection();

        txtMaLhp.ReadOnly = false;
        txtMaLhp.Clear();
        cboMonHoc.SelectedIndex = cboMonHoc.Items.Count > 0 ? 0 : -1;
        cboHocKy.SelectedIndex = 0;

        // Gợi ý năm học hiện tại
        var h = DateTime.Today;
        var namDau = h.Month >= 8 ? h.Year : h.Year - 1;
        txtNamHoc.Text = $"{namDau}-{namDau + 1}";

        txtGiangVien.Clear();
        nudSiSoToiDa.Value = 40;
        txtSiSoHienTai.Text = "0";
        txtMaLhp.Focus();
    }

    private LopHocPhan DocForm() => new()
    {
        MaLhp = txtMaLhp.Text,
        MaMon = cboMonHoc.SelectedValue as string ?? "",
        HocKy = cboHocKy.SelectedItem is int hk ? hk : 0,
        NamHoc = txtNamHoc.Text,
        GiangVien = txtGiangVien.Text,
        SiSoToiDa = (int)nudSiSoToiDa.Value
    };

    /// <summary>Mục của ComboBox môn học (mã + chuỗi hiển thị).</summary>
    private sealed record MucMon(string MaMon, string HienThi);
}
