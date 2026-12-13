using QuanLySinhVien.Business.DTOs;
using QuanLySinhVien.Business.Services;
using QuanLySinhVien.Presentation.Helpers;

namespace QuanLySinhVien.Presentation;

/// <summary>Màn hình thống kê: GPA theo lớp, phổ điểm, tỉ lệ xếp loại, top sinh viên.</summary>
public partial class FrmThongKe : Form
{
    private readonly ThongKeService _service = new();
    private readonly DangKyService _dangKyService = new();    // lấy danh sách học kỳ
    private readonly SinhVienService _sinhVienService = new(); // lấy danh sách lớp
    private bool _dangNap;   // true khi đang nạp ComboBox, tránh kích hoạt sự kiện thay đổi lựa chọn

    // Dữ liệu và tiêu đề của ba biểu đồ (được vẽ lại trong sự kiện Paint)
    private List<(string Nhan, decimal GiaTri)> _duLieuGpaLop = new();
    private List<(string Nhan, decimal GiaTri)> _duLieuPho = new();
    private List<(string Nhan, decimal GiaTri)> _duLieuXepLoai = new();
    private string _tieuDePho = "Phổ điểm";

    public FrmThongKe()
    {
        InitializeComponent();
        ChartHelper.ChuanBi(pnlChartGpaLop);
        ChartHelper.ChuanBi(pnlChartPho);
        ChartHelper.ChuanBi(pnlChartXepLoai);
    }

    // ===================== KHỞI TẠO =====================

    private void FrmThongKe_Load(object sender, EventArgs e)
    {
        try
        {
            _dangNap = true;

            // Học kỳ: thêm mục "Tất cả học kỳ" (HocKy = 0) lên đầu
            var dsKy = new List<KyHocDto> { new() { HocKy = 0, NamHoc = "" } };
            dsKy.AddRange(_dangKyService.LayDanhSachKyHoc());
            cboKyPho.DisplayMember = nameof(KyHocDto.HienThi);
            cboKyPho.DataSource = dsKy;

            // Lớp: thêm mục "Tất cả lớp" (MaLop rỗng) lên đầu
            var dsLop = new List<LopItemDto> { new() { MaLop = "", TenLop = "-- Tất cả lớp --" } };
            dsLop.AddRange(_sinhVienService.LayDanhSachLop());
            cboLopTop.DisplayMember = nameof(LopItemDto.HienThi);
            cboLopTop.ValueMember = nameof(LopItemDto.MaLop);
            cboLopTop.DataSource = dsLop;

            _dangNap = false;
            NapTabDangChon();
        }
        catch (Exception ex)
        {
            _dangNap = false;
            MessageHelper.XuLyLoi(ex);
        }
    }

    // Mỗi lần mở một tab thì tải lại dữ liệu để luôn thấy số liệu mới nhất
    private void tabThongKe_SelectedIndexChanged(object sender, EventArgs e) => NapTabDangChon();

    private void NapTabDangChon()
    {
        var tab = tabThongKe.SelectedTab;
        if (tab == tabGpaLop) NapGpaLop();
        else if (tab == tabPhoDiem) NapPhoDiem();
        else if (tab == tabXepLoai) NapXepLoai();
        else if (tab == tabTop) NapTop();
    }

    private static void DinhDang(DataGridView dgv, string tenCot, string dinhDang)
    {
        var cot = dgv.Columns[tenCot];
        if (cot != null) cot.DefaultCellStyle.Format = dinhDang;
    }

    // ===================== TAB 1: GPA THEO LỚP =====================

    private void NapGpaLop()
    {
        try
        {
            var ds = _service.GpaTheoLop();
            dgvGpaLop.DataSource = ds;
            DinhDang(dgvGpaLop, nameof(ThongKeLopDto.GpaTrungBinh), "0.00");
            DinhDang(dgvGpaLop, nameof(ThongKeLopDto.GpaCaoNhat), "0.00");
            DinhDang(dgvGpaLop, nameof(ThongKeLopDto.GpaThapNhat), "0.00");
            dgvGpaLop.ClearSelection();

            _duLieuGpaLop = ds.Select(x => (Nhan: x.MaLop, GiaTri: x.GpaTrungBinh)).ToList();
            pnlChartGpaLop.Invalidate();
        }
        catch (Exception ex)
        {
            MessageHelper.XuLyLoi(ex);
        }
    }

