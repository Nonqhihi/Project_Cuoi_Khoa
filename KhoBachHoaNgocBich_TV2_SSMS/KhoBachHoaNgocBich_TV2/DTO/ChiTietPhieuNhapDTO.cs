namespace KhoBachHoaNgocBich_TV2.DTO
{
    public class ChiTietPhieuNhapDTO
    {
        public int MaPN { get; set; }
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGiaNhap { get; set; }
        public decimal ThanhTien => SoLuong * DonGiaNhap;
    }
}
