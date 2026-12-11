using System;
using System.Windows.Forms;

namespace KhoBachHoaNgocBich_TV2.GUI
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void btnNhaCungCap_Click(object sender, EventArgs e)
        {
            using (var f = new frmNhaCungCap())
                f.ShowDialog();
        }

        private void btnLapPhieuNhap_Click(object sender, EventArgs e)
        {
            using (var f = new frmLapPhieuNhap())
                f.ShowDialog();
        }

        private void btnLichSuNhap_Click(object sender, EventArgs e)
        {
            using (var f = new frmLichSuNhap())
                f.ShowDialog();
        }
    }
}
