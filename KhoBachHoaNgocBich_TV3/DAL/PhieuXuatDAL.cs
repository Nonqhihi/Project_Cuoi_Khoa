using System;
using System.Data;
using MySql.Data.MySqlClient;
using KhoBachHoaNgocBich_TV3.DTO;

namespace KhoBachHoaNgocBich_TV3.DAL
{
    public class PhieuXuatDAL
    {
        public DataTable LayDanhSachSanPham()
        {
            using (MySqlConnection conn = new MySqlConnection(DBConnect.ConnStr))
            {
                string sql = "SELECT MaSP, TenSP, DonViTinh, GiaBan, SoLuongTon FROM SanPham";
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Lập phiếu xuất dùng MySqlTransaction: Kiểm tra tồn -> Lưu phiếu -> Lưu chi tiết -> Trừ kho
        public bool LapPhieuXuat(PhieuXuatDTO px, out string loiMsg)
        {
            loiMsg = string.Empty;
            using (MySqlConnection conn = new MySqlConnection(DBConnect.ConnStr))
            {
                conn.Open();
                MySqlTransaction trans = conn.BeginTransaction();
                try
                {
                    // 1. Kiểm tra tồn kho
                    foreach (var item in px.ChiTiet)
                    {
                        string sqlCheck = "SELECT SoLuongTon, TenSP FROM SanPham WHERE MaSP = @MaSP";
                        MySqlCommand cmdCheck = new MySqlCommand(sqlCheck, conn, trans);
                        cmdCheck.Parameters.AddWithValue("@MaSP", item.MaSP);

                        using (MySqlDataReader rd = cmdCheck.ExecuteReader())
                        {
                            if (!rd.Read())
                            {
                                rd.Close();
                                trans.Rollback();
                                loiMsg = $"Sản phẩm mã {item.MaSP} không tồn tại!";
                                return false;
                            }

                            int tonKho = Convert.ToInt32(rd["SoLuongTon"]);
                            string tenSP = rd["TenSP"].ToString();
                            if (tonKho < item.SoLuong)
                            {
                                rd.Close();
                                trans.Rollback();
                                loiMsg = $"Sản phẩm '{tenSP}' không đủ tồn kho (Còn: {tonKho}, Cần xuất: {item.SoLuong}).";
                                return false;
                            }
                        }
                    }

                    // 2. Tạo PhieuXuat và lấy MaPX bằng LAST_INSERT_ID() của MySQL
                    string sqlPX = @"INSERT INTO PhieuXuat (NgayXuat, NguoiLap, LyDoXuat, TongTien)
                                     VALUES (@NgayXuat, @NguoiLap, @LyDoXuat, @TongTien);
                                     SELECT LAST_INSERT_ID();";
                    MySqlCommand cmdPX = new MySqlCommand(sqlPX, conn, trans);
                    cmdPX.Parameters.AddWithValue("@NgayXuat", px.NgayXuat);
                    cmdPX.Parameters.AddWithValue("@NguoiLap", px.NguoiLap);
                    cmdPX.Parameters.AddWithValue("@LyDoXuat", px.LyDoXuat);
                    cmdPX.Parameters.AddWithValue("@TongTien", px.TongTien);

                    int maPX = Convert.ToInt32(cmdPX.ExecuteScalar());

                    // 3. Tạo ChiTietPhieuXuat và Trừ tồn kho
                    foreach (var item in px.ChiTiet)
                    {
                        string sqlCT = @"INSERT INTO ChiTietPhieuXuat (MaPX, MaSP, SoLuong, DonGiaXuat)
                                         VALUES (@MaPX, @MaSP, @SoLuong, @DonGiaXuat)";
                        MySqlCommand cmdCT = new MySqlCommand(sqlCT, conn, trans);
                        cmdCT.Parameters.AddWithValue("@MaPX", maPX);
                        cmdCT.Parameters.AddWithValue("@MaSP", item.MaSP);
                        cmdCT.Parameters.AddWithValue("@SoLuong", item.SoLuong);
                        cmdCT.Parameters.AddWithValue("@DonGiaXuat", item.DonGiaXuat);
                        cmdCT.ExecuteNonQuery();

                        string sqlTruKho = "UPDATE SanPham SET SoLuongTon = SoLuongTon - @SoLuong WHERE MaSP = @MaSP";
                        MySqlCommand cmdTru = new MySqlCommand(sqlTruKho, conn, trans);
                        cmdTru.Parameters.AddWithValue("@SoLuong", item.SoLuong);
                        cmdTru.Parameters.AddWithValue("@MaSP", item.MaSP);
                        cmdTru.ExecuteNonQuery();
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

        public DataTable LayLichSuPhieuXuat(DateTime tuNgay, DateTime denNgay)
        {
            using (MySqlConnection conn = new MySqlConnection(DBConnect.ConnStr))
            {
                string sql = @"SELECT MaPX, NgayXuat, NguoiLap, LyDoXuat, TongTien
                               FROM PhieuXuat
                               WHERE DATE(NgayXuat) BETWEEN @TuNgay AND @DenNgay
                               ORDER BY NgayXuat DESC";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
                cmd.Parameters.AddWithValue("@DenNgay", denNgay.Date);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable LayChiTietPhieuXuat(int maPX)
        {
            using (MySqlConnection conn = new MySqlConnection(DBConnect.ConnStr))
            {
                string sql = @"SELECT ct.MaSP, sp.TenSP, sp.DonViTinh, ct.SoLuong, ct.DonGiaXuat,
                                      (ct.SoLuong * ct.DonGiaXuat) AS ThanhTien
                               FROM ChiTietPhieuXuat ct
                               JOIN SanPham sp ON ct.MaSP = sp.MaSP
                               WHERE ct.MaPX = @MaPX";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaPX", maPX);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
