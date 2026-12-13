using QuanLySinhVien.Business.Common;
using QuanLySinhVien.Business.DTOs;
using QuanLySinhVien.Business.Services;
using QuanLySinhVien.Presentation.Helpers;
using System;
using System.Collections.Generic;

namespace QuanLySinhVien.Presentation;

/// <summary>Tra cứu sinh viên (Người C): tìm theo mã/tên/lớp/khoa, lọc theo xếp loại, sắp xếp theo GPA/tên.</summary>
public partial class FrmTraCuuSinhVien : Form
{
    private sealed record Muc(string? Ma, string Ten);
    private sealed record MucSapXep(KieuSapXep Kieu, string Ten);

    private readonly TraCuuSinhVienService _svc = new();
    private bool _dangNap;

    public FrmTraCuuSinhVien()
    {
        InitializeComponent();
    }

    // ------------------------------------------------------------ NẠP DỮ LIỆU

    private void FrmTraCuuSinhVien_Load(object? sender, EventArgs e)
    {
        try
        {
            _dangNap = true;

            var khoa = new List<Muc> { new(null, "-- Tất cả khoa --") };
            khoa.AddRange(_svc.LayDanhSachKhoa().Select(k => new Muc(k.MaKhoa, k.TenKhoa)));
            GanNguon(cboKhoa, khoa);

            var xepLoai = new List<Muc> { new(null, "-- Tất cả --") };
            xepLoai.AddRange(XepLoaiHelper.DanhSach.Select(x => new Muc(x, x)));
            GanNguon(cboXepLoai, xepLoai);

            cboSapXep.DisplayMember = nameof(MucSapXep.Ten);
            cboSapXep.ValueMember = nameof(MucSapXep.Kieu);
            cboSapXep.DataSource = new List<MucSapXep>
            {
                new(KieuSapXep.GpaGiamDan, "GPA giảm dần"),
                new(KieuSapXep.GpaTangDan, "GPA tăng dần"),
                new(KieuSapXep.TenAZ, "Tên A → Z"),
                new(KieuSapXep.TenZA, "Tên Z → A")
            };

            NapLop();
            _dangNap = false;

            TimKiem();
        }
        catch (Exception ex)
        {
            _dangNap = false;
            MessageHelper.XuLyLoi(ex);
        }
    }

    /// <summary>Nạp ComboBox Lớp theo khoa đang chọn.</summary>
    private void NapLop()
    {
        var maKhoa = (cboKhoa.SelectedItem as Muc)?.Ma;
        var lop = new List<Muc> { new(null, "-- Tất cả lớp --") };
        lop.AddRange(_svc.LayDanhSachLop(maKhoa).Select(l => new Muc(l.MaLop, $"{l.MaLop} - {l.TenLop}")));
        GanNguon(cboLop, lop);
    }

    private static void GanNguon(ComboBox cbo, List<Muc> nguon)
    {
        cbo.DisplayMember = nameof(Muc.Ten);
        cbo.ValueMember = nameof(Muc.Ma);
        cbo.DataSource = nguon;
        if (nguon.Count > 0) cbo.SelectedIndex = 0;
    }

    // ------------------------------------------------------------ SỰ KIỆN

    private void cboKhoa_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_dangNap) return;
        try { NapLop(); }
        catch (Exception ex) { MessageHelper.XuLyLoi(ex); }
    }

    private void btnTim_Click(object? sender, EventArgs e) => TimKiem();

    private void btnDatLai_Click(object? sender, EventArgs e)
    {
        try
        {
            _dangNap = true;
            txtMaSv.Clear();
            txtHoTen.Clear();
            cboKhoa.SelectedIndex = 0;
            NapLop();
            cboXepLoai.SelectedIndex = 0;
            cboSapXep.SelectedIndex = 0;
            _dangNap = false;
            TimKiem();
        }
        catch (Exception ex)
        {
            _dangNap = false;
            MessageHelper.XuLyLoi(ex);
        }
    }

    /// <summary>Tô màu chữ cột xếp loại để dễ nhìn.</summary>
    private void dgvKetQua_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.CellStyle == null) return;
        if (dgvKetQua.Columns[e.ColumnIndex].Name != nameof(colXepLoai)) return;

        e.CellStyle.ForeColor = (e.Value as string) switch
        {
            "Yếu" or "Kém" => Color.Firebrick,
            "Xuất sắc" or "Giỏi" => Color.SeaGreen,
            XepLoaiHelper.ChuaCoDiem => Color.Gray,
            _ => dgvKetQua.DefaultCellStyle.ForeColor
        };
    }

    // ------------------------------------------------------------ TÌM KIẾM

    private void TimKiem()
    {
        try
        {
            var tc = new TieuChiTraCuu
            {
                MaSv = txtMaSv.Text,
                HoTen = txtHoTen.Text,
                MaKhoa = (cboKhoa.SelectedItem as Muc)?.Ma,
                MaLop = (cboLop.SelectedItem as Muc)?.Ma,
                XepLoai = (cboXepLoai.SelectedItem as Muc)?.Ma,
                SapXep = (cboSapXep.SelectedItem as MucSapXep)?.Kieu ?? KieuSapXep.GpaGiamDan
            };

            var ds = _svc.TraCuu(tc);
            dgvKetQua.DataSource = ds;
            lblKetQua.Text = ds.Count == 0
                ? "Không tìm thấy sinh viên nào phù hợp."
                : $"Tìm thấy {ds.Count} sinh viên.";
        }
        catch (Exception ex)
        {
            MessageHelper.XuLyLoi(ex);
        }
    }
}
