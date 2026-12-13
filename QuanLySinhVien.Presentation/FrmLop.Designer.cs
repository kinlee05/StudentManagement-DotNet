namespace QuanLySinhVien.Presentation
{
    partial class FrmLop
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
            lblLocKhoa = new Label();
            cboLocKhoa = new ComboBox();
            lblSapXep = new Label();
            cboSapXep = new ComboBox();
            btnTim = new Button();
            btnXuatExcel = new Button();
            lblTongSo = new Label();
            grpThongTin = new GroupBox();
            lblMaLop = new Label();
            txtMaLop = new TextBox();
            lblTenLop = new Label();
            txtTenLop = new TextBox();
            lblKhoa = new Label();
            cboKhoa = new ComboBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            dgvLop = new DataGridView();
            grpTimKiem.SuspendLayout();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLop).BeginInit();
            SuspendLayout();
            //
            // grpTimKiem
            //
            grpTimKiem.Controls.Add(lblTuKhoa);
            grpTimKiem.Controls.Add(txtTimKiem);
            grpTimKiem.Controls.Add(lblLocKhoa);
            grpTimKiem.Controls.Add(cboLocKhoa);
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
            txtTimKiem.PlaceholderText = "Mã hoặc tên lớp";
            txtTimKiem.Size = new Size(150, 27);
            txtTimKiem.TabIndex = 1;
            txtTimKiem.KeyDown += txtTimKiem_KeyDown;
            //
            // lblLocKhoa
            //
            lblLocKhoa.AutoSize = true;
            lblLocKhoa.Location = new Point(255, 42);
            lblLocKhoa.Name = "lblLocKhoa";
            lblLocKhoa.Size = new Size(44, 20);
            lblLocKhoa.TabIndex = 7;
            lblLocKhoa.Text = "Khoa:";
            //
            // cboLocKhoa
            //
            cboLocKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocKhoa.FormattingEnabled = true;
            cboLocKhoa.Location = new Point(305, 38);
            cboLocKhoa.Name = "cboLocKhoa";
            cboLocKhoa.Size = new Size(200, 28);
            cboLocKhoa.TabIndex = 8;
            cboLocKhoa.SelectedIndexChanged += cboLocKhoa_SelectedIndexChanged;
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
            lblTongSo.Text = "Tổng: 0 lớp";
            //
            // grpThongTin
            //
            grpThongTin.Controls.Add(lblMaLop);
            grpThongTin.Controls.Add(txtMaLop);
            grpThongTin.Controls.Add(lblTenLop);
            grpThongTin.Controls.Add(txtTenLop);
            grpThongTin.Controls.Add(lblKhoa);
            grpThongTin.Controls.Add(cboKhoa);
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
            grpThongTin.Text = "Thông tin lớp";
            //
            // lblMaLop
            //
            lblMaLop.AutoSize = true;
            lblMaLop.Location = new Point(50, 40);
            lblMaLop.Name = "lblMaLop";
            lblMaLop.Size = new Size(65, 20);
            lblMaLop.TabIndex = 0;
            lblMaLop.Text = "Mã lớp";
            //
            // txtMaLop
            //
            txtMaLop.CharacterCasing = CharacterCasing.Upper;
            txtMaLop.Location = new Point(150, 37);
            txtMaLop.MaxLength = 10;
            txtMaLop.Name = "txtMaLop";
            txtMaLop.Size = new Size(150, 27);
            txtMaLop.TabIndex = 1;
            //
            // lblTenLop
            //
            lblTenLop.AutoSize = true;
            lblTenLop.Location = new Point(330, 40);
            lblTenLop.Name = "lblTenLop";
            lblTenLop.Size = new Size(68, 20);
            lblTenLop.TabIndex = 2;
            lblTenLop.Text = "Tên lớp";
            //
            // txtTenLop
            //
            txtTenLop.Location = new Point(410, 37);
            txtTenLop.MaxLength = 100;
            txtTenLop.Name = "txtTenLop";
            txtTenLop.Size = new Size(280, 27);
            txtTenLop.TabIndex = 3;
            //
            // lblKhoa
            //
            lblKhoa.AutoSize = true;
            lblKhoa.Location = new Point(720, 40);
            lblKhoa.Name = "lblKhoa";
            lblKhoa.Size = new Size(42, 20);
            lblKhoa.TabIndex = 8;
            lblKhoa.Text = "Khoa";
            //
            // cboKhoa
            //
            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhoa.FormattingEnabled = true;
            cboKhoa.Location = new Point(770, 37);
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Size = new Size(250, 28);
            cboKhoa.TabIndex = 9;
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
            // dgvLop
            //
            dgvLop.AllowUserToAddRows = false;
            dgvLop.AllowUserToDeleteRows = false;
            dgvLop.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLop.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLop.Dock = DockStyle.Fill;
            dgvLop.Location = new Point(0, 91);
            dgvLop.MultiSelect = false;
            dgvLop.Name = "dgvLop";
            dgvLop.ReadOnly = true;
            dgvLop.RowHeadersVisible = false;
            dgvLop.RowHeadersWidth = 51;
            dgvLop.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLop.Size = new Size(1150, 348);
            dgvLop.TabIndex = 1;
            dgvLop.CellClick += dgvLop_CellClick;
            //
            // FrmLop
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1150, 589);
            Controls.Add(dgvLop);
            Controls.Add(grpThongTin);
            Controls.Add(grpTimKiem);
            Name = "FrmLop";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý lớp";
            Load += FrmLop_Load;
            grpTimKiem.ResumeLayout(false);
            grpTimKiem.PerformLayout();
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLop).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpTimKiem;
        private Label lblTuKhoa;
        private TextBox txtTimKiem;
        private Label lblLocKhoa;
        private ComboBox cboLocKhoa;
        private Label lblSapXep;
        private ComboBox cboSapXep;
        private Button btnTim;
        private Button btnXuatExcel;
        private Label lblTongSo;
        private GroupBox grpThongTin;
        private Label lblMaLop;
        private TextBox txtMaLop;
        private Label lblTenLop;
        private TextBox txtTenLop;
        private Label lblKhoa;
        private ComboBox cboKhoa;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private DataGridView dgvLop;
    }
}
