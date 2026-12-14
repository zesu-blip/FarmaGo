namespace FarmaGo.ViewModels
{
    // Detay sayfasında listelenen her eczane satırı
    public class EczaneStokSatiri
    {
        public int EczaneId { get; set; }
        public string EczaneAdi { get; set; } = string.Empty;
        public string AcikAdres { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;

        public bool StoktaVar { get; set; }
        public bool AzKaldi { get; set; }

        public string StokYazisi => !StoktaVar ? "Stokta yok" : AzKaldi ? "Az kaldı" : "Stokta var";
        public string StokRenk => !StoktaVar ? "bg-danger" : AzKaldi ? "bg-warning text-dark" : "bg-success";
    }

    // Alternatif ya da benzer ilaç kartı
    public class AlternatifIlacSatiri
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public decimal Fiyat { get; set; }
        public bool ReceteGerekliMi { get; set; }
        public string? GorselYolu { get; set; }

        public bool StoktaVar { get; set; }
        public bool AzKaldi { get; set; }

        public string StokYazisi => !StoktaVar ? "Stokta yok" : AzKaldi ? "Az kaldı" : "Stokta var";
        public string StokRenk => !StoktaVar ? "bg-danger" : AzKaldi ? "bg-warning text-dark" : "bg-success";
    }

    public class IlacDetayViewModel
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string? Aciklama { get; set; }
        public string? EtkenMadde { get; set; }
        public decimal Fiyat { get; set; }
        public bool ReceteGerekliMi { get; set; }
        public string KategoriAdi { get; set; } = string.Empty;
        public string? GorselYolu { get; set; }

        public List<EczaneStokSatiri> Eczaneler { get; set; } = new();

        public List<AlternatifIlacSatiri> Alternatifler { get; set; } = new();

        // true: alternatifler aynı etken maddeli ilaçlar, false: aynı kategoriden benzer ürünler
        public bool AlternatifEtkenMaddeli { get; set; }

        public bool HicbirEczanedeYok => !Eczaneler.Any(e => e.StoktaVar);
    }
}