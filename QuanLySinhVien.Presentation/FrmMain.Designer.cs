namespace QuanLySinhVien.Presentation;

partial class FrmMain
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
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
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        lblTest = new Label();
        SuspendLayout();
        // 
        // lblTest
        // 
        lblTest.AutoSize = true;
        lblTest.Location = new Point(40, 29);
        lblTest.Name = "lblTest";
        lblTest.Size = new Size(0, 20);
        lblTest.TabIndex = 0;

        // 
        // FrmMain
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(lblTest);
        IsMdiContainer = true;
        Name = "FrmMain";
        Text = "quản lý sinh viên và điểm số";
        WindowState = FormWindowState.Maximized;
        
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTest;
}
