using System.Data;
using KhoBachHoaNgocBich_TV2.DAL;
using KhoBachHoaNgocBich_TV2.DTO;

namespace KhoBachHoaNgocBich_TV2.BUS
{
    public class NhaCungCapBUS
    {
        private NhaCungCapDAL dal = new NhaCungCapDAL();

        public DataTable GetTatCa() => dal.LayTatCa();

        public bool Them(NhaCungCapDTO ncc)
        {
            if (string.IsNullOrWhiteSpace(ncc.TenNCC)) return false;
            return dal.Them(ncc);
        }

        public bool Sua(NhaCungCapDTO ncc)
        {
            if (ncc.MaNCC <= 0 || string.IsNullOrWhiteSpace(ncc.TenNCC)) return false;
            return dal.Sua(ncc);
        }

        public bool Xoa(int maNCC) => maNCC > 0 && dal.Xoa(maNCC);
    }
}
