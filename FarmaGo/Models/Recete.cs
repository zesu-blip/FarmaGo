using FarmaGo.Models.Enums;

namespace FarmaGo.Models
{
    public class Recete : BaseEntity
    {
        public string MusteriId { get; set; } = string.Empty;
        public Musteri? Musteri { get; set; }

        // Kullanıcı ya kod girer ya da dosya yükler, o yüzden ikisi de boş olabilir (?)
        public string? ReceteKodu { get; set; }
        public string? DosyaYolu { get; set; }

        public ReceteDurumu Durum { get; set; } = ReceteDurumu.Beklemede;

        // Reçetedeki ilaçlar
        public List<ReceteDetayi> Detaylar { get; set; } = new();
    }
}