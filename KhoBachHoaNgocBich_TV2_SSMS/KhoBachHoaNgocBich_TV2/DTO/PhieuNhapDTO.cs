using System;
using System.Collections.Generic;

namespace KhoBachHoaNgocBich_TV2.DTO
{
    public class PhieuNhapDTO
    {
        public int MaPN { get; set; }
        public int MaNCC { get; set; }
        public DateTime NgayNhap { get; set; }
        public string NguoiLap { get; set; }
        public decimal TongTien { get; set; }
        public List<ChiTietPhieuNhapDTO> ChiTiet { get; set; } = new List<ChiTietPhieuNhapDTO>();
    }
}
