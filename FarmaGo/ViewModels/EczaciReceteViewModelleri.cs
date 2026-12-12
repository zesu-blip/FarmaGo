using FarmaGo.Models.Enums;

namespace FarmaGo.ViewModels
{
    // Eczacının reçete listesindeki satır
    public class EczaciReceteSatiri
    {
        public int Id { get; set; }
        public DateTime Tarih { get; set; }
        public string MusteriAdSoyad { get; set; } = string.Empty;
        public string? OrijinalDosyaAdi { get; set; }
        public bool DosyaVar { get; set; }
        public ReceteDurumu Durum { get; set; }

        public bool KararBekliyor => Durum is ReceteDurumu.Beklemede or ReceteDurumu.Inceleniyor;
        public string DurumYazisi => ReceteDurumMetni.Yazi(Durum);
        public string DurumRenk => ReceteDurumMetni.Renk(Durum);
    }

    // Onay formundaki seçilebilir ilaç
    public class IlacSecenegi
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
    }

    public class EczaciReceteInceleViewModel
    {
        public int Id { get; set; }
        public DateTime Tarih { get; set; }
        public string MusteriAdSoyad { get; set; } = string.Empty;
        public string? OrijinalDosyaAdi { get; set; }
        public bool DosyaVar { get; set; }
        public ReceteDurumu Durum { get; set; }
        public string? EczaciNotu { get; set; }

        // Onay formu için tüm ilaçlar
        public List<IlacSecenegi> Ilaclar { get; set; } = new();

        // Onaylanmış reçetedeki ilaçlar
        public List<ReceteIlacSatiri> OnayliIlaclar { get; set; } = new();

        public bool KararBekliyor => Durum is ReceteDurumu.Beklemede or ReceteDurumu.Inceleniyor;
        public string DurumYazisi => ReceteDurumMetni.Yazi(Durum);
        public string DurumRenk => ReceteDurumMetni.Renk(Durum);
    }
}