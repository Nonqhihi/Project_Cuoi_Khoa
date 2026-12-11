using System;
using System.Windows.Forms;
using KhoBachHoaNgocBich_TV2.BUS;
using KhoBachHoaNgocBich_TV2.DTO;

namespace KhoBachHoaNgocBich_TV2.GUI
{
    public partial class frmNhaCungCap : Form
    {
        private NhaCungCapBUS bus = new NhaCungCapBUS();
        private int maNCCDangChon = 0;

        public frmNhaCungCap()
        {
            InitializeComponent();
        }

        private void frmNhaCungCap_Load(object sender, EventArgs e)
        {
            LoadNCC();
        }

        private void LoadNCC()
        {
            dgvNCC.DataSource = bus.GetTatCa();
            maNCCDangChon = 0;
            txtTenNCC.Clear();
            txtDienThoai.Clear();
            txtDiaChi.Clear();
        }

        private void dgvNCC_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvNCC.Rows[e.RowIndex];
            maNCCDangChon = Convert.ToInt32(row.Cells["MaNCC"].Value);
            txtTenNCC.Text = row.Cells["TenNCC"].Value?.ToString();
            txtDienThoai.Text = row.Cells["DienThoai"].Value?.ToString();
            txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            var ncc = new NhaCungCapDTO
            {
                TenNCC = txtTenNCC.Text.Trim(),
                DienThoai = txtDienThoai.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim()
            };
            if (bus.Them(ncc))
            {
                MessageBox.Show("Thêm nhà cung cấp thành công!", "Thông báo");
                LoadNCC();
            }
            else
            {
                MessageBox.Show("Vui lòng nhập tên nhà cung cấp!", "Cảnh báo");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (maNCCDangChon <= 0)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần sửa!", "Cảnh báo");
                return;
            }
            var ncc = new NhaCungCapDTO
            {
                MaNCC = maNCCDangChon,
                TenNCC = txtTenNCC.Text.Trim(),
                DienThoai = txtDienThoai.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim()
            };
            if (bus.Sua(ncc))
            {
                MessageBox.Show("Cập nhật nhà cung cấp thành công!", "Thông báo");
                LoadNCC();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (maNCCDangChon <= 0) return;
            if (MessageBox.Show("Xóa nhà cung cấp này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    if (bus.Xoa(maNCCDangChon))
                    {
                        MessageBox.Show("Đã xóa!", "Thông báo");
                        LoadNCC();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể xóa NCC đã có phiếu nhập!\n" + ex.Message, "Lỗi");
                }
            }
        }
    }
}
