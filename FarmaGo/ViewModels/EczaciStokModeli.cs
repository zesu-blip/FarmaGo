namespace FarmaGo.ViewModels
{
    public class StokSatiri
    {
        public int StokId { get; set; }
        public string IlacAdi { get; set; } = string.Empty;
        public int Miktar { get; set; }
        public int KritikSeviye { get; set; }
        public bool Kritik { get; set; }   // az kaldı
        public bool Tukendi { get; set; }  // sıfır
    }

    public class EczaciStokViewModel
    {
        // null ise eczacının bağlı olduğu bir eczane yok demektir
        public string? EczaneAdi { get; set; }
        public List<StokSatiri> Stoklar { get; set; } = new();

        public int DikkatSayisi => Stoklar.Count(s => s.Kritik || s.Tukendi);
    }
}