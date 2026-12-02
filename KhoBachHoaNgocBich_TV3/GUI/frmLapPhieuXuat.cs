using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using KhoBachHoaNgocBich_TV3.BUS;
using KhoBachHoaNgocBich_TV3.DTO;

namespace KhoBachHoaNgocBich_TV3.GUI
{
    public partial class frmLapPhieuXuat : Form
    {
        private PhieuXuatBUS bus = new PhieuXuatBUS();
        private PhieuXuatDTO phieuHienTai = new PhieuXuatDTO();

        public frmLapPhieuXuat()
        {
            InitializeComponent();
        }

        private void frmLapPhieuXuat_Load(object sender, EventArgs e)
        {
            LoadSanPham();
            txtLyDo.Text = "Xuất ra quầy bán lẻ";
        }

        private void LoadSanPham()
        {
            cboSanPham.DisplayMember = "TenSP";
            cboSanPham.ValueMember = "MaSP";
            cboSanPham.DataSource = bus.GetSanPham();
        }

        private void btnThemSP_Click(object sender, EventArgs e)
        {
            if (!(cboSanPham.SelectedItem is DataRowView row)) return;

            int maSP = Convert.ToInt32(row["MaSP"]);
            string tenSP = row["TenSP"].ToString();
            decimal giaBan = Convert.ToDecimal(row["GiaBan"]);
            int soLuong = (int)nudSoLuong.Value;

            var existing = phieuHienTai.ChiTiet.FirstOrDefault(x => x.MaSP == maSP);
            if (existing != null)
            {
                existing.SoLuong += soLuong;
            }
            else
            {
                phieuHienTai.ChiTiet.Add(new ChiTietPhieuXuatDTO
                {
                    MaSP = maSP,
                    TenSP = tenSP,
                    SoLuong = soLuong,
                    DonGiaXuat = giaBan
                });
            }

            CapNhatLuoiVaTongTien();
        }

        private void btnXoaSP_Click(object sender, EventArgs e)
        {
            if (dgvChiTiet.CurrentRow == null) return;
            int maSP = Convert.ToInt32(dgvChiTiet.CurrentRow.Cells["MaSP"].Value);
            phieuHienTai.ChiTiet.RemoveAll(x => x.MaSP == maSP);
            CapNhatLuoiVaTongTien();
        }

        private void CapNhatLuoiVaTongTien()
        {
            dgvChiTiet.DataSource = null;
            dgvChiTiet.DataSource = phieuHienTai.ChiTiet;

            phieuHienTai.TongTien = phieuHienTai.ChiTiet.Sum(x => x.ThanhTien);
            lblTongTien.Text = "Tổng tiền: " + phieuHienTai.TongTien.ToString("N0") + " VNĐ";
        }

        private void btnLuuPhieu_Click(object sender, EventArgs e)
        {
            phieuHienTai.NgayXuat = DateTime.Now;
            phieuHienTai.NguoiLap = txtNguoiLap.Text.Trim();
            phieuHienTai.LyDoXuat = txtLyDo.Text.Trim();

            if (bus.LapPhieuXuat(phieuHienTai, out string loiMsg))
            {
                MessageBox.Show("Xuất kho thành công! Tồn kho đã được cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                phieuHienTai = new PhieuXuatDTO();
                CapNhatLuoiVaTongTien();
                LoadSanPham();
            }
            else
            {
                MessageBox.Show("Xuất kho thất bại!\n" + loiMsg, "Lỗi Transaction", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
