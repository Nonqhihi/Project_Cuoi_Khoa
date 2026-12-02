namespace KhoBachHoaNgocBich_TV3.GUI
{
    partial class frmBaoCaoThongKe
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnTonKho, btnSapHet, btnDoanhThu;
        private System.Windows.Forms.DateTimePicker dtpTuNgay, dtpDenNgay;
        private System.Windows.Forms.DataGridView dgvBaoCao;
        private System.Windows.Forms.Label lblThongTinTong;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnTonKho = new System.Windows.Forms.Button();
            btnSapHet = new System.Windows.Forms.Button();
            dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            btnDoanhThu = new System.Windows.Forms.Button();
            dgvBaoCao = new System.Windows.Forms.DataGridView();
            lblThongTinTong = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)dgvBaoCao).BeginInit();
            SuspendLayout();

            btnTonKho.Location = new System.Drawing.Point(20, 15); btnTonKho.Size = new System.Drawing.Size(140, 35); btnTonKho.Text = "Thống Kê Tồn Kho"; btnTonKho.Click += btnTonKho_Click;
            btnSapHet.Location = new System.Drawing.Point(170, 15); btnSapHet.Size = new System.Drawing.Size(150, 35); btnSapHet.Text = "Cảnh Báo Sắp Hết"; btnSapHet.Click += btnSapHet_Click;

            dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpTuNgay.Location = new System.Drawing.Point(340, 20); dtpTuNgay.Size = new System.Drawing.Size(120, 25);

            dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpDenNgay.Location = new System.Drawing.Point(470, 20); dtpDenNgay.Size = new System.Drawing.Size(120, 25);

            btnDoanhThu.Location = new System.Drawing.Point(600, 15); btnDoanhThu.Size = new System.Drawing.Size(180, 35); btnDoanhThu.Text = "Doanh Thu Xuất Kho"; btnDoanhThu.Click += btnDoanhThu_Click;

            dgvBaoCao.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvBaoCao.Location = new System.Drawing.Point(20, 65);
            dgvBaoCao.ReadOnly = true;
            dgvBaoCao.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvBaoCao.Size = new System.Drawing.Size(760, 355);

            lblThongTinTong.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            lblThongTinTong.ForeColor = System.Drawing.Color.DarkBlue;
            lblThongTinTong.Location = new System.Drawing.Point(20, 435);
            lblThongTinTong.Size = new System.Drawing.Size(760, 30);
            lblThongTinTong.Text = "Tổng quan:";

            ClientSize = new System.Drawing.Size(800, 480);
            Controls.AddRange(new System.Windows.Forms.Control[] {
                btnTonKho, btnSapHet, dtpTuNgay, dtpDenNgay, btnDoanhThu, dgvBaoCao, lblThongTinTong
            });
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Báo Cáo & Thống Kê Kho Hàng (MySQL)";
            Load += frmBaoCaoThongKe_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBaoCao).EndInit();
            ResumeLayout(false);
        }
    }
}
