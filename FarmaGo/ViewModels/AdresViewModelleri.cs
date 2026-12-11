using System.ComponentModel.DataAnnotations;
using FarmaGo.Models;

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

    // Sayfada hem adres listesi hem yeni adres formu var
    public class AdreslerViewModel
    {
        public List<Adres> Liste { get; set; } = new();
        public AdresViewModel Yeni { get; set; } = new();
    }
}