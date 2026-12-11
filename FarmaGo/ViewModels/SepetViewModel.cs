namespace FarmaGo.ViewModels
{
    public class SepetSatiri
    {
        public int IlacId { get; set; }
        public string IlacAdi { get; set; } = string.Empty;
        public decimal BirimFiyat { get; set; }
        public int Adet { get; set; }
        public bool ReceteGerekliMi { get; set; }

        public decimal AraToplam => BirimFiyat * Adet;
    }

    public class SepetViewModel
    {
        public int EczaneId { get; set; }
        public string? EczaneAdi { get; set; }
        public List<SepetSatiri> Satirlar { get; set; } = new();

        public decimal Toplam => Satirlar.Sum(s => s.AraToplam);
        public bool Bos => !Satirlar.Any();
        public bool ReceteGerekliVar => Satirlar.Any(s => s.ReceteGerekliMi);
    }
}