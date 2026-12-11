namespace QuanLySinhVien.Presentation
{
    partial class FrmTraCuuSinhVien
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
            this.pnlLoc = new System.Windows.Forms.Panel();
            this.lblMaSv = new System.Windows.Forms.Label();
            this.txtMaSv = new System.Windows.Forms.TextBox();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblKhoa = new System.Windows.Forms.Label();
            this.cboKhoa = new System.Windows.Forms.ComboBox();
            this.lblLop = new System.Windows.Forms.Label();
            this.cboLop = new System.Windows.Forms.ComboBox();
            this.lblXepLoai = new System.Windows.Forms.Label();
            this.cboXepLoai = new System.Windows.Forms.ComboBox();
            this.lblSapXep = new System.Windows.Forms.Label();
            this.cboSapXep = new System.Windows.Forms.ComboBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.btnDatLai = new System.Windows.Forms.Button();
            this.dgvKetQua = new System.Windows.Forms.DataGridView();
            this.pnlTrangThai = new System.Windows.Forms.Panel();
            this.lblKetQua = new System.Windows.Forms.Label();
            this.colMaSv = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGioiTinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNgaySinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenLop = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenKhoa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTongTinChi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGpa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colXepLoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKetQua)).BeginInit();
            this.pnlLoc.SuspendLayout();
            this.pnlTrangThai.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlLoc
            // 
            this.pnlLoc.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLoc.Location = new System.Drawing.Point(0, 0);
            this.pnlLoc.Name = "pnlLoc";
            this.pnlLoc.Size = new System.Drawing.Size(1150, 96);
            this.pnlLoc.TabIndex = 0;
            this.pnlLoc.Controls.Add(this.lblMaSv);
            this.pnlLoc.Controls.Add(this.txtMaSv);
            this.pnlLoc.Controls.Add(this.lblHoTen);
            this.pnlLoc.Controls.Add(this.txtHoTen);
            this.pnlLoc.Controls.Add(this.lblKhoa);
            this.pnlLoc.Controls.Add(this.cboKhoa);
            this.pnlLoc.Controls.Add(this.lblLop);
            this.pnlLoc.Controls.Add(this.cboLop);
            this.pnlLoc.Controls.Add(this.lblXepLoai);
            this.pnlLoc.Controls.Add(this.cboXepLoai);
            this.pnlLoc.Controls.Add(this.lblSapXep);
            this.pnlLoc.Controls.Add(this.cboSapXep);
            this.pnlLoc.Controls.Add(this.btnTim);
            this.pnlLoc.Controls.Add(this.btnDatLai);
            // 
            // lblMaSv
            // 
            this.lblMaSv.AutoSize = true;
            this.lblMaSv.Location = new System.Drawing.Point(12, 18);
            this.lblMaSv.Name = "lblMaSv";
            this.lblMaSv.Size = new System.Drawing.Size(60, 15);
            this.lblMaSv.TabIndex = 0;
            this.lblMaSv.Text = "Mã SV:";
            // 
            // txtMaSv
            // 
            this.txtMaSv.Location = new System.Drawing.Point(70, 14);
            this.txtMaSv.Name = "txtMaSv";
            this.txtMaSv.Size = new System.Drawing.Size(130, 23);
            this.txtMaSv.TabIndex = 1;
            // 
            // lblHoTen
            // 
            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Location = new System.Drawing.Point(215, 18);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(60, 15);
            this.lblHoTen.TabIndex = 2;
            this.lblHoTen.Text = "Họ tên:";
            // 
            // txtHoTen
            // 
            this.txtHoTen.Location = new System.Drawing.Point(270, 14);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(200, 23);
            this.txtHoTen.TabIndex = 3;
            // 
            // lblKhoa
            // 
            this.lblKhoa.AutoSize = true;
            this.lblKhoa.Location = new System.Drawing.Point(490, 18);
            this.lblKhoa.Name = "lblKhoa";
            this.lblKhoa.Size = new System.Drawing.Size(60, 15);
            this.lblKhoa.TabIndex = 4;
            this.lblKhoa.Text = "Khoa:";
            // 
            // cboKhoa
            // 
            this.cboKhoa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhoa.FormattingEnabled = true;
            this.cboKhoa.Location = new System.Drawing.Point(535, 14);
            this.cboKhoa.Name = "cboKhoa";
            this.cboKhoa.Size = new System.Drawing.Size(220, 23);
            this.cboKhoa.TabIndex = 5;
            // 
            // lblLop
            // 
            this.lblLop.AutoSize = true;
            this.lblLop.Location = new System.Drawing.Point(775, 18);
            this.lblLop.Name = "lblLop";
            this.lblLop.Size = new System.Drawing.Size(60, 15);
            this.lblLop.TabIndex = 6;
            this.lblLop.Text = "Lớp:";
            // 
            // cboLop
            // 
            this.cboLop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLop.FormattingEnabled = true;
            this.cboLop.Location = new System.Drawing.Point(815, 14);
            this.cboLop.Name = "cboLop";
            this.cboLop.Size = new System.Drawing.Size(260, 23);
            this.cboLop.TabIndex = 7;
            // 
            // lblXepLoai
            // 
            this.lblXepLoai.AutoSize = true;
            this.lblXepLoai.Location = new System.Drawing.Point(12, 58);
            this.lblXepLoai.Name = "lblXepLoai";
            this.lblXepLoai.Size = new System.Drawing.Size(60, 15);
            this.lblXepLoai.TabIndex = 8;
            this.lblXepLoai.Text = "Xếp loại:";
            // 
            // cboXepLoai
            // 
            this.cboXepLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboXepLoai.FormattingEnabled = true;
            this.cboXepLoai.Location = new System.Drawing.Point(80, 54);
            this.cboXepLoai.Name = "cboXepLoai";
            this.cboXepLoai.Size = new System.Drawing.Size(170, 23);
            this.cboXepLoai.TabIndex = 9;
            // 
            // lblSapXep
            // 
            this.lblSapXep.AutoSize = true;
            this.lblSapXep.Location = new System.Drawing.Point(270, 58);
            this.lblSapXep.Name = "lblSapXep";
            this.lblSapXep.Size = new System.Drawing.Size(60, 15);
            this.lblSapXep.TabIndex = 10;
            this.lblSapXep.Text = "Sắp xếp:";
            // 
            // cboSapXep
            // 
            this.cboSapXep.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSapXep.FormattingEnabled = true;
            this.cboSapXep.Location = new System.Drawing.Point(335, 54);
            this.cboSapXep.Name = "cboSapXep";
            this.cboSapXep.Size = new System.Drawing.Size(200, 23);
            this.cboSapXep.TabIndex = 11;
            // 
            // btnTim
            // 
            this.btnTim.Location = new System.Drawing.Point(555, 50);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(110, 32);
            this.btnTim.TabIndex = 12;
            this.btnTim.Text = "Tìm kiếm";
            this.btnTim.UseVisualStyleBackColor = true;
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // btnDatLai
            // 
            this.btnDatLai.Location = new System.Drawing.Point(675, 50);
            this.btnDatLai.Name = "btnDatLai";
            this.btnDatLai.Size = new System.Drawing.Size(110, 32);
            this.btnDatLai.TabIndex = 13;
            this.btnDatLai.Text = "Đặt lại";
            this.btnDatLai.UseVisualStyleBackColor = true;
            this.btnDatLai.Click += new System.EventHandler(this.btnDatLai_Click);
            // 
            // dgvKetQua
            // 
            this.dgvKetQua.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaSv,
            this.colHoTen,
            this.colGioiTinh,
            this.colNgaySinh,
            this.colTenLop,
            this.colTenKhoa,
            this.colTongTinChi,
            this.colGpa,
            this.colXepLoai
            });
            this.dgvKetQua.AllowUserToAddRows = false;
            this.dgvKetQua.AllowUserToDeleteRows = false;
            this.dgvKetQua.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKetQua.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvKetQua.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvKetQua.Location = new System.Drawing.Point(0, 96);
            this.dgvKetQua.Name = "dgvKetQua";
            this.dgvKetQua.MultiSelect = false;
            this.dgvKetQua.ReadOnly = true;
            this.dgvKetQua.RowHeadersVisible = false;
            this.dgvKetQua.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKetQua.Size = new System.Drawing.Size(1150, 524);
            this.dgvKetQua.TabIndex = 1;
            this.dgvKetQua.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvKetQua_CellFormatting);
            // 
            // pnlTrangThai
            // 
            this.pnlTrangThai.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTrangThai.Location = new System.Drawing.Point(0, 620);
            this.pnlTrangThai.Name = "pnlTrangThai";
            this.pnlTrangThai.Size = new System.Drawing.Size(1150, 30);
            this.pnlTrangThai.TabIndex = 2;
            this.pnlTrangThai.Controls.Add(this.lblKetQua);
            // 
            // lblKetQua
            // 
            this.lblKetQua.AutoSize = true;
            this.lblKetQua.Location = new System.Drawing.Point(12, 8);
            this.lblKetQua.Name = "lblKetQua";
            this.lblKetQua.Size = new System.Drawing.Size(0, 15);
            this.lblKetQua.TabIndex = 0;
            // 
            // colMaSv
            // 
            this.colMaSv.DataPropertyName = "MaSv";
            this.colMaSv.HeaderText = "Mã SV";
            this.colMaSv.Name = "colMaSv";
            this.colMaSv.FillWeight = 9F;
            this.colMaSv.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colHoTen
            // 
            this.colHoTen.DataPropertyName = "HoTen";
            this.colHoTen.HeaderText = "Họ và tên";
            this.colHoTen.Name = "colHoTen";
            this.colHoTen.FillWeight = 22F;
            this.colHoTen.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colGioiTinh
            // 
            this.colGioiTinh.DataPropertyName = "GioiTinh";
            this.colGioiTinh.HeaderText = "Giới tính";
            this.colGioiTinh.Name = "colGioiTinh";
            this.colGioiTinh.FillWeight = 7F;
            this.colGioiTinh.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colNgaySinh
            // 
            this.colNgaySinh.DataPropertyName = "NgaySinh";
            this.colNgaySinh.HeaderText = "Ngày sinh";
            this.colNgaySinh.Name = "colNgaySinh";
            this.colNgaySinh.FillWeight = 10F;
            this.colNgaySinh.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colTenLop
            // 
            this.colTenLop.DataPropertyName = "TenLop";
            this.colTenLop.HeaderText = "Lớp";
            this.colTenLop.Name = "colTenLop";
            this.colTenLop.FillWeight = 18F;
            this.colTenLop.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colTenKhoa
            // 
            this.colTenKhoa.DataPropertyName = "TenKhoa";
            this.colTenKhoa.HeaderText = "Khoa";
            this.colTenKhoa.Name = "colTenKhoa";
            this.colTenKhoa.FillWeight = 17F;
            this.colTenKhoa.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colTongTinChi
            // 
            this.colTongTinChi.DataPropertyName = "TongTinChi";
            this.colTongTinChi.HeaderText = "Tổng TC";
            this.colTongTinChi.Name = "colTongTinChi";
            this.colTongTinChi.FillWeight = 7F;
            this.colTongTinChi.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colGpa
            // 
            this.colGpa.DataPropertyName = "GpaHienThi";
            this.colGpa.HeaderText = "GPA (hệ 4)";
            this.colGpa.Name = "colGpa";
            this.colGpa.FillWeight = 9F;
            this.colGpa.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colXepLoai
            // 
            this.colXepLoai.DataPropertyName = "XepLoai";
            this.colXepLoai.HeaderText = "Xếp loại";
            this.colXepLoai.Name = "colXepLoai";
            this.colXepLoai.FillWeight = 11F;
            this.colXepLoai.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // FrmTraCuuSinhVien
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1150, 650);
            this.Controls.Add(this.dgvKetQua);
            this.Controls.Add(this.pnlTrangThai);
            this.Controls.Add(this.pnlLoc);
            this.AcceptButton = this.btnTim;
            this.Name = "FrmTraCuuSinhVien";
            this.Text = "Tra cứu sinh viên";
            Load += new System.EventHandler(this.FrmTraCuuSinhVien_Load);
            this.cboKhoa.SelectedIndexChanged += new System.EventHandler(this.cboKhoa_SelectedIndexChanged);
            this.pnlLoc.ResumeLayout(false);
            this.pnlLoc.PerformLayout();
            this.pnlTrangThai.ResumeLayout(false);
            this.pnlTrangThai.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKetQua)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlLoc;
        private System.Windows.Forms.Label lblMaSv;
        private System.Windows.Forms.TextBox txtMaSv;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblKhoa;
        private System.Windows.Forms.ComboBox cboKhoa;
        private System.Windows.Forms.Label lblLop;
        private System.Windows.Forms.ComboBox cboLop;
        private System.Windows.Forms.Label lblXepLoai;
        private System.Windows.Forms.ComboBox cboXepLoai;
        private System.Windows.Forms.Label lblSapXep;
        private System.Windows.Forms.ComboBox cboSapXep;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.Button btnDatLai;
        private System.Windows.Forms.DataGridView dgvKetQua;
        private System.Windows.Forms.Panel pnlTrangThai;
        private System.Windows.Forms.Label lblKetQua;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaSv;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGioiTinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgaySinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenLop;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenKhoa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTongTinChi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGpa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colXepLoai;
    }
}
