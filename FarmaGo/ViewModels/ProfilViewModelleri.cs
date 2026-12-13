using System.ComponentModel.DataAnnotations;

namespace FarmaGo.ViewModels
{
    // Düzenlenebilen profil alanları
    public class ProfilGuncelleViewModel
    {
        [Required(ErrorMessage = "Ad zorunludur.")]
        [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
        [Display(Name = "Ad")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad zorunludur.")]
        [StringLength(50, ErrorMessage = "Soyad en fazla 50 karakter olabilir.")]
        [Display(Name = "Soyad")]
        public string Soyad { get; set; } = string.Empty;

        [RegularExpression(@"^[0-9 +()\-]{7,20}$", ErrorMessage = "Geçerli bir telefon numarası girin.")]
        [Display(Name = "Telefon (isteğe bağlı)")]
        public string? Telefon { get; set; }
    }

    // Hesabım sayfasının tamamı
    public class ProfilPanelViewModel
    {
        public ProfilGuncelleViewModel Form { get; set; } = new();

        public string Eposta { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;

        public bool MusteriMi { get; set; }
        public bool EczaciMi { get; set; }
        public bool AdminMi { get; set; }

        // Eczacının çalıştığı eczane
        public string? EczaneAdi { get; set; }

        // Müşteri özeti
        public int SiparisSayisi { get; set; }
        public int ReceteSayisi { get; set; }
        public int AdresSayisi { get; set; }
        public List<SiparisOzetSatiri> SonSiparisler { get; set; } = new();
    }

    public class SifreDegistirViewModel
    {
        [Required(ErrorMessage = "Mevcut şifre zorunludur.")]
        [DataType(DataType.Password)]
        [Display(Name = "Mevcut şifre")]
        public string MevcutSifre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yeni şifre zorunludur.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Yeni şifre en az 6 karakter olmalı.")]
        [DataType(DataType.Password)]
        [Display(Name = "Yeni şifre")]
        public string YeniSifre { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Compare("YeniSifre", ErrorMessage = "Şifreler aynı değil.")]
        [Display(Name = "Yeni şifre (tekrar)")]
        public string YeniSifreTekrar { get; set; } = string.Empty;
    }
}