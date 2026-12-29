namespace Covid19.GUI
{
    partial class frmBenhNhan
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources =
                new System.ComponentModel.ComponentResourceManager(typeof(frmBenhNhan));

            lblMaBN = new Label();
            lblTenBN = new Label();
            lblGhiChu = new Label();
            lblTinhTrang = new Label();
            label1 = new Label();

            menuStrip1 = new MenuStrip();
            MenufrmBenhNhan = new ToolStripMenuItem();
            thốngKêCtrlRToolStripMenuItem = new ToolStripMenuItem();
            thoátToolStripMenuItem = new ToolStripMenuItem();

            label2 = new Label();
            lblLayNhiemTu = new Label();
            cboLayNhiemTu = new ComboBox();
            cboTinhTrang = new ComboBox();
            txtTenBN = new TextBox();
            txtMaBN = new TextBox();
            txtGhiChu = new TextBox();
            btnCapNhat = new Button();
            btnThoat = new Button();
            dgvBenhNhan = new DataGridView();

            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBenhNhan).BeginInit();
            SuspendLayout();

            // lblMaBN
            resources.ApplyResources(lblMaBN, "lblMaBN");
            lblMaBN.Name = "lblMaBN";

            // lblTenBN
            resources.ApplyResources(lblTenBN, "lblTenBN");
            lblTenBN.Name = "lblTenBN";

            // lblGhiChu
            resources.ApplyResources(lblGhiChu, "lblGhiChu");
            lblGhiChu.Name = "lblGhiChu";

            // lblTinhTrang
            resources.ApplyResources(lblTinhTrang, "lblTinhTrang");
            lblTinhTrang.Name = "lblTinhTrang";

            // label1
            resources.ApplyResources(label1, "label1");
            label1.Name = "label1";

            // menuStrip1
            menuStrip1.Items.AddRange(new ToolStripItem[] { MenufrmBenhNhan });
            resources.ApplyResources(menuStrip1, "menuStrip1");
            menuStrip1.Name = "menuStrip1";

            // MenufrmBenhNhan
            MenufrmBenhNhan.DropDownItems.AddRange(
                new ToolStripItem[]
                {
                    thốngKêCtrlRToolStripMenuItem,
                    thoátToolStripMenuItem
                });
            MenufrmBenhNhan.Name = "MenufrmBenhNhan";
            MenufrmBenhNhan.Text = "Chức năng";

            // thốngKêCtrlRToolStripMenuItem
            thốngKêCtrlRToolStripMenuItem.Name = "thốngKêCtrlRToolStripMenuItem";
            thốngKêCtrlRToolStripMenuItem.Text = "Thống kê";
            thốngKêCtrlRToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.R;

            // thoátToolStripMenuItem
            thoátToolStripMenuItem.Name = "thoátToolStripMenuItem";
            thoátToolStripMenuItem.Text = "Thoát";

            // label2
            resources.ApplyResources(label2, "label2");
            label2.ForeColor = Color.Red;
            label2.Name = "label2";

            // lblLayNhiemTu
            resources.ApplyResources(lblLayNhiemTu, "lblLayNhiemTu");
            lblLayNhiemTu.Name = "lblLayNhiemTu";

            // cboLayNhiemTu
            cboLayNhiemTu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLayNhiemTu.FormattingEnabled = true;
            resources.ApplyResources(cboLayNhiemTu, "cboLayNhiemTu");
            cboLayNhiemTu.Name = "cboLayNhiemTu";

            // cboTinhTrang
            cboTinhTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTinhTrang.FormattingEnabled = true;
            resources.ApplyResources(cboTinhTrang, "cboTinhTrang");
            cboTinhTrang.Name = "cboTinhTrang";

            // txtTenBN
            resources.ApplyResources(txtTenBN, "txtTenBN");
            txtTenBN.Name = "txtTenBN";

            // txtMaBN
            resources.ApplyResources(txtMaBN, "txtMaBN");
            txtMaBN.Name = "txtMaBN";

            // txtGhiChu
            resources.ApplyResources(txtGhiChu, "txtGhiChu");
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";

            // btnCapNhat
            btnCapNhat.BackColor = Color.MediumSeaGreen;
            resources.ApplyResources(btnCapNhat, "btnCapNhat");
            btnCapNhat.ForeColor = SystemColors.Control;
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.UseVisualStyleBackColor = false;
            btnCapNhat.Click += btnCapNhat_Click;

            // btnThoat
            btnThoat.BackColor = Color.IndianRed;
            resources.ApplyResources(btnThoat, "btnThoat");
            btnThoat.ForeColor = SystemColors.ButtonHighlight;
            btnThoat.Name = "btnThoat";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;

            // dgvBenhNhan
            dgvBenhNhan.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            resources.ApplyResources(dgvBenhNhan, "dgvBenhNhan");
            dgvBenhNhan.Name = "dgvBenhNhan";

            // frmBenhNhan
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;

            Controls.Add(dgvBenhNhan);
            Controls.Add(btnThoat);
            Controls.Add(btnCapNhat);
            Controls.Add(txtGhiChu);
            Controls.Add(txtMaBN);
            Controls.Add(txtTenBN);
            Controls.Add(cboTinhTrang);
            Controls.Add(cboLayNhiemTu);
            Controls.Add(lblLayNhiemTu);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblTinhTrang);
            Controls.Add(lblGhiChu);
            Controls.Add(lblTenBN);
            Controls.Add(lblMaBN);
            Controls.Add(menuStrip1);

            MainMenuStrip = menuStrip1;
            Name = "frmBenhNhan";

            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBenhNhan).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMaBN;
        private Label lblTenBN;
        private Label lblGhiChu;
        private Label lblTinhTrang;
        private Label label1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem MenufrmBenhNhan;
        private ToolStripMenuItem thốngKêCtrlRToolStripMenuItem;
        private ToolStripMenuItem thoátToolStripMenuItem;
        private Label label2;
        private Label lblLayNhiemTu;
        private ComboBox cboLayNhiemTu;
        private ComboBox cboTinhTrang;
        private TextBox txtTenBN;
        private TextBox txtMaBN;
        private TextBox txtGhiChu;
        private Button btnCapNhat;
        private Button btnThoat;
        private DataGridView dgvBenhNhan;
    }
}