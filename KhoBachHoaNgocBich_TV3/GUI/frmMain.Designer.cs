namespace KhoBachHoaNgocBich_TV3.GUI
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnLapPhieuXuat;
        private System.Windows.Forms.Button btnLichSuXuat;
        private System.Windows.Forms.Button btnBaoCaoThongKe;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            btnLapPhieuXuat = new Button();
            btnLichSuXuat = new Button();
            btnBaoCaoThongKe = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(460, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "KHO BÁCH HÓA NGỌC BÍCH - PHÂN HỆ TV3 (MySQL)";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnLapPhieuXuat
            // 
            btnLapPhieuXuat.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLapPhieuXuat.Location = new Point(100, 90);
            btnLapPhieuXuat.Name = "btnLapPhieuXuat";
            btnLapPhieuXuat.Size = new Size(300, 50);
            btnLapPhieuXuat.TabIndex = 1;
            btnLapPhieuXuat.Text = "1. Lập Phiếu Xuất Kho";
            btnLapPhieuXuat.Click += btnLapPhieuXuat_Click;
            // 
            // btnLichSuXuat
            // 
            btnLichSuXuat.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLichSuXuat.Location = new Point(100, 160);
            btnLichSuXuat.Name = "btnLichSuXuat";
            btnLichSuXuat.Size = new Size(300, 50);
            btnLichSuXuat.TabIndex = 2;
            btnLichSuXuat.Text = "2. Lịch Sử Xuất Kho";
            btnLichSuXuat.Click += btnLichSuXuat_Click;
            // 
            // btnBaoCaoThongKe
            // 
            btnBaoCaoThongKe.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnBaoCaoThongKe.Location = new Point(100, 230);
            btnBaoCaoThongKe.Name = "btnBaoCaoThongKe";
            btnBaoCaoThongKe.Size = new Size(300, 50);
            btnBaoCaoThongKe.TabIndex = 3;
            btnBaoCaoThongKe.Text = "3. Báo Cáo & Thống Kê";
            btnBaoCaoThongKe.Click += btnBaoCaoThongKe_Click;
            // 
            // frmMain
            // 
            ClientSize = new Size(500, 320);
            Controls.Add(lblTitle);
            Controls.Add(btnLapPhieuXuat);
            Controls.Add(btnLichSuXuat);
            Controls.Add(btnBaoCaoThongKe);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Xuất Kho & Thống Kê";
            ResumeLayout(false);
        }
    }
}
