namespace QuanLySinhVien.Presentation
{
    partial class FrmSinhVien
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
            lblTuKhoa = new Label();
            txtTimKiem = new TextBox();
            lblLoc = new Label();
            lblSapXep = new Label();
            lblTongSo = new Label();
            cboLocLop = new ComboBox();
            cboSapXep = new ComboBox();
            btnTim = new Button();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            l = new Label();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            cboLop = new ComboBox();
            txtEmail = new TextBox();
            cboGioiTinh = new ComboBox();
            dtpNgaySinh = new DateTimePicker();
            txtHoTen = new TextBox();
            txtMaSV = new TextBox();
            dgvSinhVien = new DataGridView();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();
            // 
            // lblTuKhoa
            // 
            lblTuKhoa.AutoSize = true;
            lblTuKhoa.Location = new Point(17, 42);
            lblTuKhoa.Name = "lblTuKhoa";
            lblTuKhoa.Size = new Size(67, 20);
            lblTuKhoa.TabIndex = 0;
            lblTuKhoa.Text = "Từ Khóa:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(90, 39);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(125, 27);
            txtTimKiem.TabIndex = 1;
            txtTimKiem.KeyDown += txtTimKiem_KeyDown;
            // 
            // lblLoc
            // 
            lblLoc.AutoSize = true;
            lblLoc.Location = new Point(228, 42);
            lblLoc.Name = "lblLoc";
            lblLoc.Size = new Size(41, 20);
            lblLoc.TabIndex = 2;
            lblLoc.Text = "Lớp: ";
            // 
            // lblSapXep
            // 
            lblSapXep.AutoSize = true;
            lblSapXep.Location = new Point(454, 41);
            lblSapXep.Name = "lblSapXep";
            lblSapXep.Size = new Size(65, 20);
            lblSapXep.TabIndex = 3;
            lblSapXep.Text = "Sắp xếp:";
            // 
            // lblTongSo
            // 
            lblTongSo.AutoSize = true;
            lblTongSo.Location = new Point(846, 42);
            lblTongSo.Name = "lblTongSo";
            lblTongSo.Size = new Size(119, 20);
            lblTongSo.TabIndex = 4;
            lblTongSo.Text = "Tổng: 0 sinh viên";
            // 
            // cboLocLop
            // 
            cboLocLop.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocLop.FormattingEnabled = true;
            cboLocLop.Location = new Point(275, 38);
            cboLocLop.Name = "cboLocLop";
            cboLocLop.Size = new Size(151, 28);
            cboLocLop.TabIndex = 5;
            cboLocLop.SelectedIndexChanged += cboLocLop_SelectedIndexChanged;
            // 
            // cboSapXep
            // 
            cboSapXep.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSapXep.FormattingEnabled = true;
            cboSapXep.Location = new Point(525, 38);
            cboSapXep.Name = "cboSapXep";
            cboSapXep.Size = new Size(151, 28);
            cboSapXep.TabIndex = 6;
            cboSapXep.SelectedIndexChanged += cboSapXep_SelectedIndexChanged;
            // 
            // btnTim
            // 
            btnTim.Location = new Point(746, 38);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(94, 29);
            btnTim.TabIndex = 7;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblTuKhoa);
            groupBox1.Controls.Add(lblTongSo);
            groupBox1.Controls.Add(btnTim);
            groupBox1.Controls.Add(txtTimKiem);
            groupBox1.Controls.Add(cboSapXep);
            groupBox1.Controls.Add(lblLoc);
            groupBox1.Controls.Add(cboLocLop);
            groupBox1.Controls.Add(lblSapXep);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1005, 91);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tìm Kiếm";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(l);
            groupBox2.Controls.Add(btnLamMoi);
            groupBox2.Controls.Add(btnXoa);
            groupBox2.Controls.Add(btnSua);
            groupBox2.Controls.Add(btnThem);
            groupBox2.Controls.Add(cboLop);
            groupBox2.Controls.Add(txtEmail);
            groupBox2.Controls.Add(cboGioiTinh);
            groupBox2.Controls.Add(dtpNgaySinh);
            groupBox2.Controls.Add(txtHoTen);
            groupBox2.Controls.Add(txtMaSV);
            groupBox2.Dock = DockStyle.Bottom;
            groupBox2.Location = new Point(0, 349);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1005, 240);
            groupBox2.TabIndex = 9;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông in sinh viên";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(600, 146);
            label6.Name = "label6";
            label6.Size = new Size(34, 20);
            label6.TabIndex = 15;
            label6.Text = "Lớp";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(600, 94);
            label5.Name = "label5";
            label5.Size = new Size(46, 20);
            label5.TabIndex = 14;
            label5.Text = "Email";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(600, 32);
            label4.Name = "label4";
            label4.Size = new Size(68, 20);
            label4.TabIndex = 13;
            label4.Text = "Giới Tính";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(50, 146);
            label3.Name = "label3";
            label3.Size = new Size(76, 20);
            label3.TabIndex = 12;
            label3.Text = "Ngày Sinh";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(50, 90);
            label2.Name = "label2";
            label2.Size = new Size(56, 20);
            label2.TabIndex = 11;
            label2.Text = "Họ Tên";
            // 
            // l
            // 
            l.AutoSize = true;
            l.Location = new Point(50, 32);
            l.Name = "l";
            l.Size = new Size(51, 20);
            l.TabIndex = 10;
            l.Text = "Mã SV";
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(708, 198);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(94, 29);
            btnLamMoi.TabIndex = 9;
            btnLamMoi.Text = "Làm Mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(502, 200);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 8;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(287, 199);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 7;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(116, 198);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 6;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // cboLop
            // 
            cboLop.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLop.FormattingEnabled = true;
            cboLop.Location = new Point(689, 141);
            cboLop.Name = "cboLop";
            cboLop.Size = new Size(151, 28);
            cboLop.TabIndex = 5;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(689, 87);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(125, 27);
            txtEmail.TabIndex = 4;
            // 
            // cboGioiTinh
            // 
            cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGioiTinh.FormattingEnabled = true;
            cboGioiTinh.Location = new Point(689, 25);
            cboGioiTinh.Name = "cboGioiTinh";
            cboGioiTinh.Size = new Size(151, 28);
            cboGioiTinh.TabIndex = 3;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.Location = new Point(144, 141);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(250, 27);
            dtpNgaySinh.TabIndex = 2;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(144, 87);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(125, 27);
            txtHoTen.TabIndex = 1;
            // 
            // txtMaSV
            // 
            txtMaSV.Location = new Point(144, 25);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(125, 27);
            txtMaSV.TabIndex = 0;
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.AllowUserToDeleteRows = false;
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinhVien.Dock = DockStyle.Fill;
            dgvSinhVien.Location = new Point(0, 91);
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.RowHeadersVisible = false;
            dgvSinhVien.RowHeadersWidth = 51;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.Size = new Size(1005, 258);
            dgvSinhVien.TabIndex = 10;
            dgvSinhVien.CellClick += dgvSinhVien_CellClick;
            dgvSinhVien.CellContentClick += dgvSinhVien_CellContentClick;
            // 
            // FrmSinhVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1005, 589);
            Controls.Add(dgvSinhVien);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "FrmSinhVien";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý sinh viên";
            Load += FrmSinhVien_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTuKhoa;
        private TextBox txtTimKiem;
        private Label lblLoc;
        private Label lblSapXep;
        private Label lblTongSo;
        private ComboBox cboLocLop;
        private ComboBox cboSapXep;
        private Button btnTim;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private TextBox txtMaSV;
        private TextBox txtHoTen;
        private DateTimePicker dtpNgaySinh;
        private ComboBox cboGioiTinh;
        private TextBox txtEmail;
        private ComboBox cboLop;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Label l;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private DataGridView dgvSinhVien;
    }
}