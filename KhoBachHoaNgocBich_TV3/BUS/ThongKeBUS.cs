using System;
using System.Data;
using KhoBachHoaNgocBich_TV3.DAL;

namespace KhoBachHoaNgocBich_TV3.BUS
{
    public class ThongKeBUS
    {
        private ThongKeDAL dal = new ThongKeDAL();

        public DataTable GetTonKho() => dal.ThongKeTonKho();
        public DataTable GetHangSapHet() => dal.ThongKeHangSapHet();
        public DataTable GetDoanhThuXuat(DateTime tuNgay, DateTime denNgay) => dal.ThongKeDoanhThuXuat(tuNgay, denNgay);
    }
}
