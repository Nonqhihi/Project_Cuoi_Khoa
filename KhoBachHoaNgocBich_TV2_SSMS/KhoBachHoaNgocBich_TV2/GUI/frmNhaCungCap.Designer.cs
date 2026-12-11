namespace KhoBachHoaNgocBich_TV2.GUI
{
    partial class frmNhaCungCap
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTen, lblDT, lblDC;
        private System.Windows.Forms.TextBox txtTenNCC, txtDienThoai, txtDiaChi;
        private System.Windows.Forms.Button btnThem, btnSua, btnXoa;
        private System.Windows.Forms.DataGridView dgvNCC;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTen = new System.Windows.Forms.Label();
            txtTenNCC = new System.Windows.Forms.TextBox();
            lblDT = new System.Windows.Forms.Label();
            txtDienThoai = new System.Windows.Forms.TextBox();
            lblDC = new System.Windows.Forms.Label();
            txtDiaChi = new System.Windows.Forms.TextBox();
            btnThem = new System.Windows.Forms.Button();
            btnSua = new System.Windows.Forms.Button();
            btnXoa = new System.Windows.Forms.Button();
            dgvNCC = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvNCC).BeginInit();
            SuspendLayout();

            lblTen.Location = new System.Drawing.Point(20, 20); lblTen.Size = new System.Drawing.Size(100, 23); lblTen.Text = "Tên nhà CC:";
            txtTenNCC.Location = new System.Drawing.Point(125, 17); txtTenNCC.Size = new System.Drawing.Size(260, 25);

            lblDT.Location = new System.Drawing.Point(410, 20); lblDT.Size = new System.Drawing.Size(75, 23); lblDT.Text = "Điện thoại:";
            txtDienThoai.Location = new System.Drawing.Point(490, 17); txtDienThoai.Size = new System.Drawing.Size(220, 25);

            lblDC.Location = new System.Drawing.Point(20, 55); lblDC.Size = new System.Drawing.Size(100, 23); lblDC.Text = "Địa chỉ:";
            txtDiaChi.Location = new System.Drawing.Point(125, 52); txtDiaChi.Size = new System.Drawing.Size(585, 25);

            btnThem.Location = new System.Drawing.Point(125, 90); btnThem.Size = new System.Drawing.Size(90, 32); btnThem.Text = "Thêm"; btnThem.Click += btnThem_Click;
            btnSua.Location = new System.Drawing.Point(230, 90); btnSua.Size = new System.Drawing.Size(90, 32); btnSua.Text = "Sửa"; btnSua.Click += btnSua_Click;
            btnXoa.Location = new System.Drawing.Point(335, 90); btnXoa.Size = new System.Drawing.Size(90, 32); btnXoa.Text = "Xóa"; btnXoa.Click += btnXoa_Click;

            dgvNCC.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvNCC.Location = new System.Drawing.Point(20, 135);
            dgvNCC.ReadOnly = true;
            dgvNCC.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvNCC.Size = new System.Drawing.Size(690, 290);
            dgvNCC.CellClick += dgvNCC_CellClick;

            ClientSize = new System.Drawing.Size(730, 445);
            Controls.AddRange(new System.Windows.Forms.Control[] {
                lblTen, txtTenNCC, lblDT, txtDienThoai, lblDC, txtDiaChi, btnThem, btnSua, btnXoa, dgvNCC
            });
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Quản Lý Nhà Cung Cấp";
            Load += frmNhaCungCap_Load;
            ((System.ComponentModel.ISupportInitialize)dgvNCC).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
