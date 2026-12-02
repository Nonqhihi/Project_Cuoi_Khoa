namespace KhoBachHoaNgocBich_TV3.DTO
{
    public class ChiTietPhieuXuatDTO
    {
        public int MaPX { get; set; }
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGiaXuat { get; set; }
        public decimal ThanhTien => SoLuong * DonGiaXuat;
    }
}
