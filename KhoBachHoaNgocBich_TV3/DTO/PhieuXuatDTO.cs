using System;
using System.Collections.Generic;

namespace KhoBachHoaNgocBich_TV3.DTO
{
    public class PhieuXuatDTO
    {
        public int MaPX { get; set; }
        public DateTime NgayXuat { get; set; }
        public string NguoiLap { get; set; }
        public string LyDoXuat { get; set; }
        public decimal TongTien { get; set; }
        public List<ChiTietPhieuXuatDTO> ChiTiet { get; set; } = new List<ChiTietPhieuXuatDTO>();
    }
}
