using FarmaGo.Models.Enums;

namespace FarmaGo.Models
{
    public class Recete : BaseEntity
    {
        public string MusteriId { get; set; } = string.Empty;
        public Musteri? Musteri { get; set; }

        // Reçetenin incelenmesi için gönderildiği eczane
        public int? EczaneId { get; set; }
        public Eczane? Eczane { get; set; }

        // Kullanıcı ya kod girer ya da dosya yükler, o yüzden ikisi de boş olabilir (?)
        public string? ReceteKodu { get; set; }

        // Diskte saklanan (rastgele üretilen) dosya adı
        public string? DosyaYolu { get; set; }

        // Kullanıcının yüklediği dosyanın asıl adı (sadece göstermek için)
        public string? OrijinalDosyaAdi { get; set; }

        public ReceteDurumu Durum { get; set; } = ReceteDurumu.Beklemede;

        // Eczacının notu ya da red nedeni
        public string? EczaciNotu { get; set; }

        // Reçetedeki ilaçlar
        public List<ReceteDetayi> Detaylar { get; set; } = new();

        // Eczacı reçeteyi açınca Beklemede -> İnceleniyor olur
        public bool IncelemeyeAl()
        {
            if (Durum != ReceteDurumu.Beklemede) return false;
            Durum = ReceteDurumu.Inceleniyor;
            return true;
        }

        // Karar verilmiş reçetenin durumu bir daha değişmez
        public bool Onayla(string? not)
        {
            if (Durum is ReceteDurumu.Onaylandi or ReceteDurumu.Reddedildi) return false;
            Durum = ReceteDurumu.Onaylandi;
            EczaciNotu = not;
            return true;
        }

        public bool Reddet(string neden)
        {
            if (Durum is ReceteDurumu.Onaylandi or ReceteDurumu.Reddedildi) return false;
            Durum = ReceteDurumu.Reddedildi;
            EczaciNotu = neden;
            return true;
        }
    }
}