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

        // Durumu bir sonraki aşamaya geçirir. Geri gidilemez, aşama atlanamaz.
        // Geçiş yapıldıysa true, sipariş zaten teslim edilmişse false döner.
        public bool SonrakiAsamayaGec()
        {
            switch (Durum)
            {
                case SiparisDurumu.Hazirlaniyor:
                    Durum = SiparisDurumu.KuryeyeVerildi;
                    return true;
                case SiparisDurumu.KuryeyeVerildi:
                    Durum = SiparisDurumu.TeslimEdildi;
                    return true;
                default:
                    return false;
            }
        }
    }
}