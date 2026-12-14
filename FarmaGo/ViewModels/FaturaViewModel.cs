namespace FarmaGo.ViewModels
{
    public class FaturaViewModel
    {
        public string FaturaNo { get; set; } = string.Empty;
        public DateTime Tarih { get; set; }
        public string DurumYazisi { get; set; } = string.Empty;

        // Satıcı (eczane)
        public string EczaneAdi { get; set; } = string.Empty;
        public string EczaneAdres { get; set; } = string.Empty;
        public string EczaneTelefon { get; set; } = string.Empty;

        // Alıcı (müşteri)
        public string MusteriAdSoyad { get; set; } = string.Empty;
        public string MusteriEposta { get; set; } = string.Empty;
        public string AdresBasligi { get; set; } = string.Empty;
        public string TeslimatAdresi { get; set; } = string.Empty;

        public List<SiparisKalemSatiri> Satirlar { get; set; } = new();

        // Fiyatlar KDV dahildir
        public decimal KdvOrani { get; set; }
        public decimal KdvHaricToplam { get; set; }
        public decimal KdvTutari { get; set; }
        public decimal GenelToplam { get; set; }
    }
}