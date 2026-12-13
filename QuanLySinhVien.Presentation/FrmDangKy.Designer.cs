namespace QuanLySinhVien.Presentation
{
    partial class FrmDangKy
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
            cboKyHoc = new ComboBox();
            SuspendLayout();
            // 
            // cboKyHoc
            // 
            cboKyHoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKyHoc.FormattingEnabled = true;
            cboKyHoc.Name = "cboKyHoc";
            cboKyHoc.Size = new Size(240, 28);
            // 
            // FrmDangKy
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Name = "FrmDangKy";
            Text = "FrmDangKy";

            ResumeLayout(false);
        }

        #endregion
        private ComboBox cboKyHoc;
    }
}