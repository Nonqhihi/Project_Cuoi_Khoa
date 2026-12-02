using System;
using System.Windows.Forms;
using KhoBachHoaNgocBich_TV3.BUS;

namespace KhoBachHoaNgocBich_TV3.GUI
{
    public partial class frmLichSuXuat : Form
    {
        private PhieuXuatBUS bus = new PhieuXuatBUS();

        public frmLichSuXuat()
        {
            InitializeComponent();
        }

        private void frmLichSuXuat_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Now.AddDays(-30);
            dtpDenNgay.Value = DateTime.Now;
            LoadLichSu();
        }

        private void LoadLichSu()
        {
            dgvPhieuXuat.DataSource = bus.GetLichSuXuat(dtpTuNgay.Value, dtpDenNgay.Value);
            dgvChiTietXuat.DataSource = null;
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            LoadLichSu();
        }

        private void dgvPhieuXuat_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int maPX = Convert.ToInt32(dgvPhieuXuat.Rows[e.RowIndex].Cells["MaPX"].Value);
            dgvChiTietXuat.DataSource = bus.GetChiTietXuat(maPX);
        }
    }
}
