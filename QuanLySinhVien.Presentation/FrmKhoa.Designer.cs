namespace QuanLySinhVien.Presentation
{
    partial class FrmKhoa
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
            lblSapXep = new Label();
            cboSapXep = new ComboBox();
            btnTim = new Button();
            btnXuatExcel = new Button();
            lblTongSo = new Label();
            grpThongTin = new GroupBox();
            lblMaKhoa = new Label();
            txtMaKhoa = new TextBox();
            lblTenKhoa = new Label();
            txtTenKhoa = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            dgvKhoa = new DataGridView();
            grpTimKiem.SuspendLayout();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhoa).BeginInit();
            SuspendLayout();
            //
            // grpTimKiem
            //
            grpTimKiem.Controls.Add(lblTuKhoa);
            grpTimKiem.Controls.Add(txtTimKiem);
            grpTimKiem.Controls.Add(lblSapXep);
            grpTimKiem.Controls.Add(cboSapXep);
            grpTimKiem.Controls.Add(btnTim);
            grpTimKiem.Controls.Add(btnXuatExcel);
            grpTimKiem.Controls.Add(lblTongSo);
            grpTimKiem.Dock = DockStyle.Top;
            grpTimKiem.Location = new Point(0, 0);
            grpTimKiem.Name = "grpTimKiem";
            grpTimKiem.Size = new Size(1005, 91);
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
            txtTimKiem.PlaceholderText = "Mã hoặc tên khoa";
            txtTimKiem.Size = new Size(200, 27);
            txtTimKiem.TabIndex = 1;
            txtTimKiem.KeyDown += txtTimKiem_KeyDown;
            //
            // lblSapXep
            //
            lblSapXep.AutoSize = true;
            lblSapXep.Location = new Point(310, 42);
            lblSapXep.Name = "lblSapXep";
            lblSapXep.Size = new Size(65, 20);
            lblSapXep.TabIndex = 2;
            lblSapXep.Text = "Sắp xếp:";
            //
            // cboSapXep
            //
            cboSapXep.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSapXep.FormattingEnabled = true;
            cboSapXep.Location = new Point(381, 38);
            cboSapXep.Name = "cboSapXep";
            cboSapXep.Size = new Size(170, 28);
            cboSapXep.TabIndex = 3;
            cboSapXep.SelectedIndexChanged += cboSapXep_SelectedIndexChanged;
            //
            // btnTim
            //
            btnTim.Location = new Point(570, 38);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(94, 29);
            btnTim.TabIndex = 4;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            //
            // btnXuatExcel
            //
            btnXuatExcel.Location = new Point(680, 38);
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
            lblTongSo.Location = new Point(810, 42);
            lblTongSo.Name = "lblTongSo";
            lblTongSo.Size = new Size(84, 20);
            lblTongSo.TabIndex = 6;
            lblTongSo.Text = "Tổng: 0 khoa";
            //
            // grpThongTin
            //
            grpThongTin.Controls.Add(lblMaKhoa);
            grpThongTin.Controls.Add(txtMaKhoa);
            grpThongTin.Controls.Add(lblTenKhoa);
            grpThongTin.Controls.Add(txtTenKhoa);
            grpThongTin.Controls.Add(btnThem);
            grpThongTin.Controls.Add(btnSua);
            grpThongTin.Controls.Add(btnXoa);
            grpThongTin.Controls.Add(btnLamMoi);
            grpThongTin.Dock = DockStyle.Bottom;
            grpThongTin.Location = new Point(0, 439);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(1005, 150);
            grpThongTin.TabIndex = 2;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin khoa";
            //
            // lblMaKhoa
            //
            lblMaKhoa.AutoSize = true;
            lblMaKhoa.Location = new Point(50, 40);
            lblMaKhoa.Name = "lblMaKhoa";
            lblMaKhoa.Size = new Size(65, 20);
            lblMaKhoa.TabIndex = 0;
            lblMaKhoa.Text = "Mã khoa";
            //
            // txtMaKhoa
            //
            txtMaKhoa.CharacterCasing = CharacterCasing.Upper;
            txtMaKhoa.Location = new Point(150, 37);
            txtMaKhoa.MaxLength = 10;
            txtMaKhoa.Name = "txtMaKhoa";
            txtMaKhoa.Size = new Size(150, 27);
            txtMaKhoa.TabIndex = 1;
            //
            // lblTenKhoa
            //
            lblTenKhoa.AutoSize = true;
            lblTenKhoa.Location = new Point(350, 40);
            lblTenKhoa.Name = "lblTenKhoa";
            lblTenKhoa.Size = new Size(68, 20);
            lblTenKhoa.TabIndex = 2;
            lblTenKhoa.Text = "Tên khoa";
            //
            // txtTenKhoa
            //
            txtTenKhoa.Location = new Point(450, 37);
            txtTenKhoa.MaxLength = 100;
            txtTenKhoa.Name = "txtTenKhoa";
            txtTenKhoa.Size = new Size(340, 27);
            txtTenKhoa.TabIndex = 3;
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
            // dgvKhoa
            //
            dgvKhoa.AllowUserToAddRows = false;
            dgvKhoa.AllowUserToDeleteRows = false;
            dgvKhoa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhoa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKhoa.Dock = DockStyle.Fill;
            dgvKhoa.Location = new Point(0, 91);
            dgvKhoa.MultiSelect = false;
            dgvKhoa.Name = "dgvKhoa";
            dgvKhoa.ReadOnly = true;
            dgvKhoa.RowHeadersVisible = false;
            dgvKhoa.RowHeadersWidth = 51;
            dgvKhoa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhoa.Size = new Size(1005, 348);
            dgvKhoa.TabIndex = 1;
            dgvKhoa.CellClick += dgvKhoa_CellClick;
            //
            // FrmKhoa
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1005, 589);
            Controls.Add(dgvKhoa);
            Controls.Add(grpThongTin);
            Controls.Add(grpTimKiem);
            Name = "FrmKhoa";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý khoa";
            Load += FrmKhoa_Load;
            grpTimKiem.ResumeLayout(false);
            grpTimKiem.PerformLayout();
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhoa).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpTimKiem;
        private Label lblTuKhoa;
        private TextBox txtTimKiem;
        private Label lblSapXep;
        private ComboBox cboSapXep;
        private Button btnTim;
        private Button btnXuatExcel;
        private Label lblTongSo;
        private GroupBox grpThongTin;
        private Label lblMaKhoa;
        private TextBox txtMaKhoa;
        private Label lblTenKhoa;
        private TextBox txtTenKhoa;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private DataGridView dgvKhoa;
    }
}
