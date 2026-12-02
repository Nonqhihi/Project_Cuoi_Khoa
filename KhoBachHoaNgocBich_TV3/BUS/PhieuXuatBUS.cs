using System;
using System.Data;
using KhoBachHoaNgocBich_TV3.DAL;
using KhoBachHoaNgocBich_TV3.DTO;

namespace KhoBachHoaNgocBich_TV3.BUS
{
    public class PhieuXuatBUS
    {
        private PhieuXuatDAL dal = new PhieuXuatDAL();

        public DataTable GetSanPham() => dal.LayDanhSachSanPham();

        public bool LapPhieuXuat(PhieuXuatDTO px, out string loiMsg)
        {
            if (px == null || px.ChiTiet.Count == 0)
            {
                loiMsg = "Vui lòng thêm ít nhất 1 sản phẩm vào phiếu xuất!";
                return false;
            }
            if (string.IsNullOrWhiteSpace(px.NguoiLap))
            {
                loiMsg = "Vui lòng nhập tên người lập phiếu!";
                return false;
            }
            return dal.LapPhieuXuat(px, out loiMsg);
        }

        public DataTable GetLichSuXuat(DateTime tuNgay, DateTime denNgay) => dal.LayLichSuPhieuXuat(tuNgay, denNgay);
        public DataTable GetChiTietXuat(int maPX) => dal.LayChiTietPhieuXuat(maPX);
    }
}
