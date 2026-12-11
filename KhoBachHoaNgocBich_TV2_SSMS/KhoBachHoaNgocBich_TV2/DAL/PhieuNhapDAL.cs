using System;
using System.Data;
using Microsoft.Data.SqlClient;
using KhoBachHoaNgocBich_TV2.DTO;

namespace KhoBachHoaNgocBich_TV2.DAL
{
    public class PhieuNhapDAL
    {
        public DataTable LayDanhSachSanPham()
        {
            using (SqlConnection conn = new SqlConnection(DBConnect.ConnStr))
            {
                string sql = "SELECT MaSP, TenSP, DonViTinh, GiaNhap, SoLuongTon FROM SanPham";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Dùng SqlTransaction: Lưu PhieuNhap -> ChiTietPhieuNhap -> Cộng dồn SoLuongTon trong SanPham
        public bool LapPhieuNhap(PhieuNhapDTO pn, out string loiMsg)
        {
            loiMsg = string.Empty;
            using (SqlConnection conn = new SqlConnection(DBConnect.ConnStr))
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();
                try
                {
                    string sqlPN = @"INSERT INTO PhieuNhap (MaNCC, NgayNhap, NguoiLap, TongTien)
                                     VALUES (@MaNCC, @NgayNhap, @NguoiLap, @TongTien);
                                     SELECT SCOPE_IDENTITY();";
                    SqlCommand cmdPN = new SqlCommand(sqlPN, conn, trans);
                    cmdPN.Parameters.AddWithValue("@MaNCC", pn.MaNCC);
                    cmdPN.Parameters.AddWithValue("@NgayNhap", pn.NgayNhap);
                    cmdPN.Parameters.AddWithValue("@NguoiLap", pn.NguoiLap);
                    cmdPN.Parameters.AddWithValue("@TongTien", pn.TongTien);

                    int maPN = Convert.ToInt32(cmdPN.ExecuteScalar());

                    foreach (var item in pn.ChiTiet)
                    {
                        string sqlCT = @"INSERT INTO ChiTietPhieuNhap (MaPN, MaSP, SoLuong, DonGiaNhap)
                                         VALUES (@MaPN, @MaSP, @SoLuong, @DonGiaNhap)";
                        SqlCommand cmdCT = new SqlCommand(sqlCT, conn, trans);
                        cmdCT.Parameters.AddWithValue("@MaPN", maPN);
                        cmdCT.Parameters.AddWithValue("@MaSP", item.MaSP);
                        cmdCT.Parameters.AddWithValue("@SoLuong", item.SoLuong);
                        cmdCT.Parameters.AddWithValue("@DonGiaNhap", item.DonGiaNhap);
                        cmdCT.ExecuteNonQuery();

                        string sqlCongKho = @"UPDATE SanPham
                                              SET SoLuongTon = SoLuongTon + @SoLuong, GiaNhap = @DonGiaNhap
                                              WHERE MaSP = @MaSP";
                        SqlCommand cmdCong = new SqlCommand(sqlCongKho, conn, trans);
                        cmdCong.Parameters.AddWithValue("@SoLuong", item.SoLuong);
                        cmdCong.Parameters.AddWithValue("@DonGiaNhap", item.DonGiaNhap);
                        cmdCong.Parameters.AddWithValue("@MaSP", item.MaSP);
                        cmdCong.ExecuteNonQuery();
                    }

                    trans.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    loiMsg = "Lỗi hệ thống: " + ex.Message;
                    return false;
                }
            }
        }

        public DataTable LayLichSuPhieuNhap(DateTime tuNgay, DateTime denNgay)
        {
            using (SqlConnection conn = new SqlConnection(DBConnect.ConnStr))
            {
                string sql = @"SELECT pn.MaPN, pn.NgayNhap, ncc.TenNCC, pn.NguoiLap, pn.TongTien
                               FROM PhieuNhap pn
                               JOIN NhaCungCap ncc ON pn.MaNCC = ncc.MaNCC
                               WHERE CAST(pn.NgayNhap AS DATE) BETWEEN @TuNgay AND @DenNgay
                               ORDER BY pn.NgayNhap DESC";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
                cmd.Parameters.AddWithValue("@DenNgay", denNgay.Date);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable LayChiTietPhieuNhap(int maPN)
        {
            using (SqlConnection conn = new SqlConnection(DBConnect.ConnStr))
            {
                string sql = @"SELECT ct.MaSP, sp.TenSP, sp.DonViTinh, ct.SoLuong, ct.DonGiaNhap,
                                      (ct.SoLuong * ct.DonGiaNhap) AS ThanhTien
                               FROM ChiTietPhieuNhap ct
                               JOIN SanPham sp ON ct.MaSP = sp.MaSP
                               WHERE ct.MaPN = @MaPN";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaPN", maPN);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