    private void pnlChartGpaLop_Paint(object sender, PaintEventArgs e) =>
        ChartHelper.VeCot(e.Graphics, pnlChartGpaLop.ClientRectangle,
            "GPA trung bình theo lớp (thang 4)", _duLieuGpaLop, "0.00", 4m);

    // ===================== TAB 2: PHỔ ĐIỂM =====================

    private void cboKyPho_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!_dangNap) NapPhoDiem();
    }

    private void NapPhoDiem()
    {
        try
        {
            var ky = cboKyPho.SelectedItem as KyHocDto;
            bool locTheoKy = ky != null && ky.HocKy > 0;

            var ds = locTheoKy ? _service.PhoDiem(ky!.HocKy, ky.NamHoc) : _service.PhoDiem(null, null);
            dgvPhoDiem.DataSource = ds;
            DinhDang(dgvPhoDiem, nameof(PhoDiemDto.TyLe), "0.0");
            dgvPhoDiem.ClearSelection();

            _duLieuPho = ds.Select(x => (Nhan: x.DiemChu, GiaTri: (decimal)x.SoLuong)).ToList();
            _tieuDePho = locTheoKy
                ? $"Phổ điểm - Học kỳ {ky!.HocKy} năm {ky.NamHoc} (số lượt điểm)"
                : "Phổ điểm - tất cả học kỳ (số lượt điểm)";
            pnlChartPho.Invalidate();
        }
        catch (Exception ex)
        {
            MessageHelper.XuLyLoi(ex);
        }
    }

    private void pnlChartPho_Paint(object sender, PaintEventArgs e) =>
        ChartHelper.VeCot(e.Graphics, pnlChartPho.ClientRectangle, _tieuDePho, _duLieuPho);

    // ===================== TAB 3: TỈ LỆ XẾP LOẠI =====================

    private void NapXepLoai()
    {
        try
        {
            var (dong, chuaCoDiem) = _service.TiLeXepLoai();
            dgvXepLoai.DataSource = dong;
            DinhDang(dgvXepLoai, nameof(XepLoaiDto.TyLe), "0.0");
            dgvXepLoai.ClearSelection();

            _duLieuXepLoai = dong.Select(x => (Nhan: x.XepLoai, GiaTri: (decimal)x.SoSinhVien)).ToList();
            lblXepLoaiGhiChu.Text =
                $"  Có {dong.Sum(x => x.SoSinhVien)} sinh viên có GPA; {chuaCoDiem} sinh viên chưa có điểm (không tính vào tỉ lệ).";
            pnlChartXepLoai.Invalidate();
        }
        catch (Exception ex)
        {
            MessageHelper.XuLyLoi(ex);
        }
    }

    private void pnlChartXepLoai_Paint(object sender, PaintEventArgs e) =>
        ChartHelper.VeTron(e.Graphics, pnlChartXepLoai.ClientRectangle,
            "Tỉ lệ xếp loại sinh viên theo GPA", _duLieuXepLoai);

    // ===================== TAB 4: TOP SINH VIÊN =====================

    private void cboLopTop_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!_dangNap) NapTop();
    }

    private void nudTop_ValueChanged(object sender, EventArgs e)
    {
        if (!_dangNap) NapTop();
    }

    private void NapTop()
    {
        try
        {
            string? maLop = cboLopTop.SelectedValue as string;
            dgvTop.DataSource = _service.TopSinhVien((int)nudTop.Value, maLop);
            DinhDang(dgvTop, nameof(TopSinhVienDto.Gpa), "0.00");
            dgvTop.ClearSelection();
        }
        catch (Exception ex)
        {
            MessageHelper.XuLyLoi(ex);
        }
    }

    private void dgvPhoDiem_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {

    }
}