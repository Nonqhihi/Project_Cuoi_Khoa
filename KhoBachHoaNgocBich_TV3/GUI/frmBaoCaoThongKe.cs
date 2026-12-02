using System;
using System.Data;
using System.Windows.Forms;
using KhoBachHoaNgocBich_TV3.BUS;

namespace KhoBachHoaNgocBich_TV3.GUI
{
    public partial class frmBaoCaoThongKe : Form
    {
        private ThongKeBUS bus = new ThongKeBUS();

        public frmBaoCaoThongKe()
        {
            InitializeComponent();
        }

        private void frmBaoCaoThongKe_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Now.AddDays(-30);
            dtpDenNgay.Value = DateTime.Now;
            btnTonKho_Click(null, null);
        }

        private void btnTonKho_Click(object sender, EventArgs e)
        {
            DataTable dt = bus.GetTonKho();
            dgvBaoCao.DataSource = dt;

            decimal tongGiaTri = 0;
            foreach (DataRow row in dt.Rows)
                tongGiaTri += Convert.ToDecimal(row["GiaTriTon"]);

            lblThongTinTong.Text = $"Tổng số mặt hàng: {dt.Rows.Count} | Tổng giá trị tồn kho: {tongGiaTri:N0} VNĐ";
        }

        private void btnSapHet_Click(object sender, EventArgs e)
        {
            DataTable dt = bus.GetHangSapHet();
            dgvBaoCao.DataSource = dt;
            lblThongTinTong.Text = $"CẢNH BÁO: Có {dt.Rows.Count} mặt hàng đang dưới mức tồn tối thiểu cần nhập thêm!";
        }

        private void btnDoanhThu_Click(object sender, EventArgs e)
        {
            DataTable dt = bus.GetDoanhThuXuat(dtpTuNgay.Value, dtpDenNgay.Value);
            dgvBaoCao.DataSource = dt;

            decimal tongXuat = 0;
            foreach (DataRow row in dt.Rows)
                tongXuat += Convert.ToDecimal(row["TongGiaTriXuat"]);

            lblThongTinTong.Text = $"Tổng giá trị xuất kho ({dtpTuNgay.Value:dd/MM/yyyy} - {dtpDenNgay.Value:dd/MM/yyyy}): {tongXuat:N0} VNĐ";
        }
    }
}
