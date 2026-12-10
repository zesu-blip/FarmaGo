using System.ComponentModel.DataAnnotations.Schema;
using FarmaGo.Models.Enums;

namespace FarmaGo.Models
{
    public class Siparis : BaseEntity   // sipariş tarihi = OlusturmaTarihi
    {
        public string MusteriId { get; set; } = string.Empty;
        public Musteri? Musteri { get; set; }

        public int EczaneId { get; set; }
        public Eczane? Eczane { get; set; }

        public int AdresId { get; set; }
        public Adres? TeslimatAdresi { get; set; }

        public SiparisDurumu Durum { get; set; } = SiparisDurumu.Hazirlaniyor;

        [Column(TypeName = "decimal(18,2)")]
        public decimal ToplamTutar { get; set; }

        // Demo amaçlı tahmini teslimat zamanı
        public DateTime TahminiTeslimat { get; set; }

        public List<SiparisDetayi> Detaylar { get; set; } = new();
    }
}