using System.ComponentModel.DataAnnotations;
using FarmaGo.Models.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FarmaGo.ViewModels
{
    // Durum yazısı ve rengi tek yerden gelsin diye
    public static class ReceteDurumMetni
    {
        public static string Yazi(ReceteDurumu durum) => durum switch
        {
            ReceteDurumu.Beklemede => "Beklemede",
            ReceteDurumu.Inceleniyor => "İnceleniyor",
            ReceteDurumu.Onaylandi => "Onaylandı",
            ReceteDurumu.Reddedildi => "Reddedildi",
            ReceteDurumu.Kullanildi => "Kullanıldı",
            _ => ""
        };

        public static string Renk(ReceteDurumu durum) => durum switch
        {
            ReceteDurumu.Beklemede => "bg-secondary",
            ReceteDurumu.Inceleniyor => "bg-info text-dark",
            ReceteDurumu.Onaylandi => "bg-success",
            ReceteDurumu.Reddedildi => "bg-danger",
            ReceteDurumu.Kullanildi => "bg-dark",
            _ => "bg-secondary"
        };
    }

    public class ReceteYukleViewModel
    {
        [Required(ErrorMessage = "Lütfen bir dosya seç.")]
        [Display(Name = "Reçete dosyası (PDF, JPG veya PNG, en fazla 5 MB)")]
        public IFormFile? Dosya { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Lütfen reçetenin gönderileceği eczaneyi seç.")]
        [Display(Name = "Eczane")]
        public int EczaneId { get; set; }

        public List<SelectListItem> Eczaneler { get; set; } = new();
    }

    // Reçetelerim listesindeki satır
    public class ReceteSatiri
    {
        public int Id { get; set; }
        public DateTime Tarih { get; set; }
        public string EczaneAdi { get; set; } = string.Empty;
        public string? OrijinalDosyaAdi { get; set; }
        public string? ReceteKodu { get; set; }
        public bool DosyaVar { get; set; }
        public bool IlacListesiVar { get; set; }
        public string? EczaciNotu { get; set; }
        public ReceteDurumu Durum { get; set; }

        public string DurumYazisi => ReceteDurumMetni.Yazi(Durum);
        public string DurumRenk => ReceteDurumMetni.Renk(Durum);
    }

    // Reçetedeki ilaç satırı
    public class ReceteIlacSatiri
    {
        public string IlacAdi { get; set; } = string.Empty;
        public int Adet { get; set; }
    }

    // Reçetedeki ilaçların hepsinin (ya da bir kısmının) bulunduğu eczane
    public class UygunEczaneSatiri
    {
        public int EczaneId { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string AcikAdres { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public double UzaklikKm { get; set; }

        // true ise reçetedeki tüm ilaçlar yeterli sayıda var
        public bool TumuMevcut { get; set; }
        public List<string> Eksikler { get; set; } = new();
    }

    public class ReceteDetayViewModel
    {
        public int Id { get; set; }
        public DateTime Tarih { get; set; }
        public ReceteDurumu Durum { get; set; }
        public string? ReceteKodu { get; set; }
        public string? OrijinalDosyaAdi { get; set; }
        public bool DosyaVar { get; set; }
        public string? EczaciNotu { get; set; }

        public List<ReceteIlacSatiri> Ilaclar { get; set; } = new();
        public List<UygunEczaneSatiri> Eczaneler { get; set; } = new();

        // Uzaklığın hesaplandığı konum
        public double Enlem { get; set; }
        public double Boylam { get; set; }
        public bool DemoKonum { get; set; }

        public string DurumYazisi => ReceteDurumMetni.Yazi(Durum);
        public string DurumRenk => ReceteDurumMetni.Renk(Durum);
    }
}