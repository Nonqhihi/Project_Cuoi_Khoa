using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace KhoBachHoaNgocBich_TV3.DAL
{
    public class ThongKeDAL
    {
        public DataTable ThongKeTonKho()
        {
            using (MySqlConnection conn = new MySqlConnection(DBConnect.ConnStr))
            {
                string sql = @"SELECT sp.MaSP, sp.TenSP, dm.TenDM, sp.DonViTinh, sp.SoLuongTon, sp.TonToiThieu,
                                      sp.GiaBan, (sp.SoLuongTon * sp.GiaBan) AS GiaTriTon
                               FROM SanPham sp
                               JOIN DanhMuc dm ON sp.MaDM = dm.MaDM
                               ORDER BY sp.SoLuongTon ASC";
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable ThongKeHangSapHet()
        {
            using (MySqlConnection conn = new MySqlConnection(DBConnect.ConnStr))
            {
                string sql = @"SELECT sp.MaSP, sp.TenSP, dm.TenDM, sp.SoLuongTon, sp.TonToiThieu,
                                      (sp.TonToiThieu - sp.SoLuongTon) AS CanNhapThem
                               FROM SanPham sp
                               JOIN DanhMuc dm ON sp.MaDM = dm.MaDM
                               WHERE sp.SoLuongTon <= sp.TonToiThieu";
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable ThongKeDoanhThuXuat(DateTime tuNgay, DateTime denNgay)
        {
            using (MySqlConnection conn = new MySqlConnection(DBConnect.ConnStr))
            {
                string sql = @"SELECT DATE(NgayXuat) AS Ngay, COUNT(MaPX) AS SoPhieuXuat, SUM(TongTien) AS TongGiaTriXuat
                               FROM PhieuXuat
                               WHERE DATE(NgayXuat) BETWEEN @TuNgay AND @DenNgay
                               GROUP BY DATE(NgayXuat)
                               ORDER BY Ngay DESC";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
                cmd.Parameters.AddWithValue("@DenNgay", denNgay.Date);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
