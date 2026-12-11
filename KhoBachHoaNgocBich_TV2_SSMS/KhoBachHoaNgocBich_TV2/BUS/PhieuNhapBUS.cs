using System;
using System.Data;
using KhoBachHoaNgocBich_TV2.DAL;
using KhoBachHoaNgocBich_TV2.DTO;

namespace KhoBachHoaNgocBich_TV2.BUS
{
    public class PhieuNhapBUS
    {
        private PhieuNhapDAL dal = new PhieuNhapDAL();

        public DataTable GetSanPham() => dal.LayDanhSachSanPham();

        public bool LapPhieuNhap(PhieuNhapDTO pn, out string loiMsg)
        {
            if (pn == null || pn.MaNCC <= 0)
            {
                loiMsg = "Vui lòng chọn nhà cung cấp!";
                return false;
            }
            if (pn.ChiTiet.Count == 0)
            {
                loiMsg = "Vui lòng thêm ít nhất 1 sản phẩm vào phiếu nhập!";
                return false;
            }
            if (string.IsNullOrWhiteSpace(pn.NguoiLap))
            {
                loiMsg = "Vui lòng nhập tên người lập phiếu!";
                return false;
            }
            return dal.LapPhieuNhap(pn, out loiMsg);
        }

        public DataTable GetLichSuNhap(DateTime tuNgay, DateTime denNgay) => dal.LayLichSuPhieuNhap(tuNgay, denNgay);
        public DataTable GetChiTietNhap(int maPN) => dal.LayChiTietPhieuNhap(maPN);
    }
}
