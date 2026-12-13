namespace QuanLySinhVien.Presentation
{
    partial class FrmMonHoc
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            grpTimKiem = new GroupBox();
            lblTuKhoa = new Label();
            txtTimKiem = new TextBox();
            lblLocTinChi = new Label();
            cboLocTinChi = new ComboBox();
            lblSapXep = new Label();
            cboSapXep = new ComboBox();
            btnTim = new Button();
            btnXuatExcel = new Button();
            lblTongSo = new Label();
            grpThongTin = new GroupBox();
            lblMaMon = new Label();
            txtMaMon = new TextBox();
            lblTenMon = new Label();
            txtTenMon = new TextBox();
            lblSoTinChi = new Label();
            nudSoTinChi = new NumericUpDown();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            dgvMonHoc = new DataGridView();
            grpTimKiem.SuspendLayout();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoTinChi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMonHoc).BeginInit();
            SuspendLayout();
            //
            // grpTimKiem
            //
            grpTimKiem.Controls.Add(lblTuKhoa);
            grpTimKiem.Controls.Add(txtTimKiem);
            grpTimKiem.Controls.Add(lblLocTinChi);
            grpTimKiem.Controls.Add(cboLocTinChi);
            grpTimKiem.Controls.Add(lblSapXep);
            grpTimKiem.Controls.Add(cboSapXep);
            grpTimKiem.Controls.Add(btnTim);
            grpTimKiem.Controls.Add(btnXuatExcel);
            grpTimKiem.Controls.Add(lblTongSo);
            grpTimKiem.Dock = DockStyle.Top;
            grpTimKiem.Location = new Point(0, 0);
            grpTimKiem.Name = "grpTimKiem";
            grpTimKiem.Size = new Size(1150, 91);
            grpTimKiem.TabIndex = 0;
            grpTimKiem.TabStop = false;
            grpTimKiem.Text = "Tìm kiếm";
            //
            // lblTuKhoa
            //
            lblTuKhoa.AutoSize = true;
            lblTuKhoa.Location = new Point(17, 42);
            lblTuKhoa.Name = "lblTuKhoa";
            lblTuKhoa.Size = new Size(67, 20);
            lblTuKhoa.TabIndex = 0;
            lblTuKhoa.Text = "Từ khóa:";
            //
            // txtTimKiem
            //
            txtTimKiem.Location = new Point(90, 39);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Mã hoặc tên môn";
            txtTimKiem.Size = new Size(150, 27);
            txtTimKiem.TabIndex = 1;
            txtTimKiem.KeyDown += txtTimKiem_KeyDown;
            //
            // lblLocTinChi
            //
            lblLocTinChi.AutoSize = true;
            lblLocTinChi.Location = new Point(255, 42);
            lblLocTinChi.Name = "lblLocTinChi";
            lblLocTinChi.Size = new Size(78, 20);
            lblLocTinChi.TabIndex = 7;
            lblLocTinChi.Text = "Số tín chỉ:";
            //
            // cboLocTinChi
            //
            cboLocTinChi.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocTinChi.FormattingEnabled = true;
            cboLocTinChi.Location = new Point(340, 38);
            cboLocTinChi.Name = "cboLocTinChi";
            cboLocTinChi.Size = new Size(165, 28);
            cboLocTinChi.TabIndex = 8;
            cboLocTinChi.SelectedIndexChanged += cboLocTinChi_SelectedIndexChanged;
            //
            // lblSapXep
            //
            lblSapXep.AutoSize = true;
            lblSapXep.Location = new Point(520, 42);
            lblSapXep.Name = "lblSapXep";
            lblSapXep.Size = new Size(65, 20);
            lblSapXep.TabIndex = 2;
            lblSapXep.Text = "Sắp xếp:";
            //
            // cboSapXep
            //
            cboSapXep.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSapXep.FormattingEnabled = true;
            cboSapXep.Location = new Point(591, 38);
            cboSapXep.Name = "cboSapXep";
            cboSapXep.Size = new Size(190, 28);
            cboSapXep.TabIndex = 3;
            cboSapXep.SelectedIndexChanged += cboSapXep_SelectedIndexChanged;
            //
            // btnTim
            //
            btnTim.Location = new Point(795, 38);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(94, 29);
            btnTim.TabIndex = 4;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            //
            // btnXuatExcel
            //
            btnXuatExcel.Location = new Point(900, 38);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(110, 29);
            btnXuatExcel.TabIndex = 5;
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = true;
            btnXuatExcel.Click += btnXuatExcel_Click;
            //
            // lblTongSo
            //
            lblTongSo.AutoSize = true;
            lblTongSo.Location = new Point(1025, 42);
            lblTongSo.Name = "lblTongSo";
            lblTongSo.Size = new Size(84, 20);
            lblTongSo.TabIndex = 6;
            lblTongSo.Text = "Tổng: 0 môn";
            //
            // grpThongTin
            //
            grpThongTin.Controls.Add(lblMaMon);
            grpThongTin.Controls.Add(txtMaMon);
            grpThongTin.Controls.Add(lblTenMon);
            grpThongTin.Controls.Add(txtTenMon);
            grpThongTin.Controls.Add(lblSoTinChi);
            grpThongTin.Controls.Add(nudSoTinChi);
            grpThongTin.Controls.Add(btnThem);
            grpThongTin.Controls.Add(btnSua);
            grpThongTin.Controls.Add(btnXoa);
            grpThongTin.Controls.Add(btnLamMoi);
            grpThongTin.Dock = DockStyle.Bottom;
            grpThongTin.Location = new Point(0, 439);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(1150, 150);
            grpThongTin.TabIndex = 2;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin môn học";
            //
            // lblMaMon
            //
            lblMaMon.AutoSize = true;
            lblMaMon.Location = new Point(50, 40);
            lblMaMon.Name = "lblMaMon";
            lblMaMon.Size = new Size(65, 20);
            lblMaMon.TabIndex = 0;
            lblMaMon.Text = "Mã môn";
            //
            // txtMaMon
            //
            txtMaMon.CharacterCasing = CharacterCasing.Upper;
            txtMaMon.Location = new Point(150, 37);
            txtMaMon.MaxLength = 10;
            txtMaMon.Name = "txtMaMon";
            txtMaMon.Size = new Size(150, 27);
            txtMaMon.TabIndex = 1;
            //
            // lblTenMon
            //
            lblTenMon.AutoSize = true;
            lblTenMon.Location = new Point(330, 40);
            lblTenMon.Name = "lblTenMon";
            lblTenMon.Size = new Size(68, 20);
            lblTenMon.TabIndex = 2;
            lblTenMon.Text = "Tên môn";
            //
            // txtTenMon
            //
            txtTenMon.Location = new Point(410, 37);
            txtTenMon.MaxLength = 100;
            txtTenMon.Name = "txtTenMon";
            txtTenMon.Size = new Size(280, 27);
            txtTenMon.TabIndex = 3;
            //
            // lblSoTinChi
            //
            lblSoTinChi.AutoSize = true;
            lblSoTinChi.Location = new Point(720, 40);
            lblSoTinChi.Name = "lblSoTinChi";
            lblSoTinChi.Size = new Size(74, 20);
            lblSoTinChi.TabIndex = 8;
            lblSoTinChi.Text = "Số tín chỉ";
            //
            // nudSoTinChi
            //
            nudSoTinChi.Location = new Point(810, 37);
            nudSoTinChi.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudSoTinChi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSoTinChi.Name = "nudSoTinChi";
            nudSoTinChi.Size = new Size(80, 27);
            nudSoTinChi.TabIndex = 9;
            nudSoTinChi.Value = new decimal(new int[] { 3, 0, 0, 0 });
            //
            // btnThem
            //
            btnThem.Location = new Point(150, 95);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 4;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            //
            // btnSua
            //
            btnSua.Location = new Point(270, 95);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 5;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            //
            // btnXoa
            //
            btnXoa.Location = new Point(390, 95);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 6;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            //
            // btnLamMoi
            //
            btnLamMoi.Location = new Point(510, 95);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(94, 29);
            btnLamMoi.TabIndex = 7;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            //
            // dgvMonHoc
            //
            dgvMonHoc.AllowUserToAddRows = false;
            dgvMonHoc.AllowUserToDeleteRows = false;
            dgvMonHoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMonHoc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMonHoc.Dock = DockStyle.Fill;
            dgvMonHoc.Location = new Point(0, 91);
            dgvMonHoc.MultiSelect = false;
            dgvMonHoc.Name = "dgvMonHoc";
            dgvMonHoc.ReadOnly = true;
            dgvMonHoc.RowHeadersVisible = false;
            dgvMonHoc.RowHeadersWidth = 51;
            dgvMonHoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMonHoc.Size = new Size(1150, 348);
            dgvMonHoc.TabIndex = 1;
            dgvMonHoc.CellClick += dgvMonHoc_CellClick;
            //
            // FrmMonHoc
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1150, 589);
            Controls.Add(dgvMonHoc);
            Controls.Add(grpThongTin);
            Controls.Add(grpTimKiem);
            Name = "FrmMonHoc";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý môn học";
            Load += FrmMonHoc_Load;
            grpTimKiem.ResumeLayout(false);
            grpTimKiem.PerformLayout();
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoTinChi).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMonHoc).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpTimKiem;
        private Label lblTuKhoa;
        private TextBox txtTimKiem;
        private Label lblLocTinChi;
        private ComboBox cboLocTinChi;
        private Label lblSapXep;
        private ComboBox cboSapXep;
        private Button btnTim;
        private Button btnXuatExcel;
        private Label lblTongSo;
        private GroupBox grpThongTin;
        private Label lblMaMon;
        private TextBox txtMaMon;
        private Label lblTenMon;
        private TextBox txtTenMon;
        private Label lblSoTinChi;
        private NumericUpDown nudSoTinChi;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private DataGridView dgvMonHoc;
    }
}
