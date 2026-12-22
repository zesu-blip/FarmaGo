
namespace FarmaGo.ViewModels
{
    public class OneCikanEczane
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string AcikAdres { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public int IlacCesidi { get; set; }
    }

    public class OneCikanUrun
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string KategoriAdi { get; set; } = string.Empty;
        public decimal Fiyat { get; set; }
        public string? GorselYolu { get; set; }
        public int StoktaBulunanEczaneSayisi { get; set; }
    }

    public class AnaSayfaViewModel
    {
        public List<OneCikanEczane> OneCikanEczaneler { get; set; } = new();
        public List<OneCikanUrun> OneCikanUrunler { get; set; } = new();

        public int IlacSayisi { get; set; }
        public int EczaneSayisi { get; set; }
    }
}
