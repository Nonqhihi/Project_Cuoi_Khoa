using System;
using System.Windows.Forms;
using KhoBachHoaNgocBich_TV2.BUS;

namespace KhoBachHoaNgocBich_TV2.GUI
{
    public partial class frmLichSuNhap : Form
    {
        private PhieuNhapBUS bus = new PhieuNhapBUS();

        public frmLichSuNhap()
        {
            InitializeComponent();
        }

        private void frmLichSuNhap_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Now.AddDays(-30);
            dtpDenNgay.Value = DateTime.Now;
            LoadLichSu();
        }

        private void LoadLichSu()
        {
            dgvPhieuNhap.DataSource = bus.GetLichSuNhap(dtpTuNgay.Value, dtpDenNgay.Value);
            dgvChiTietNhap.DataSource = null;
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            LoadLichSu();
        }

        private void dgvPhieuNhap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int maPN = Convert.ToInt32(dgvPhieuNhap.Rows[e.RowIndex].Cells["MaPN"].Value);
            dgvChiTietNhap.DataSource = bus.GetChiTietNhap(maPN);
        }
    }
}
