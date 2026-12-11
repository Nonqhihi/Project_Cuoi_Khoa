using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using KhoBachHoaNgocBich_TV2.BUS;
using KhoBachHoaNgocBich_TV2.DTO;

namespace KhoBachHoaNgocBich_TV2.GUI
{
    public partial class frmLapPhieuNhap : Form
    {
        private PhieuNhapBUS busPN = new PhieuNhapBUS();
        private NhaCungCapBUS busNCC = new NhaCungCapBUS();
        private PhieuNhapDTO phieuHienTai = new PhieuNhapDTO();

        public frmLapPhieuNhap()
        {
            InitializeComponent();
        }

        private void frmLapPhieuNhap_Load(object sender, EventArgs e)
        {
            LoadDuLieu();
        }

        private void LoadDuLieu()
        {
            cboNCC.DisplayMember = "TenNCC";
            cboNCC.ValueMember = "MaNCC";
            cboNCC.DataSource = busNCC.GetTatCa();

            cboSanPham.SelectedIndexChanged -= cboSanPham_SelectedIndexChanged;
            cboSanPham.DisplayMember = "TenSP";
            cboSanPham.ValueMember = "MaSP";
            cboSanPham.DataSource = busPN.GetSanPham();
            cboSanPham.SelectedIndexChanged += cboSanPham_SelectedIndexChanged;

            CapNhatGiaMacDinh();
        }

        private void cboSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatGiaMacDinh();
        }

        private void CapNhatGiaMacDinh()
        {
            if (cboSanPham.SelectedItem is DataRowView row)
            {
                txtDonGiaNhap.Text = Convert.ToDecimal(row["GiaNhap"]).ToString("0");
            }
        }

        private void btnThemSP_Click(object sender, EventArgs e)
        {
            if (!(cboSanPham.SelectedItem is DataRowView row)) return;
            if (!decimal.TryParse(txtDonGiaNhap.Text, out decimal donGia) || donGia < 0)
            {
                MessageBox.Show("Đơn giá nhập không hợp lệ!", "Cảnh báo");
                return;
            }

            int maSP = Convert.ToInt32(row["MaSP"]);
            string tenSP = row["TenSP"].ToString();
            int soLuong = (int)nudSoLuong.Value;

            var existing = phieuHienTai.ChiTiet.FirstOrDefault(x => x.MaSP == maSP);
            if (existing != null)
            {
                existing.SoLuong += soLuong;
                existing.DonGiaNhap = donGia;
            }
            else
            {
                phieuHienTai.ChiTiet.Add(new ChiTietPhieuNhapDTO
                {
                    MaSP = maSP,
                    TenSP = tenSP,
                    SoLuong = soLuong,
                    DonGiaNhap = donGia
                });
            }

            CapNhatLuoi();
        }

        private void btnXoaSP_Click(object sender, EventArgs e)
        {
            if (dgvChiTiet.CurrentRow == null) return;
            int maSP = Convert.ToInt32(dgvChiTiet.CurrentRow.Cells["MaSP"].Value);
            phieuHienTai.ChiTiet.RemoveAll(x => x.MaSP == maSP);
            CapNhatLuoi();
        }

        private void CapNhatLuoi()
        {
            dgvChiTiet.DataSource = null;
            dgvChiTiet.DataSource = phieuHienTai.ChiTiet;
            phieuHienTai.TongTien = phieuHienTai.ChiTiet.Sum(x => x.ThanhTien);
            lblTongTien.Text = "Tổng tiền nhập: " + phieuHienTai.TongTien.ToString("N0") + " VNĐ";
        }

        private void btnLuuPhieu_Click(object sender, EventArgs e)
        {
            if (cboNCC.SelectedValue == null || cboNCC.SelectedValue is DataRowView)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp!", "Cảnh báo");
                return;
            }

            phieuHienTai.MaNCC = Convert.ToInt32(cboNCC.SelectedValue);
            phieuHienTai.NgayNhap = DateTime.Now;
            phieuHienTai.NguoiLap = txtNguoiLap.Text.Trim();

            if (busPN.LapPhieuNhap(phieuHienTai, out string loiMsg))
            {
                MessageBox.Show("Nhập kho thành công! Số lượng tồn kho đã được cộng dồn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                phieuHienTai = new PhieuNhapDTO();
                CapNhatLuoi();
                LoadDuLieu();
            }
            else
            {
                MessageBox.Show("Nhập kho thất bại!\n" + loiMsg, "Lỗi Transaction", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
