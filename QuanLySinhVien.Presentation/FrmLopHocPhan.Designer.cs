namespace QuanLySinhVien.Presentation
{
    partial class FrmLopHocPhan
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer? components = null;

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
            this.pnlTimKiem = new System.Windows.Forms.Panel();
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.btnTatCa = new System.Windows.Forms.Button();
            this.dgvLopHocPhan = new System.Windows.Forms.DataGridView();
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.lblMaLhp = new System.Windows.Forms.Label();
            this.txtMaLhp = new System.Windows.Forms.TextBox();
            this.lblMonHoc = new System.Windows.Forms.Label();
            this.cboMonHoc = new System.Windows.Forms.ComboBox();
            this.lblHocKy = new System.Windows.Forms.Label();
            this.cboHocKy = new System.Windows.Forms.ComboBox();
            this.lblNamHoc = new System.Windows.Forms.Label();
            this.txtNamHoc = new System.Windows.Forms.TextBox();
            this.lblGiangVien = new System.Windows.Forms.Label();
            this.txtGiangVien = new System.Windows.Forms.TextBox();
            this.lblSiSoToiDa = new System.Windows.Forms.Label();
            this.nudSiSoToiDa = new System.Windows.Forms.NumericUpDown();
            this.lblSiSoHienTai = new System.Windows.Forms.Label();
            this.txtSiSoHienTai = new System.Windows.Forms.TextBox();
            this.btnNhapMoi = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.colMaLhp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoTinChi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHocKy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNamHoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGiangVien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSiSoToiDa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSiSoHienTai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLopHocPhan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSiSoToiDa)).BeginInit();
            this.pnlTimKiem.SuspendLayout();
            this.grpThongTin.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTimKiem
            // 
            this.pnlTimKiem.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTimKiem.Location = new System.Drawing.Point(0, 0);
            this.pnlTimKiem.Name = "pnlTimKiem";
            this.pnlTimKiem.Size = new System.Drawing.Size(1100, 48);
            this.pnlTimKiem.TabIndex = 0;
            this.pnlTimKiem.Controls.Add(this.btnTatCa);
            this.pnlTimKiem.Controls.Add(this.btnTim);
            this.pnlTimKiem.Controls.Add(this.txtTimKiem);
            this.pnlTimKiem.Controls.Add(this.lblTimKiem);
            // 
            // lblTimKiem
            // 
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Location = new System.Drawing.Point(12, 16);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.Size = new System.Drawing.Size(60, 15);
            this.lblTimKiem.TabIndex = 0;
            this.lblTimKiem.Text = "Tìm kiếm:";
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Location = new System.Drawing.Point(80, 12);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(320, 23);
            this.txtTimKiem.TabIndex = 1;
            this.txtTimKiem.PlaceholderText = "Mã LHP, mã/tên môn, giảng viên...";
            this.txtTimKiem.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTimKiem_KeyDown);
            // 
            // btnTim
            // 
            this.btnTim.Location = new System.Drawing.Point(410, 10);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(80, 28);
            this.btnTim.TabIndex = 2;
            this.btnTim.Text = "Tìm";
            this.btnTim.UseVisualStyleBackColor = true;
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // btnTatCa
            // 
            this.btnTatCa.Location = new System.Drawing.Point(498, 10);
            this.btnTatCa.Name = "btnTatCa";
            this.btnTatCa.Size = new System.Drawing.Size(100, 28);
            this.btnTatCa.TabIndex = 3;
            this.btnTatCa.Text = "Hiện tất cả";
            this.btnTatCa.UseVisualStyleBackColor = true;
            this.btnTatCa.Click += new System.EventHandler(this.btnTatCa_Click);
            // 
            // dgvLopHocPhan
            // 
            this.dgvLopHocPhan.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaLhp,
            this.colMaMon,
            this.colTenMon,
            this.colSoTinChi,
            this.colHocKy,
            this.colNamHoc,
            this.colGiangVien,
            this.colSiSoToiDa,
            this.colSiSoHienTai
            });
            this.dgvLopHocPhan.AllowUserToAddRows = false;
            this.dgvLopHocPhan.AllowUserToDeleteRows = false;
            this.dgvLopHocPhan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLopHocPhan.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvLopHocPhan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLopHocPhan.Location = new System.Drawing.Point(0, 48);
            this.dgvLopHocPhan.Name = "dgvLopHocPhan";
            this.dgvLopHocPhan.MultiSelect = false;
            this.dgvLopHocPhan.ReadOnly = true;
            this.dgvLopHocPhan.RowHeadersVisible = false;
            this.dgvLopHocPhan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLopHocPhan.Size = new System.Drawing.Size(1100, 362);
            this.dgvLopHocPhan.TabIndex = 1;
            this.dgvLopHocPhan.SelectionChanged += new System.EventHandler(this.dgvLopHocPhan_SelectionChanged);
            // 
            // grpThongTin
            // 
            this.grpThongTin.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpThongTin.Location = new System.Drawing.Point(0, 410);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Size = new System.Drawing.Size(1100, 230);
            this.grpThongTin.TabIndex = 2;
            this.grpThongTin.TabStop = false;
            this.grpThongTin.Text = "Thông tin lớp học phần";
            this.grpThongTin.Controls.Add(this.lblMaLhp);
            this.grpThongTin.Controls.Add(this.txtMaLhp);
            this.grpThongTin.Controls.Add(this.lblMonHoc);
            this.grpThongTin.Controls.Add(this.cboMonHoc);
            this.grpThongTin.Controls.Add(this.lblHocKy);
            this.grpThongTin.Controls.Add(this.cboHocKy);
            this.grpThongTin.Controls.Add(this.lblNamHoc);
            this.grpThongTin.Controls.Add(this.txtNamHoc);
            this.grpThongTin.Controls.Add(this.lblGiangVien);
            this.grpThongTin.Controls.Add(this.txtGiangVien);
            this.grpThongTin.Controls.Add(this.lblSiSoToiDa);
            this.grpThongTin.Controls.Add(this.nudSiSoToiDa);
            this.grpThongTin.Controls.Add(this.lblSiSoHienTai);
            this.grpThongTin.Controls.Add(this.txtSiSoHienTai);
            this.grpThongTin.Controls.Add(this.btnNhapMoi);
            this.grpThongTin.Controls.Add(this.btnThem);
            this.grpThongTin.Controls.Add(this.btnSua);
            this.grpThongTin.Controls.Add(this.btnXoa);
            // 
            // lblMaLhp
            // 
            this.lblMaLhp.AutoSize = true;
            this.lblMaLhp.Location = new System.Drawing.Point(20, 35);
            this.lblMaLhp.Name = "lblMaLhp";
            this.lblMaLhp.Size = new System.Drawing.Size(60, 15);
            this.lblMaLhp.TabIndex = 0;
            this.lblMaLhp.Text = "Mã lớp học phần:";
            // 
            // txtMaLhp
            // 
            this.txtMaLhp.Location = new System.Drawing.Point(150, 32);
            this.txtMaLhp.Name = "txtMaLhp";
            this.txtMaLhp.Size = new System.Drawing.Size(220, 23);
            this.txtMaLhp.TabIndex = 1;
            this.txtMaLhp.MaxLength = 15;
            // 
            // lblMonHoc
            // 
            this.lblMonHoc.AutoSize = true;
            this.lblMonHoc.Location = new System.Drawing.Point(410, 35);
            this.lblMonHoc.Name = "lblMonHoc";
            this.lblMonHoc.Size = new System.Drawing.Size(60, 15);
            this.lblMonHoc.TabIndex = 2;
            this.lblMonHoc.Text = "Môn học:";
            // 
            // cboMonHoc
            // 
            this.cboMonHoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMonHoc.FormattingEnabled = true;
            this.cboMonHoc.Location = new System.Drawing.Point(520, 32);
            this.cboMonHoc.Name = "cboMonHoc";
            this.cboMonHoc.Size = new System.Drawing.Size(360, 23);
            this.cboMonHoc.TabIndex = 3;
            // 
            // lblHocKy
            // 
            this.lblHocKy.AutoSize = true;
            this.lblHocKy.Location = new System.Drawing.Point(20, 75);
            this.lblHocKy.Name = "lblHocKy";
            this.lblHocKy.Size = new System.Drawing.Size(60, 15);
            this.lblHocKy.TabIndex = 4;
            this.lblHocKy.Text = "Học kỳ:";
            // 
            // cboHocKy
            // 
            this.cboHocKy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHocKy.FormattingEnabled = true;
            this.cboHocKy.Location = new System.Drawing.Point(150, 72);
            this.cboHocKy.Name = "cboHocKy";
            this.cboHocKy.Size = new System.Drawing.Size(120, 23);
            this.cboHocKy.TabIndex = 5;
            this.cboHocKy.Items.AddRange(new object[] { 1, 2, 3 });
            // 
            // lblNamHoc
            // 
            this.lblNamHoc.AutoSize = true;
            this.lblNamHoc.Location = new System.Drawing.Point(410, 75);
            this.lblNamHoc.Name = "lblNamHoc";
            this.lblNamHoc.Size = new System.Drawing.Size(60, 15);
            this.lblNamHoc.TabIndex = 6;
            this.lblNamHoc.Text = "Năm học:";
            // 
            // txtNamHoc
            // 
            this.txtNamHoc.Location = new System.Drawing.Point(520, 72);
            this.txtNamHoc.Name = "txtNamHoc";
            this.txtNamHoc.Size = new System.Drawing.Size(160, 23);
            this.txtNamHoc.TabIndex = 7;
            this.txtNamHoc.PlaceholderText = "2026-2027";
            this.txtNamHoc.MaxLength = 9;
            // 
            // lblGiangVien
            // 
            this.lblGiangVien.AutoSize = true;
            this.lblGiangVien.Location = new System.Drawing.Point(20, 115);
            this.lblGiangVien.Name = "lblGiangVien";
            this.lblGiangVien.Size = new System.Drawing.Size(60, 15);
            this.lblGiangVien.TabIndex = 8;
            this.lblGiangVien.Text = "Giảng viên:";
            // 
            // txtGiangVien
            // 
            this.txtGiangVien.Location = new System.Drawing.Point(150, 112);
            this.txtGiangVien.Name = "txtGiangVien";
            this.txtGiangVien.Size = new System.Drawing.Size(220, 23);
            this.txtGiangVien.TabIndex = 9;
            this.txtGiangVien.MaxLength = 100;
            // 
            // lblSiSoToiDa
            // 
            this.lblSiSoToiDa.AutoSize = true;
            this.lblSiSoToiDa.Location = new System.Drawing.Point(410, 115);
            this.lblSiSoToiDa.Name = "lblSiSoToiDa";
            this.lblSiSoToiDa.Size = new System.Drawing.Size(60, 15);
            this.lblSiSoToiDa.TabIndex = 10;
            this.lblSiSoToiDa.Text = "Sĩ số tối đa:";
            // 
            // nudSiSoToiDa
            // 
            this.nudSiSoToiDa.Location = new System.Drawing.Point(520, 112);
            this.nudSiSoToiDa.Name = "nudSiSoToiDa";
            this.nudSiSoToiDa.Size = new System.Drawing.Size(100, 23);
            this.nudSiSoToiDa.TabIndex = 11;
            this.nudSiSoToiDa.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudSiSoToiDa.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.nudSiSoToiDa.Value = new decimal(new int[] { 40, 0, 0, 0 });
            // 
            // lblSiSoHienTai
            // 
            this.lblSiSoHienTai.AutoSize = true;
            this.lblSiSoHienTai.Location = new System.Drawing.Point(410, 155);
            this.lblSiSoHienTai.Name = "lblSiSoHienTai";
            this.lblSiSoHienTai.Size = new System.Drawing.Size(60, 15);
            this.lblSiSoHienTai.TabIndex = 12;
            this.lblSiSoHienTai.Text = "Sĩ số hiện tại:";
            // 
            // txtSiSoHienTai
            // 
            this.txtSiSoHienTai.Location = new System.Drawing.Point(520, 152);
            this.txtSiSoHienTai.Name = "txtSiSoHienTai";
            this.txtSiSoHienTai.Size = new System.Drawing.Size(100, 23);
            this.txtSiSoHienTai.TabIndex = 13;
            this.txtSiSoHienTai.ReadOnly = true;
            this.txtSiSoHienTai.TabStop = false;
            // 
            // btnNhapMoi
            // 
            this.btnNhapMoi.Location = new System.Drawing.Point(20, 185);
            this.btnNhapMoi.Name = "btnNhapMoi";
            this.btnNhapMoi.Size = new System.Drawing.Size(100, 34);
            this.btnNhapMoi.TabIndex = 14;
            this.btnNhapMoi.Text = "Nhập mới";
            this.btnNhapMoi.UseVisualStyleBackColor = true;
            this.btnNhapMoi.Click += new System.EventHandler(this.btnNhapMoi_Click);
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(130, 185);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(100, 34);
            this.btnThem.TabIndex = 15;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(240, 185);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(100, 34);
            this.btnSua.TabIndex = 16;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(350, 185);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(100, 34);
            this.btnXoa.TabIndex = 17;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // colMaLhp
            // 
            this.colMaLhp.DataPropertyName = "MaLhp";
            this.colMaLhp.HeaderText = "Mã LHP";
            this.colMaLhp.Name = "colMaLhp";
            this.colMaLhp.FillWeight = 11F;
            this.colMaLhp.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colMaMon
            // 
            this.colMaMon.DataPropertyName = "MaMon";
            this.colMaMon.HeaderText = "Mã môn";
            this.colMaMon.Name = "colMaMon";
            this.colMaMon.FillWeight = 9F;
            this.colMaMon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colTenMon
            // 
            this.colTenMon.DataPropertyName = "TenMon";
            this.colTenMon.HeaderText = "Tên môn";
            this.colTenMon.Name = "colTenMon";
            this.colTenMon.FillWeight = 24F;
            this.colTenMon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colSoTinChi
            // 
            this.colSoTinChi.DataPropertyName = "SoTinChi";
            this.colSoTinChi.HeaderText = "TC";
            this.colSoTinChi.Name = "colSoTinChi";
            this.colSoTinChi.FillWeight = 5F;
            this.colSoTinChi.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colHocKy
            // 
            this.colHocKy.DataPropertyName = "HocKy";
            this.colHocKy.HeaderText = "Học kỳ";
            this.colHocKy.Name = "colHocKy";
            this.colHocKy.FillWeight = 7F;
            this.colHocKy.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colNamHoc
            // 
            this.colNamHoc.DataPropertyName = "NamHoc";
            this.colNamHoc.HeaderText = "Năm học";
            this.colNamHoc.Name = "colNamHoc";
            this.colNamHoc.FillWeight = 10F;
            this.colNamHoc.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colGiangVien
            // 
            this.colGiangVien.DataPropertyName = "GiangVien";
            this.colGiangVien.HeaderText = "Giảng viên";
            this.colGiangVien.Name = "colGiangVien";
            this.colGiangVien.FillWeight = 20F;
            this.colGiangVien.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colSiSoToiDa
            // 
            this.colSiSoToiDa.DataPropertyName = "SiSoToiDa";
            this.colSiSoToiDa.HeaderText = "Sĩ số tối đa";
            this.colSiSoToiDa.Name = "colSiSoToiDa";
            this.colSiSoToiDa.FillWeight = 9F;
            this.colSiSoToiDa.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colSiSoHienTai
            // 
            this.colSiSoHienTai.DataPropertyName = "SiSoHienTai";
            this.colSiSoHienTai.HeaderText = "Sĩ số hiện tại";
            this.colSiSoHienTai.Name = "colSiSoHienTai";
            this.colSiSoHienTai.FillWeight = 10F;
            this.colSiSoHienTai.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // FrmLopHocPhan
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 640);
            this.Controls.Add(this.dgvLopHocPhan);
            this.Controls.Add(this.grpThongTin);
            this.Controls.Add(this.pnlTimKiem);
            this.Name = "FrmLopHocPhan";
            this.Text = "Quản lý lớp học phần";
            Load += new System.EventHandler(this.FrmLopHocPhan_Load);
            this.pnlTimKiem.ResumeLayout(false);
            this.pnlTimKiem.PerformLayout();
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLopHocPhan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSiSoToiDa)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTimKiem;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.Button btnTatCa;
        private System.Windows.Forms.DataGridView dgvLopHocPhan;
        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblMaLhp;
        private System.Windows.Forms.TextBox txtMaLhp;
        private System.Windows.Forms.Label lblMonHoc;
        private System.Windows.Forms.ComboBox cboMonHoc;
        private System.Windows.Forms.Label lblHocKy;
        private System.Windows.Forms.ComboBox cboHocKy;
        private System.Windows.Forms.Label lblNamHoc;
        private System.Windows.Forms.TextBox txtNamHoc;
        private System.Windows.Forms.Label lblGiangVien;
        private System.Windows.Forms.TextBox txtGiangVien;
        private System.Windows.Forms.Label lblSiSoToiDa;
        private System.Windows.Forms.NumericUpDown nudSiSoToiDa;
        private System.Windows.Forms.Label lblSiSoHienTai;
        private System.Windows.Forms.TextBox txtSiSoHienTai;
        private System.Windows.Forms.Button btnNhapMoi;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaLhp;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoTinChi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHocKy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNamHoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGiangVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSiSoToiDa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSiSoHienTai;
    }
}
