using FarmaGo.Models;

namespace FarmaGo.ViewModels
{
    // Listede görünen tek bir ilaç satırı
    public class IlacListeSatiri
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string? Aciklama { get; set; }
        public decimal Fiyat { get; set; }
        public bool ReceteGerekliMi { get; set; }
        public string KategoriAdi { get; set; } = string.Empty;
        public string? GorselYolu { get; set; }

        // Stoğu olan eczane sayısı
        public int EczaneSayisi { get; set; }

        public bool StoktaVar { get; set; }
        public bool AzKaldi { get; set; }

        // Müşteri tam sayıyı değil sadece bu etiketi görür
        public string StokYazisi => !StoktaVar ? "Stokta yok" : AzKaldi ? "Az kaldı" : "Stokta var";
        public string StokRenk => !StoktaVar ? "bg-danger" : AzKaldi ? "bg-warning text-dark" : "bg-success";
    }

    // Sayfanın tamamı için gereken veriler
    public class IlacListeViewModel
    {
        public List<IlacListeSatiri> Ilaclar { get; set; } = new();
        public List<IlacKategorisi> Kategoriler { get; set; } = new();

        // Seçili filtreler
        public string? Arama { get; set; }
        public int? KategoriId { get; set; }
        public bool SadeceStokta { get; set; }

        // null: hepsi, true: sadece reçeteli, false: sadece reçetesiz
        public bool? ReceteGerekli { get; set; }

        public bool FiltreVar =>
            !string.IsNullOrWhiteSpace(Arama) || KategoriId.HasValue || SadeceStokta || ReceteGerekli.HasValue;
    }
}