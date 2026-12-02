using System;
using System.Windows.Forms;

namespace KhoBachHoaNgocBich_TV3.GUI
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void btnLapPhieuXuat_Click(object sender, EventArgs e)
        {
            using (var f = new frmLapPhieuXuat())
                f.ShowDialog();
        }

        private void btnLichSuXuat_Click(object sender, EventArgs e)
        {
            using (var f = new frmLichSuXuat())
                f.ShowDialog();
        }

        private void btnBaoCaoThongKe_Click(object sender, EventArgs e)
        {
            using (var f = new frmBaoCaoThongKe())
                f.ShowDialog();
        }
    }
}
