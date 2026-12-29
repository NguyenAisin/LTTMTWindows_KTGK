namespace Covid19.GUI
{
    partial class frmThongKe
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
            grpThongKe = new GroupBox();
            btnTimKiem = new Button();
            cboTinhTrang = new ComboBox();
            lblTinhTrang = new Label();
            reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            grpThongKe.SuspendLayout();
            SuspendLayout();
            // 
            // grpThongKe
            // 
            grpThongKe.Controls.Add(btnTimKiem);
            grpThongKe.Controls.Add(cboTinhTrang);
            grpThongKe.Controls.Add(lblTinhTrang);
            grpThongKe.Location = new Point(12, 12);
            grpThongKe.Name = "grpThongKe";
            grpThongKe.Size = new Size(543, 173);
            grpThongKe.TabIndex = 0;
            grpThongKe.TabStop = false;
            grpThongKe.Text = "Thống kê theo tình trạng";
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(163, 86);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(75, 23);
            btnTimKiem.TabIndex = 1;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            // 
            // cboTinhTrang
            // 
            cboTinhTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTinhTrang.FormattingEnabled = true;
            cboTinhTrang.Location = new Point(163, 47);
            cboTinhTrang.Name = "cboTinhTrang";
            cboTinhTrang.Size = new Size(121, 23);
            cboTinhTrang.TabIndex = 2;
            cboTinhTrang.SelectedIndexChanged += cboTinhTrang_SelectedIndexChanged;
            // 
            // lblTinhTrang
            // 
            lblTinhTrang.AutoSize = true;
            lblTinhTrang.Location = new Point(93, 47);
            lblTinhTrang.Name = "lblTinhTrang";
            lblTinhTrang.Size = new Size(64, 15);
            lblTinhTrang.TabIndex = 1;
            lblTinhTrang.Text = "Tình Trạng";
            // 
            // reportViewer1
            // 
            reportViewer1.Location = new Point(0, 0);
            reportViewer1.Name = "ReportViewer";
            reportViewer1.ServerReport.BearerToken = null;
            reportViewer1.Size = new Size(396, 246);
            reportViewer1.TabIndex = 0;
            // 
            // frmThongKe
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(grpThongKe);
            Name = "frmThongKe";
            Text = "Thống Kê";
            grpThongKe.ResumeLayout(false);
            grpThongKe.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpThongKe;
        private Label lblTinhTrang;
        private Button btnTimKiem;
        private ComboBox cboTinhTrang;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
    }
}