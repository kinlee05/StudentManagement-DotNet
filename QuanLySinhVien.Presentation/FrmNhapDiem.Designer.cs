namespace QuanLySinhVien.Presentation
{
    partial class FrmNhapDiem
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
            tabMain = new TabControl();
            tabNhapDiem = new TabPage();
            panel1 = new Panel();
            btnXoa = new Button();
            btnLuu = new Button();
            lblThi = new Label();
            txtThi = new TextBox();
            txtQuaTrinh = new TextBox();
            lblQuaTrinh = new Label();
            lblSinhVien = new Label();
            pnlTrenNhap = new Panel();
            cboLopHocPhan = new ComboBox();
            cboKyHoc = new ComboBox();
            lblLopHocPhan = new Label();
            lblKyHoc = new Label();
            dgvDiem = new DataGridView();
            tabBangDiem = new TabPage();
            dgvBangDiem = new DataGridView();
            panel3 = new Panel();
            lblGpa = new Label();
            panel2 = new Panel();
            cboSinhVien = new ComboBox();
            lblSinhVienGpa = new Label();
            tabMain.SuspendLayout();
            tabNhapDiem.SuspendLayout();
            panel1.SuspendLayout();
            pnlTrenNhap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDiem).BeginInit();
            tabBangDiem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBangDiem).BeginInit();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabNhapDiem);
            tabMain.Controls.Add(tabBangDiem);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Location = new Point(0, 0);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(800, 450);
            tabMain.TabIndex = 1;
            tabMain.SelectedIndexChanged += tabMain_SelectedIndexChanged;
            // 
            // tabNhapDiem
            // 
            tabNhapDiem.Controls.Add(dgvDiem);
            tabNhapDiem.Controls.Add(panel1);
            tabNhapDiem.Controls.Add(pnlTrenNhap);
            tabNhapDiem.Location = new Point(4, 29);
            tabNhapDiem.Name = "tabNhapDiem";
            tabNhapDiem.Padding = new Padding(3);
            tabNhapDiem.Size = new Size(792, 417);
            tabNhapDiem.TabIndex = 0;
            tabNhapDiem.Text = "Nhập điểm";
            tabNhapDiem.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnXoa);
            panel1.Controls.Add(btnLuu);
            panel1.Controls.Add(lblThi);
            panel1.Controls.Add(txtThi);
            panel1.Controls.Add(txtQuaTrinh);
            panel1.Controls.Add(lblQuaTrinh);
            panel1.Controls.Add(lblSinhVien);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(3, 356);
            panel1.Name = "panel1";
            panel1.Size = new Size(786, 58);
            panel1.TabIndex = 1;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(669, 17);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 6;
            btnXoa.Text = "Xóa điểm";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(569, 17);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 29);
            btnLuu.TabIndex = 5;
            btnLuu.Text = "Lưu điểm";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // lblThi
            // 
            lblThi.AutoSize = true;
            lblThi.Location = new Point(400, 20);
            lblThi.Name = "lblThi";
            lblThi.Size = new Size(69, 20);
            lblThi.TabIndex = 4;
            lblThi.Text = "Điểm thi:";
            // 
            // txtThi
            // 
            txtThi.Location = new Point(475, 17);
            txtThi.Name = "txtThi";
            txtThi.Size = new Size(70, 27);
            txtThi.TabIndex = 3;
            txtThi.KeyDown += txtThi_KeyDown;
            // 
            // txtQuaTrinh
            // 
            txtQuaTrinh.Location = new Point(310, 17);
            txtQuaTrinh.Name = "txtQuaTrinh";
            txtQuaTrinh.Size = new Size(70, 27);
            txtQuaTrinh.TabIndex = 2;
            txtQuaTrinh.KeyDown += txtQuaTrinh_KeyDown;
            // 
            // lblQuaTrinh
            // 
            lblQuaTrinh.AutoSize = true;
            lblQuaTrinh.Location = new Point(193, 20);
            lblQuaTrinh.Name = "lblQuaTrinh";
            lblQuaTrinh.Size = new Size(111, 20);
            lblQuaTrinh.TabIndex = 1;
            lblQuaTrinh.Text = "Điểm quá trình:";
            // 
            // lblSinhVien
            // 
            lblSinhVien.AutoEllipsis = true;
            lblSinhVien.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSinhVien.Location = new Point(5, 18);
            lblSinhVien.Name = "lblSinhVien";
            lblSinhVien.Size = new Size(221, 23);
            lblSinhVien.TabIndex = 0;
            lblSinhVien.Text = "Chưa chọn sinh viên";
            // 
            // pnlTrenNhap
            // 
            pnlTrenNhap.Controls.Add(cboLopHocPhan);
            pnlTrenNhap.Controls.Add(cboKyHoc);
            pnlTrenNhap.Controls.Add(lblLopHocPhan);
            pnlTrenNhap.Controls.Add(lblKyHoc);
            pnlTrenNhap.Dock = DockStyle.Top;
            pnlTrenNhap.Location = new Point(3, 3);
            pnlTrenNhap.Name = "pnlTrenNhap";
            pnlTrenNhap.Size = new Size(786, 56);
            pnlTrenNhap.TabIndex = 0;
            // 
            // cboLopHocPhan
            // 
            cboLopHocPhan.FormattingEnabled = true;
            cboLopHocPhan.Location = new Point(466, 11);
            cboLopHocPhan.Name = "cboLopHocPhan";
            cboLopHocPhan.Size = new Size(239, 28);
            cboLopHocPhan.TabIndex = 3;
            cboLopHocPhan.SelectedIndexChanged += cboLopHocPhan_SelectedIndexChanged;
            // 
            // cboKyHoc
            // 
            cboKyHoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKyHoc.FormattingEnabled = true;
            cboKyHoc.Location = new Point(79, 11);
            cboKyHoc.Name = "cboKyHoc";
            cboKyHoc.Size = new Size(207, 28);
            cboKyHoc.TabIndex = 2;
            cboKyHoc.SelectedIndexChanged += cboKyHoc_SelectedIndexChanged;
            // 
            // lblLopHocPhan
            // 
            lblLopHocPhan.AutoSize = true;
            lblLopHocPhan.Location = new Point(358, 14);
            lblLopHocPhan.Name = "lblLopHocPhan";
            lblLopHocPhan.Size = new Size(102, 20);
            lblLopHocPhan.TabIndex = 1;
            lblLopHocPhan.Text = "Lớp học phần:";
            // 
            // lblKyHoc
            // 
            lblKyHoc.AutoSize = true;
            lblKyHoc.Location = new Point(5, 14);
            lblKyHoc.Name = "lblKyHoc";
            lblKyHoc.Size = new Size(57, 20);
            lblKyHoc.TabIndex = 0;
            lblKyHoc.Text = "Học kỳ:";
            // 
            // dgvDiem
            // 
            dgvDiem.AllowUserToAddRows = false;
            dgvDiem.AllowUserToDeleteRows = false;
            dgvDiem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDiem.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDiem.Dock = DockStyle.Fill;
            dgvDiem.Location = new Point(3, 59);
            dgvDiem.MultiSelect = false;
            dgvDiem.Name = "dgvDiem";
            dgvDiem.ReadOnly = true;
            dgvDiem.RowHeadersVisible = false;
            dgvDiem.RowHeadersWidth = 51;
            dgvDiem.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDiem.Size = new Size(786, 297);
            dgvDiem.TabIndex = 2;
            dgvDiem.SelectionChanged += dgvDiem_SelectionChanged;
            // 
            // tabBangDiem
            // 
            tabBangDiem.Controls.Add(dgvBangDiem);
            tabBangDiem.Controls.Add(panel3);
            tabBangDiem.Controls.Add(panel2);
            tabBangDiem.Location = new Point(4, 29);
            tabBangDiem.Name = "tabBangDiem";
            tabBangDiem.Padding = new Padding(3);
            tabBangDiem.Size = new Size(792, 417);
            tabBangDiem.TabIndex = 1;
            tabBangDiem.Text = "Bảng điểm và GPA";
            tabBangDiem.UseVisualStyleBackColor = true;
            // 
            // dgvBangDiem
            // 
            dgvBangDiem.AllowUserToAddRows = false;
            dgvBangDiem.AllowUserToDeleteRows = false;
            dgvBangDiem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBangDiem.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBangDiem.Dock = DockStyle.Fill;
            dgvBangDiem.Location = new Point(3, 48);
            dgvBangDiem.MultiSelect = false;
            dgvBangDiem.Name = "dgvBangDiem";
            dgvBangDiem.ReadOnly = true;
            dgvBangDiem.RowHeadersVisible = false;
            dgvBangDiem.RowHeadersWidth = 51;
            dgvBangDiem.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBangDiem.Size = new Size(786, 316);
            dgvBangDiem.TabIndex = 2;
            // 
            // panel3
            // 
            panel3.Controls.Add(lblGpa);
            panel3.Dock = DockStyle.Bottom;
            panel3.Location = new Point(3, 364);
            panel3.Name = "panel3";
            panel3.Size = new Size(786, 50);
            panel3.TabIndex = 1;
            // 
            // lblGpa
            // 
            lblGpa.AutoSize = true;
            lblGpa.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGpa.Location = new Point(33, 12);
            lblGpa.Name = "lblGpa";
            lblGpa.Size = new Size(0, 25);
            lblGpa.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Controls.Add(cboSinhVien);
            panel2.Controls.Add(lblSinhVienGpa);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(786, 45);
            panel2.TabIndex = 0;
            // 
            // cboSinhVien
            // 
            cboSinhVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSinhVien.FormattingEnabled = true;
            cboSinhVien.Location = new Point(123, 10);
            cboSinhVien.Name = "cboSinhVien";
            cboSinhVien.Size = new Size(320, 28);
            cboSinhVien.TabIndex = 1;
            cboSinhVien.SelectedIndexChanged += cboSinhVien_SelectedIndexChanged;
            // 
            // lblSinhVienGpa
            // 
            lblSinhVienGpa.AutoSize = true;
            lblSinhVienGpa.Location = new Point(46, 13);
            lblSinhVienGpa.Name = "lblSinhVienGpa";
            lblSinhVienGpa.Size = new Size(71, 20);
            lblSinhVienGpa.TabIndex = 0;
            lblSinhVienGpa.Text = "Sinh viên:";
            // 
            // FrmNhapDiem
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabMain);
            Name = "FrmNhapDiem";
            Text = "FrmNhapDiem";
            Load += FrmNhapDiem_Load;
            tabMain.ResumeLayout(false);
            tabNhapDiem.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlTrenNhap.ResumeLayout(false);
            pnlTrenNhap.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDiem).EndInit();
            tabBangDiem.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBangDiem).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabMain;
        private TabPage tabNhapDiem;
        private Panel pnlTrenNhap;
        private ComboBox cboLopHocPhan;
        private ComboBox cboKyHoc;
        private Label lblLopHocPhan;
        private Label lblKyHoc;
        private TabPage tabBangDiem;
        private Panel panel1;
        private Label lblQuaTrinh;
        private Label lblSinhVien;
        private Label lblThi;
        private TextBox txtThi;
        private TextBox txtQuaTrinh;
        private Button btnLuu;
        private Button btnXoa;
        private DataGridView dgvDiem;
        private Panel panel2;
        private ComboBox cboSinhVien;
        private Label lblSinhVienGpa;
        private Panel panel3;
        private Label lblGpa;
        private DataGridView dgvBangDiem;
    }
}