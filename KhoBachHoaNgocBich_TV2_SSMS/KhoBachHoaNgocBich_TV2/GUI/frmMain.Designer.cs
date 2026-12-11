namespace KhoBachHoaNgocBich_TV2.GUI
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnNhaCungCap;
        private System.Windows.Forms.Button btnLapPhieuNhap;
        private System.Windows.Forms.Button btnLichSuNhap;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new System.Windows.Forms.Label();
            btnNhaCungCap = new System.Windows.Forms.Button();
            btnLapPhieuNhap = new System.Windows.Forms.Button();
            btnLichSuNhap = new System.Windows.Forms.Button();
            SuspendLayout();

            lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(20, 25);
            lblTitle.Size = new System.Drawing.Size(460, 40);
            lblTitle.Text = "KHO BÁCH HÓA NGỌC BÍCH - PHÂN HỆ TV2";
            lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            btnNhaCungCap.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnNhaCungCap.Location = new System.Drawing.Point(100, 90);
            btnNhaCungCap.Size = new System.Drawing.Size(300, 50);
            btnNhaCungCap.Text = "1. Quản Lý Nhà Cung Cấp";
            btnNhaCungCap.Click += btnNhaCungCap_Click;

            btnLapPhieuNhap.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnLapPhieuNhap.Location = new System.Drawing.Point(100, 160);
            btnLapPhieuNhap.Size = new System.Drawing.Size(300, 50);
            btnLapPhieuNhap.Text = "2. Lập Phiếu Nhập Kho";
            btnLapPhieuNhap.Click += btnLapPhieuNhap_Click;

            btnLichSuNhap.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            btnLichSuNhap.Location = new System.Drawing.Point(100, 230);
            btnLichSuNhap.Size = new System.Drawing.Size(300, 50);
            btnLichSuNhap.Text = "3. Lịch Sử Nhập Kho";
            btnLichSuNhap.Click += btnLichSuNhap_Click;

            ClientSize = new System.Drawing.Size(500, 320);
            Controls.Add(lblTitle);
            Controls.Add(btnNhaCungCap);
            Controls.Add(btnLapPhieuNhap);
            Controls.Add(btnLichSuNhap);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Quản Lý Nhập Kho - Thành Viên 2 (SSMS)";
            ResumeLayout(false);
        }
    }
}
