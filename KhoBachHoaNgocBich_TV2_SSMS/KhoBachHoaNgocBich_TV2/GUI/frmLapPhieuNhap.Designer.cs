namespace KhoBachHoaNgocBich_TV2.GUI
{
    partial class frmLapPhieuNhap
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblNCC, lblNguoiLap, lblSP, lblSL, lblGia, lblTongTien;
        private System.Windows.Forms.ComboBox cboNCC, cboSanPham;
        private System.Windows.Forms.TextBox txtNguoiLap, txtDonGiaNhap;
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
            lblNCC = new System.Windows.Forms.Label();
            cboNCC = new System.Windows.Forms.ComboBox();
            lblNguoiLap = new System.Windows.Forms.Label();
            txtNguoiLap = new System.Windows.Forms.TextBox();
            lblSP = new System.Windows.Forms.Label();
            cboSanPham = new System.Windows.Forms.ComboBox();
            lblSL = new System.Windows.Forms.Label();
            nudSoLuong = new System.Windows.Forms.NumericUpDown();
            lblGia = new System.Windows.Forms.Label();
            txtDonGiaNhap = new System.Windows.Forms.TextBox();
            btnThemSP = new System.Windows.Forms.Button();
            btnXoaSP = new System.Windows.Forms.Button();
            dgvChiTiet = new System.Windows.Forms.DataGridView();
            lblTongTien = new System.Windows.Forms.Label();
            btnLuuPhieu = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            SuspendLayout();

            lblNCC.Location = new System.Drawing.Point(20, 20); lblNCC.Size = new System.Drawing.Size(95, 23); lblNCC.Text = "Nhà cung cấp:";
            cboNCC.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboNCC.Location = new System.Drawing.Point(120, 17); cboNCC.Size = new System.Drawing.Size(270, 25);

            lblNguoiLap.Location = new System.Drawing.Point(410, 20); lblNguoiLap.Size = new System.Drawing.Size(80, 23); lblNguoiLap.Text = "Người lập:";
            txtNguoiLap.Location = new System.Drawing.Point(495, 17); txtNguoiLap.Size = new System.Drawing.Size(275, 25);

            lblSP.Location = new System.Drawing.Point(20, 60); lblSP.Size = new System.Drawing.Size(95, 23); lblSP.Text = "Sản phẩm:";
            cboSanPham.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboSanPham.Location = new System.Drawing.Point(120, 57); cboSanPham.Size = new System.Drawing.Size(210, 25);

            lblSL.Location = new System.Drawing.Point(340, 60); lblSL.Size = new System.Drawing.Size(35, 23); lblSL.Text = "SL:";
            nudSoLuong.Location = new System.Drawing.Point(375, 58); nudSoLuong.Minimum = 1; nudSoLuong.Maximum = 10000; nudSoLuong.Size = new System.Drawing.Size(65, 25);

            lblGia.Location = new System.Drawing.Point(450, 60); lblGia.Size = new System.Drawing.Size(65, 23); lblGia.Text = "Giá nhập:";
            txtDonGiaNhap.Location = new System.Drawing.Point(515, 57); txtDonGiaNhap.Size = new System.Drawing.Size(95, 25);

            btnThemSP.Location = new System.Drawing.Point(620, 55); btnThemSP.Size = new System.Drawing.Size(72, 30); btnThemSP.Text = "Thêm"; btnThemSP.Click += btnThemSP_Click;
            btnXoaSP.Location = new System.Drawing.Point(698, 55); btnXoaSP.Size = new System.Drawing.Size(72, 30); btnXoaSP.Text = "Xóa"; btnXoaSP.Click += btnXoaSP_Click;

            dgvChiTiet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.Location = new System.Drawing.Point(20, 100);
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.Size = new System.Drawing.Size(750, 290);

            lblTongTien.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblTongTien.ForeColor = System.Drawing.Color.DarkGreen;
            lblTongTien.Location = new System.Drawing.Point(20, 410);
            lblTongTien.Size = new System.Drawing.Size(460, 30);
            lblTongTien.Text = "Tổng tiền nhập: 0 VNĐ";

            btnLuuPhieu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnLuuPhieu.Location = new System.Drawing.Point(570, 405);
            btnLuuPhieu.Size = new System.Drawing.Size(200, 40);
            btnLuuPhieu.Text = "Xác Nhận Nhập Kho";
            btnLuuPhieu.Click += btnLuuPhieu_Click;

            ClientSize = new System.Drawing.Size(790, 465);
            Controls.AddRange(new System.Windows.Forms.Control[] {
                lblNCC, cboNCC, lblNguoiLap, txtNguoiLap, lblSP, cboSanPham,
                lblSL, nudSoLuong, lblGia, txtDonGiaNhap, btnThemSP, btnXoaSP,
                dgvChiTiet, lblTongTien, btnLuuPhieu
            });
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Lập Phiếu Nhập Kho";
            Load += frmLapPhieuNhap_Load;
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
