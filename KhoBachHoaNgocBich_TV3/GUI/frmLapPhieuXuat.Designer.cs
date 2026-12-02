namespace KhoBachHoaNgocBich_TV3.GUI
{
    partial class frmLapPhieuXuat
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblNguoiLap, lblLyDo, lblSanPham, lblSoLuong, lblTongTien;
        private System.Windows.Forms.TextBox txtNguoiLap, txtLyDo;
        private System.Windows.Forms.ComboBox cboSanPham;
        private System.Windows.Forms.NumericUpDown nudSoLuong;
        private System.Windows.Forms.Button btnThemSP, btnXoaSP, btnLuuPhieu;
        private System.Windows.Forms.DataGridView dgvChiTiet;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblNguoiLap = new System.Windows.Forms.Label();
            txtNguoiLap = new System.Windows.Forms.TextBox();
            lblLyDo = new System.Windows.Forms.Label();
            txtLyDo = new System.Windows.Forms.TextBox();
            lblSanPham = new System.Windows.Forms.Label();
            cboSanPham = new System.Windows.Forms.ComboBox();
            lblSoLuong = new System.Windows.Forms.Label();
            nudSoLuong = new System.Windows.Forms.NumericUpDown();
            btnThemSP = new System.Windows.Forms.Button();
            btnXoaSP = new System.Windows.Forms.Button();
            dgvChiTiet = new System.Windows.Forms.DataGridView();
            lblTongTien = new System.Windows.Forms.Label();
            btnLuuPhieu = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            SuspendLayout();

            lblNguoiLap.Location = new System.Drawing.Point(20, 20); lblNguoiLap.Size = new System.Drawing.Size(90, 23); lblNguoiLap.Text = "Người lập:";
            txtNguoiLap.Location = new System.Drawing.Point(115, 17); txtNguoiLap.Size = new System.Drawing.Size(220, 25);

            lblLyDo.Location = new System.Drawing.Point(360, 20); lblLyDo.Size = new System.Drawing.Size(80, 23); lblLyDo.Text = "Lý do xuất:";
            txtLyDo.Location = new System.Drawing.Point(445, 17); txtLyDo.Size = new System.Drawing.Size(315, 25);

            lblSanPham.Location = new System.Drawing.Point(20, 60); lblSanPham.Size = new System.Drawing.Size(90, 23); lblSanPham.Text = "Sản phẩm:";
            cboSanPham.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboSanPham.Location = new System.Drawing.Point(115, 57); cboSanPham.Size = new System.Drawing.Size(280, 25);

            lblSoLuong.Location = new System.Drawing.Point(410, 60); lblSoLuong.Size = new System.Drawing.Size(70, 23); lblSoLuong.Text = "Số lượng:";
            nudSoLuong.Location = new System.Drawing.Point(485, 58); nudSoLuong.Minimum = 1; nudSoLuong.Maximum = 10000; nudSoLuong.Size = new System.Drawing.Size(80, 25);

            btnThemSP.Location = new System.Drawing.Point(580, 55); btnThemSP.Size = new System.Drawing.Size(85, 30); btnThemSP.Text = "Thêm SP"; btnThemSP.Click += btnThemSP_Click;
            btnXoaSP.Location = new System.Drawing.Point(675, 55); btnXoaSP.Size = new System.Drawing.Size(85, 30); btnXoaSP.Text = "Xóa SP"; btnXoaSP.Click += btnXoaSP_Click;

            dgvChiTiet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.Location = new System.Drawing.Point(20, 100);
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.Size = new System.Drawing.Size(740, 290);

            lblTongTien.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblTongTien.ForeColor = System.Drawing.Color.DarkRed;
            lblTongTien.Location = new System.Drawing.Point(20, 410);
            lblTongTien.Size = new System.Drawing.Size(450, 30);
            lblTongTien.Text = "Tổng tiền: 0 VNĐ";

            btnLuuPhieu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnLuuPhieu.Location = new System.Drawing.Point(560, 405);
            btnLuuPhieu.Size = new System.Drawing.Size(200, 40);
            btnLuuPhieu.Text = "Xác Nhận Xuất Kho";
            btnLuuPhieu.Click += btnLuuPhieu_Click;

            ClientSize = new System.Drawing.Size(780, 465);
            Controls.AddRange(new System.Windows.Forms.Control[] {
                lblNguoiLap, txtNguoiLap, lblLyDo, txtLyDo, lblSanPham, cboSanPham,
                lblSoLuong, nudSoLuong, btnThemSP, btnXoaSP, dgvChiTiet, lblTongTien, btnLuuPhieu
            });
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Lập Phiếu Xuất Kho (MySQL)";
            Load += frmLapPhieuXuat_Load;
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
