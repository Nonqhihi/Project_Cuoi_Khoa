namespace KhoBachHoaNgocBich_TV3.GUI
{
    partial class frmLichSuXuat
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTuNgay, lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay, dtpDenNgay;
        private System.Windows.Forms.Button btnLoc;
        private System.Windows.Forms.DataGridView dgvPhieuXuat, dgvChiTietXuat;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTuNgay = new System.Windows.Forms.Label();
            dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            lblDenNgay = new System.Windows.Forms.Label();
            dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            btnLoc = new System.Windows.Forms.Button();
            dgvPhieuXuat = new System.Windows.Forms.DataGridView();
            dgvChiTietXuat = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvPhieuXuat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietXuat).BeginInit();
            SuspendLayout();

            lblTuNgay.Location = new System.Drawing.Point(20, 20); lblTuNgay.Size = new System.Drawing.Size(70, 23); lblTuNgay.Text = "Từ ngày:";
            dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpTuNgay.Location = new System.Drawing.Point(95, 17); dtpTuNgay.Size = new System.Drawing.Size(130, 25);

            lblDenNgay.Location = new System.Drawing.Point(250, 20); lblDenNgay.Size = new System.Drawing.Size(75, 23); lblDenNgay.Text = "Đến ngày:";
            dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpDenNgay.Location = new System.Drawing.Point(330, 17); dtpDenNgay.Size = new System.Drawing.Size(130, 25);

            btnLoc.Location = new System.Drawing.Point(480, 15); btnLoc.Size = new System.Drawing.Size(110, 30); btnLoc.Text = "Lọc Lịch Sử"; btnLoc.Click += btnLoc_Click;

            dgvPhieuXuat.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhieuXuat.Location = new System.Drawing.Point(20, 60);
            dgvPhieuXuat.ReadOnly = true;
            dgvPhieuXuat.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvPhieuXuat.Size = new System.Drawing.Size(760, 190);
            dgvPhieuXuat.CellClick += dgvPhieuXuat_CellClick;

            dgvChiTietXuat.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTietXuat.Location = new System.Drawing.Point(20, 265);
            dgvChiTietXuat.ReadOnly = true;
            dgvChiTietXuat.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvChiTietXuat.Size = new System.Drawing.Size(760, 195);

            ClientSize = new System.Drawing.Size(800, 480);
            Controls.AddRange(new System.Windows.Forms.Control[] {
                lblTuNgay, dtpTuNgay, lblDenNgay, dtpDenNgay, btnLoc, dgvPhieuXuat, dgvChiTietXuat
            });
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Lịch Sử Xuất Kho (MySQL)";
            Load += frmLichSuXuat_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPhieuXuat).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietXuat).EndInit();
            ResumeLayout(false);
        }
    }
}
