using System.Data;
using Microsoft.Data.SqlClient;
using KhoBachHoaNgocBich_TV2.DTO;

namespace KhoBachHoaNgocBich_TV2.DAL
{
    public class NhaCungCapDAL
    {
        public DataTable LayTatCa()
        {
            using (SqlConnection conn = new SqlConnection(DBConnect.ConnStr))
            {
                string sql = "SELECT MaNCC, TenNCC, DienThoai, DiaChi FROM NhaCungCap ORDER BY MaNCC DESC";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public bool Them(NhaCungCapDTO ncc)
        {
            using (SqlConnection conn = new SqlConnection(DBConnect.ConnStr))
            {
                string sql = "INSERT INTO NhaCungCap (TenNCC, DienThoai, DiaChi) VALUES (@TenNCC, @DienThoai, @DiaChi)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TenNCC", ncc.TenNCC);
                cmd.Parameters.AddWithValue("@DienThoai", ncc.DienThoai ?? "");
                cmd.Parameters.AddWithValue("@DiaChi", ncc.DiaChi ?? "");
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Sua(NhaCungCapDTO ncc)
        {
            using (SqlConnection conn = new SqlConnection(DBConnect.ConnStr))
            {
                string sql = "UPDATE NhaCungCap SET TenNCC = @TenNCC, DienThoai = @DienThoai, DiaChi = @DiaChi WHERE MaNCC = @MaNCC";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaNCC", ncc.MaNCC);
                cmd.Parameters.AddWithValue("@TenNCC", ncc.TenNCC);
                cmd.Parameters.AddWithValue("@DienThoai", ncc.DienThoai ?? "");
                cmd.Parameters.AddWithValue("@DiaChi", ncc.DiaChi ?? "");
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Xoa(int maNCC)
        {
            using (SqlConnection conn = new SqlConnection(DBConnect.ConnStr))
            {
                string sql = "DELETE FROM NhaCungCap WHERE MaNCC = @MaNCC";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaNCC", maNCC);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
