using Covid19.BLL;

namespace Covid19.GUI;

public partial class frmBenhNhan : Form
{
    private readonly BenhNhanBLL benhNhanBLL = new();

    public frmBenhNhan()
    {
        InitializeComponent();

        Load += frmBenhNhan_Load;
        dgvBenhNhan.CellClick += dgvBenhNhan_CellClick;

        // Menu Chức năng
        MenufrmBenhNhan.Text = "Chức năng";

        MenufrmBenhNhan.DropDownItems.Clear();

        thốngKêCtrlRToolStripMenuItem.Text = "Thống kê";
        thốngKêCtrlRToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.R;

        thoátToolStripMenuItem.Text = "Thoát";

        MenufrmBenhNhan.DropDownItems.AddRange(
            new ToolStripItem[]
            {
        thốngKêCtrlRToolStripMenuItem,
        thoátToolStripMenuItem
            });

        thốngKêCtrlRToolStripMenuItem.Click += thốngKêCtrlRToolStripMenuItem_Click;
        thoátToolStripMenuItem.Click += thoátToolStripMenuItem_Click;

    }
    private void thoátToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private void frmBenhNhan_Load(object? sender, EventArgs e)
    {
        cboTinhTrang.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTinhTrang.DataSource = benhNhanBLL.GetTinhTrangAll();
        cboTinhTrang.DisplayMember = "TenTT";
        cboTinhTrang.ValueMember = "MaTT";

        cboLayNhiemTu.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLayNhiemTu.DataSource = benhNhanBLL.GetNguonLayAll();
        cboLayNhiemTu.DisplayMember = "TenHienThi";
        cboLayNhiemTu.ValueMember = "MaBN";

        NapDanhSach();
        DatMacDinh();
    }

    private void NapDanhSach()
    {
        dgvBenhNhan.AutoGenerateColumns = true;
        dgvBenhNhan.DataSource = null;
        dgvBenhNhan.DataSource = benhNhanBLL.GetAll();

        dgvBenhNhan.Columns[nameof(BenhNhanView.MaBN)].HeaderText = "Mã BN";
        dgvBenhNhan.Columns[nameof(BenhNhanView.TenBN)].HeaderText = "Tên BN";
        dgvBenhNhan.Columns[nameof(BenhNhanView.TinhTrang)].HeaderText = "Tình Trạng";
        dgvBenhNhan.Columns[nameof(BenhNhanView.F)].HeaderText = "F";

        dgvBenhNhan.Columns[nameof(BenhNhanView.MaTT)].Visible = false;
        dgvBenhNhan.Columns[nameof(BenhNhanView.GhiChu)].Visible = false;
        dgvBenhNhan.Columns[nameof(BenhNhanView.BNTXG)].Visible = false;
    }

    private void dgvBenhNhan_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        if (dgvBenhNhan.Rows[e.RowIndex].DataBoundItem is not BenhNhanView bn)
            return;

        txtMaBN.Text = bn.MaBN;
        txtTenBN.Text = bn.TenBN;
        txtGhiChu.Text = bn.GhiChu ?? "";

        cboTinhTrang.SelectedValue = bn.MaTT;
        cboLayNhiemTu.SelectedIndex = 0;

        if (!string.IsNullOrWhiteSpace(bn.BNTXG))
        {
            for (int i = 0; i < cboLayNhiemTu.Items.Count; i++)
            {
                if (cboLayNhiemTu.Items[i] is NguonLayView item &&
                    item.MaBN == bn.BNTXG)
                {
                    cboLayNhiemTu.SelectedIndex = i;
                    break;
                }
            }
        }
    }

    private void btnCapNhat_Click(object? sender, EventArgs e)
    {
        if (cboTinhTrang.SelectedValue == null)
            return;

        int maTT = Convert.ToInt32(cboTinhTrang.SelectedValue);

        string? bntxg = cboLayNhiemTu.SelectedValue == null
            ? null
            : Convert.ToString(cboLayNhiemTu.SelectedValue);

        KetQuaCapNhat ketQua = benhNhanBLL.CapNhat(
            txtMaBN.Text,
            txtTenBN.Text,
            maTT,
            txtGhiChu.Text,
            bntxg);

        if (ketQua == KetQuaCapNhat.ThieuThongTin)
        {
            MessageBox.Show("Vui lòng nhập đầy đủ thông tin bệnh nhân!");
            return;
        }

        if (ketQua == KetQuaCapNhat.SaiMaBN)
        {
            MessageBox.Show("Mã bệnh nhân phải có 6 kí tự!");
            return;
        }

        MessageBox.Show("Cập nhật dữ liệu thành công!");

        NapDanhSach();
        DatMacDinh();
    }

    private void DatMacDinh()
    {
        txtMaBN.Clear();
        txtTenBN.Clear();
        txtGhiChu.Clear();

        if (cboTinhTrang.Items.Count > 0)
            cboTinhTrang.SelectedIndex = 0;

        if (cboLayNhiemTu.Items.Count > 0)
            cboLayNhiemTu.SelectedIndex = 0;
    }

    private void btnThoat_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private void thốngKêCtrlRToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        using var form = new frmThongKe();
        form.ShowDialog(this);
    }
}


