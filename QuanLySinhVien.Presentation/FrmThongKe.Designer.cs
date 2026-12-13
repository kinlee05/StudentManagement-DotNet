namespace QuanLySinhVien.Presentation
{
    partial class FrmThongKe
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
            tabThongKe = new TabControl();
            tabGpaLop = new TabPage();
            splGpaLop = new SplitContainer();
            dgvGpaLop = new DataGridView();
            pnlChartGpaLop = new Panel();
            tabPhoDiem = new TabPage();
            pnlTrenPho = new Panel();
            cboKyPho = new ComboBox();
            lblKyPho = new Label();
            splPhoDiem = new SplitContainer();
            dgvPhoDiem = new DataGridView();
            pnlChartPho = new Panel();
            tabXepLoai = new TabPage();
            lblXepLoaiGhiChu = new Label();
            splXepLoai = new SplitContainer();
            dgvXepLoai = new DataGridView();
            pnlChartXepLoai = new Panel();
            tabTop = new TabPage();
            dgvTop = new DataGridView();
            pnlTrenTop = new Panel();
            nudTop = new NumericUpDown();
            lblSoLuong = new Label();
            cboLopTop = new ComboBox();
            lblLopTop = new Label();
            tabThongKe.SuspendLayout();
            tabGpaLop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splGpaLop).BeginInit();
            splGpaLop.Panel1.SuspendLayout();
            splGpaLop.Panel2.SuspendLayout();
            splGpaLop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGpaLop).BeginInit();
            tabPhoDiem.SuspendLayout();
            pnlTrenPho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splPhoDiem).BeginInit();
            splPhoDiem.Panel1.SuspendLayout();
            splPhoDiem.Panel2.SuspendLayout();
            splPhoDiem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhoDiem).BeginInit();
            tabXepLoai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splXepLoai).BeginInit();
            splXepLoai.Panel1.SuspendLayout();
            splXepLoai.Panel2.SuspendLayout();
            splXepLoai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvXepLoai).BeginInit();
            tabTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTop).BeginInit();
            pnlTrenTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudTop).BeginInit();
            SuspendLayout();
            // 
            // tabThongKe
            // 
            tabThongKe.Controls.Add(tabGpaLop);
            tabThongKe.Controls.Add(tabPhoDiem);
            tabThongKe.Controls.Add(tabXepLoai);
            tabThongKe.Controls.Add(tabTop);
            tabThongKe.Dock = DockStyle.Fill;
            tabThongKe.Location = new Point(0, 0);
            tabThongKe.Name = "tabThongKe";
            tabThongKe.SelectedIndex = 0;
            tabThongKe.Size = new Size(800, 450);
            tabThongKe.TabIndex = 0;
            tabThongKe.SelectedIndexChanged += tabThongKe_SelectedIndexChanged;
            // 
            // tabGpaLop
            // 
            tabGpaLop.Controls.Add(splGpaLop);
            tabGpaLop.Location = new Point(4, 29);
            tabGpaLop.Name = "tabGpaLop";
            tabGpaLop.Padding = new Padding(3);
            tabGpaLop.Size = new Size(792, 417);
            tabGpaLop.TabIndex = 0;
            tabGpaLop.Text = "\tGPA theo lớp";
            tabGpaLop.UseVisualStyleBackColor = true;
            // 
            // splGpaLop
            // 
            splGpaLop.Dock = DockStyle.Fill;
            splGpaLop.Location = new Point(3, 3);
            splGpaLop.Name = "splGpaLop";
            // 
            // splGpaLop.Panel1
            // 
            splGpaLop.Panel1.Controls.Add(dgvGpaLop);
            // 
            // splGpaLop.Panel2
            // 
            splGpaLop.Panel2.Controls.Add(pnlChartGpaLop);
            splGpaLop.Size = new Size(786, 411);
            splGpaLop.SplitterDistance = 560;
            splGpaLop.TabIndex = 0;
            // 
            // dgvGpaLop
            // 
            dgvGpaLop.AllowUserToAddRows = false;
            dgvGpaLop.AllowUserToDeleteRows = false;
            dgvGpaLop.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGpaLop.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGpaLop.Dock = DockStyle.Fill;
            dgvGpaLop.Location = new Point(0, 0);
            dgvGpaLop.MultiSelect = false;
            dgvGpaLop.Name = "dgvGpaLop";
            dgvGpaLop.ReadOnly = true;
            dgvGpaLop.RowHeadersVisible = false;
            dgvGpaLop.RowHeadersWidth = 51;
            dgvGpaLop.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGpaLop.Size = new Size(560, 411);
            dgvGpaLop.TabIndex = 0;
            // 
            // pnlChartGpaLop
            // 
            pnlChartGpaLop.BackColor = Color.White;
            pnlChartGpaLop.Dock = DockStyle.Fill;
            pnlChartGpaLop.Location = new Point(0, 0);
            pnlChartGpaLop.Name = "pnlChartGpaLop";
            pnlChartGpaLop.Size = new Size(222, 411);
            pnlChartGpaLop.TabIndex = 0;
            pnlChartGpaLop.Paint += pnlChartGpaLop_Paint;
            // 
            // tabPhoDiem
            // 
            tabPhoDiem.Controls.Add(splPhoDiem);
            tabPhoDiem.Controls.Add(pnlTrenPho);
            tabPhoDiem.Location = new Point(4, 29);
            tabPhoDiem.Name = "tabPhoDiem";
            tabPhoDiem.Padding = new Padding(3);
            tabPhoDiem.Size = new Size(792, 417);
            tabPhoDiem.TabIndex = 1;
            tabPhoDiem.Text = "Phổ điểm";
            tabPhoDiem.UseVisualStyleBackColor = true;
            // 
            // pnlTrenPho
            // 
            pnlTrenPho.Controls.Add(cboKyPho);
            pnlTrenPho.Controls.Add(lblKyPho);
            pnlTrenPho.Dock = DockStyle.Top;
            pnlTrenPho.Location = new Point(3, 3);
            pnlTrenPho.Name = "pnlTrenPho";
            pnlTrenPho.Size = new Size(786, 45);
            pnlTrenPho.TabIndex = 0;
            // 
            // cboKyPho
            // 
            cboKyPho.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKyPho.FormattingEnabled = true;
            cboKyPho.Location = new Point(91, 8);
            cboKyPho.Name = "cboKyPho";
            cboKyPho.Size = new Size(260, 28);
            cboKyPho.TabIndex = 1;
            cboKyPho.SelectedIndexChanged += cboKyPho_SelectedIndexChanged;
            // 
            // lblKyPho
            // 
            lblKyPho.AutoSize = true;
            lblKyPho.Location = new Point(28, 11);
            lblKyPho.Name = "lblKyPho";
            lblKyPho.Size = new Size(57, 20);
            lblKyPho.TabIndex = 0;
            lblKyPho.Text = "Học kỳ:";
            // 
            // splPhoDiem
            // 
            splPhoDiem.Dock = DockStyle.Fill;
            splPhoDiem.Location = new Point(3, 3);
            splPhoDiem.Name = "splPhoDiem";
            // 
            // splPhoDiem.Panel1
            // 
            splPhoDiem.Panel1.Controls.Add(dgvPhoDiem);
            // 
            // splPhoDiem.Panel2
            // 
            splPhoDiem.Panel2.Controls.Add(pnlChartPho);
            splPhoDiem.Size = new Size(786, 411);
            splPhoDiem.SplitterDistance = 480;
            splPhoDiem.TabIndex = 1;
            // 
            // dgvPhoDiem
            // 
            dgvPhoDiem.AllowUserToAddRows = false;
            dgvPhoDiem.AllowUserToDeleteRows = false;
            dgvPhoDiem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhoDiem.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPhoDiem.Dock = DockStyle.Fill;
            dgvPhoDiem.Location = new Point(0, 0);
            dgvPhoDiem.MultiSelect = false;
            dgvPhoDiem.Name = "dgvPhoDiem";
            dgvPhoDiem.ReadOnly = true;
            dgvPhoDiem.RowHeadersVisible = false;
            dgvPhoDiem.RowHeadersWidth = 51;
            dgvPhoDiem.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhoDiem.Size = new Size(480, 411);
            dgvPhoDiem.TabIndex = 0;
            dgvPhoDiem.CellContentClick += dgvPhoDiem_CellContentClick;
            // 
            // pnlChartPho
            // 
            pnlChartPho.BackColor = Color.White;
            pnlChartPho.Dock = DockStyle.Fill;
            pnlChartPho.Location = new Point(0, 0);
            pnlChartPho.Name = "pnlChartPho";
            pnlChartPho.Size = new Size(302, 411);
            pnlChartPho.TabIndex = 0;
            pnlChartPho.Paint += pnlChartPho_Paint;
            // 
            // tabXepLoai
            // 
            tabXepLoai.Controls.Add(lblXepLoaiGhiChu);
            tabXepLoai.Controls.Add(splXepLoai);
            tabXepLoai.Location = new Point(4, 29);
            tabXepLoai.Name = "tabXepLoai";
            tabXepLoai.Padding = new Padding(3);
            tabXepLoai.Size = new Size(792, 417);
            tabXepLoai.TabIndex = 2;
            tabXepLoai.Text = "Tỉ lệ xếp loại";
            tabXepLoai.UseVisualStyleBackColor = true;
            // 
            // lblXepLoaiGhiChu
            // 
            lblXepLoaiGhiChu.Dock = DockStyle.Bottom;
            lblXepLoaiGhiChu.Location = new Point(3, 382);
            lblXepLoaiGhiChu.Name = "lblXepLoaiGhiChu";
            lblXepLoaiGhiChu.Size = new Size(786, 32);
            lblXepLoaiGhiChu.TabIndex = 0;
            lblXepLoaiGhiChu.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // splXepLoai
            // 
            splXepLoai.Dock = DockStyle.Fill;
            splXepLoai.Location = new Point(3, 3);
            splXepLoai.Name = "splXepLoai";
            // 
            // splXepLoai.Panel1
            // 
            splXepLoai.Panel1.Controls.Add(dgvXepLoai);
            // 
            // splXepLoai.Panel2
            // 
            splXepLoai.Panel2.Controls.Add(pnlChartXepLoai);
            splXepLoai.Size = new Size(786, 411);
            splXepLoai.SplitterDistance = 420;
            splXepLoai.TabIndex = 1;
            // 
            // dgvXepLoai
            // 
            dgvXepLoai.AllowUserToAddRows = false;
            dgvXepLoai.AllowUserToDeleteRows = false;
            dgvXepLoai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvXepLoai.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvXepLoai.Dock = DockStyle.Fill;
            dgvXepLoai.Location = new Point(0, 0);
            dgvXepLoai.MultiSelect = false;
            dgvXepLoai.Name = "dgvXepLoai";
            dgvXepLoai.ReadOnly = true;
            dgvXepLoai.RowHeadersVisible = false;
            dgvXepLoai.RowHeadersWidth = 51;
            dgvXepLoai.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvXepLoai.Size = new Size(420, 411);
            dgvXepLoai.TabIndex = 0;
            // 
            // pnlChartXepLoai
            // 
            pnlChartXepLoai.BackColor = Color.White;
            pnlChartXepLoai.Dock = DockStyle.Fill;
            pnlChartXepLoai.Location = new Point(0, 0);
            pnlChartXepLoai.Name = "pnlChartXepLoai";
            pnlChartXepLoai.Size = new Size(362, 411);
            pnlChartXepLoai.TabIndex = 0;
            pnlChartXepLoai.Paint += pnlChartXepLoai_Paint;
            // 
            // tabTop
            // 
            tabTop.Controls.Add(dgvTop);
            tabTop.Controls.Add(pnlTrenTop);
            tabTop.Location = new Point(4, 29);
            tabTop.Name = "tabTop";
            tabTop.Padding = new Padding(3);
            tabTop.Size = new Size(792, 417);
            tabTop.TabIndex = 3;
            tabTop.Text = "Top sinh viên";
            tabTop.UseVisualStyleBackColor = true;
            // 
            // dgvTop
            // 
            dgvTop.AllowUserToAddRows = false;
            dgvTop.AllowUserToDeleteRows = false;
            dgvTop.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTop.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTop.Dock = DockStyle.Fill;
            dgvTop.Location = new Point(3, 48);
            dgvTop.MultiSelect = false;
            dgvTop.Name = "dgvTop";
            dgvTop.ReadOnly = true;
            dgvTop.RowHeadersVisible = false;
            dgvTop.RowHeadersWidth = 51;
            dgvTop.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTop.Size = new Size(786, 366);
            dgvTop.TabIndex = 1;
            // 
            // pnlTrenTop
            // 
            pnlTrenTop.Controls.Add(nudTop);
            pnlTrenTop.Controls.Add(lblSoLuong);
            pnlTrenTop.Controls.Add(cboLopTop);
            pnlTrenTop.Controls.Add(lblLopTop);
            pnlTrenTop.Dock = DockStyle.Top;
            pnlTrenTop.Location = new Point(3, 3);
            pnlTrenTop.Name = "pnlTrenTop";
            pnlTrenTop.Size = new Size(786, 45);
            pnlTrenTop.TabIndex = 0;
            // 
            // nudTop
            // 
            nudTop.Location = new Point(481, 10);
            nudTop.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            nudTop.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudTop.Name = "nudTop";
            nudTop.Size = new Size(60, 27);
            nudTop.TabIndex = 3;
            nudTop.Value = new decimal(new int[] { 5, 0, 0, 0 });
            nudTop.ValueChanged += nudTop_ValueChanged;
            // 
            // lblSoLuong
            // 
            lblSoLuong.AutoSize = true;
            lblSoLuong.Location = new Point(384, 13);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(91, 20);
            lblSoLuong.TabIndex = 2;
            lblSoLuong.Text = "Hiển thị top:";
            // 
            // cboLopTop
            // 
            cboLopTop.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLopTop.FormattingEnabled = true;
            cboLopTop.Location = new Point(58, 10);
            cboLopTop.Name = "cboLopTop";
            cboLopTop.Size = new Size(260, 28);
            cboLopTop.TabIndex = 1;
            cboLopTop.SelectedIndexChanged += cboLopTop_SelectedIndexChanged;
            // 
            // lblLopTop
            // 
            lblLopTop.AutoSize = true;
            lblLopTop.Location = new Point(15, 13);
            lblLopTop.Name = "lblLopTop";
            lblLopTop.Size = new Size(37, 20);
            lblLopTop.TabIndex = 0;
            lblLopTop.Text = "Lớp:";
            // 
            // FrmThongKe
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabThongKe);
            Name = "FrmThongKe";
            Text = "Thống kê";
            Load += FrmThongKe_Load;
            tabThongKe.ResumeLayout(false);
            tabGpaLop.ResumeLayout(false);
            splGpaLop.Panel1.ResumeLayout(false);
            splGpaLop.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splGpaLop).EndInit();
            splGpaLop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvGpaLop).EndInit();
            tabPhoDiem.ResumeLayout(false);
            pnlTrenPho.ResumeLayout(false);
            pnlTrenPho.PerformLayout();
            splPhoDiem.Panel1.ResumeLayout(false);
            splPhoDiem.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splPhoDiem).EndInit();
            splPhoDiem.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPhoDiem).EndInit();
            tabXepLoai.ResumeLayout(false);
            splXepLoai.Panel1.ResumeLayout(false);
            splXepLoai.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splXepLoai).EndInit();
            splXepLoai.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvXepLoai).EndInit();
            tabTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTop).EndInit();
            pnlTrenTop.ResumeLayout(false);
            pnlTrenTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudTop).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabThongKe;
        private TabPage tabGpaLop;
        private TabPage tabPhoDiem;
        private TabPage tabXepLoai;
        private TabPage tabTop;
        private SplitContainer splGpaLop;
        private DataGridView dgvGpaLop;
        private Panel pnlChartGpaLop;
        private Panel pnlTrenPho;
        private Label lblKyPho;
        private ComboBox cboKyPho;
        private SplitContainer splPhoDiem;
        private DataGridView dgvPhoDiem;
        private Panel pnlChartPho;
        private Label lblXepLoaiGhiChu;
        private SplitContainer splXepLoai;
        private DataGridView dgvXepLoai;
        private Panel pnlChartXepLoai;
        private Panel pnlTrenTop;
        private Label lblLopTop;
        private ComboBox cboLopTop;
        private Label lblSoLuong;
        private NumericUpDown nudTop;
        private DataGridView dgvTop;
    }
}