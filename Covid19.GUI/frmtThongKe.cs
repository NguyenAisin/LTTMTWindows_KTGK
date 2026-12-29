using Covid19.BLL;
using Microsoft.Reporting.WinForms;

namespace Covid19.GUI;

public partial class frmThongKe : Form
{
    private readonly BenhNhanBLL benhNhanBLL = new();
    public frmThongKe()
    {
        InitializeComponent();

        Text = "Thống kê";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(580, 390);

        var grpThongKe = new GroupBox
        {
            Text = "Thống kê theo tình trạng",
            Location = new Point(110, 15),
            Size = new Size(360, 82)
        };

        var lblTinhTrang = new Label
        {
            Text = "Tình Trạng",
            Location = new Point(35, 27),
            AutoSize = true
        };

        cboTinhTrang.Name = "cboTinhTrang";
        cboTinhTrang.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTinhTrang.Location = new Point(125, 24);
        cboTinhTrang.Size = new Size(200, 23);
        cboTinhTrang.DisplayMember = "TenTT";
        cboTinhTrang.ValueMember = "MaTT";

        btnTimKiem.Name = "btnTimKiem";
        btnTimKiem.Text = "Tìm kiếm";
        btnTimKiem.Location = new Point(240, 55);
        btnTimKiem.Size = new Size(85, 25);
        btnTimKiem.Click += btnTimKiem_Click;

        grpThongKe.Controls.Add(lblTinhTrang);
        grpThongKe.Controls.Add(cboTinhTrang);
        grpThongKe.Controls.Add(btnTimKiem);

        reportViewer1.Name = "reportViewer1";
        reportViewer1.Location = new Point(15, 110);
        reportViewer1.Size = new Size(550, 265);
        reportViewer1.Anchor =
            AnchorStyles.Top | AnchorStyles.Bottom |
            AnchorStyles.Left | AnchorStyles.Right;

        Controls.Add(grpThongKe);
        Controls.Add(reportViewer1);

        Load += frmThongKe_Load;
    }

    private void frmThongKe_Load(object? sender, EventArgs e)
    {
        cboTinhTrang.DataSource = benhNhanBLL.GetTinhTrangAll();
    }
    private void cboTinhTrang_SelectedIndexChanged(object? sender, EventArgs e)
    {
    }
    private void btnTimKiem_Click(object? sender, EventArgs e)
    {
        // Phần nạp RDLC sẽ được nối ở bước kế tiếp.
    }
}