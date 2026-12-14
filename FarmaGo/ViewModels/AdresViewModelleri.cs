using System.ComponentModel.DataAnnotations;

namespace FarmaGo.ViewModels
{
    public class AdresViewModel
    {
        [Required(ErrorMessage = "Adres başlığı zorunludur.")]
        [StringLength(50, ErrorMessage = "Başlık en fazla 50 karakter olabilir.")]
        [Display(Name = "Başlık (Ev, İş...)")]
        public string Baslik { get; set; } = string.Empty;

        [Required(ErrorMessage = "Adres zorunludur.")]
        [StringLength(300, ErrorMessage = "Adres en fazla 300 karakter olabilir.")]
        [Display(Name = "Açık adres")]
        public string AcikAdres { get; set; } = string.Empty;
    }

    // Düzenleme formu: aynı alanlar + hangi adres olduğu
    public class AdresDuzenleViewModel : AdresViewModel
    {
        public int Id { get; set; }
    }

    // Listedeki adres satırı
    public class AdresSatiri
    {
        public int Id { get; set; }
        public string Baslik { get; set; } = string.Empty;
        public string AcikAdres { get; set; } = string.Empty;

        // true ise düzenlenemez ve silinemez
        public bool SiparisteKullanildi { get; set; }
    }

    // Sayfada hem adres listesi hem yeni adres formu var
    public class AdreslerViewModel
    {
        public List<AdresSatiri> Liste { get; set; } = new();
        public AdresViewModel Yeni { get; set; } = new();
    }
}