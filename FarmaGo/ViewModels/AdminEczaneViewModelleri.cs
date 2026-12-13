using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FarmaGo.ViewModels
{
    // Admin eczane listesindeki satır
    public class AdminEczaneSatiri
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string AcikAdres { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string? EczaciAdi { get; set; }
        public int StokKalemSayisi { get; set; }
    }

    // Eczane ekleme / düzenleme formu
    public class EczaneFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Eczane adı zorunludur.")]
        [StringLength(100, ErrorMessage = "Eczane adı en fazla 100 karakter olabilir.")]
        [Display(Name = "Eczane adı")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Adres zorunludur.")]
        [StringLength(300, ErrorMessage = "Adres en fazla 300 karakter olabilir.")]
        [Display(Name = "Açık adres")]
        public string AcikAdres { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon zorunludur.")]
        [StringLength(30, ErrorMessage = "Telefon en fazla 30 karakter olabilir.")]
        [Display(Name = "Telefon")]
        public string Telefon { get; set; } = string.Empty;

        // Koordinatları metin olarak alıp kendimiz sayıya çeviriyoruz
        [Required(ErrorMessage = "Enlem zorunludur.")]
        [Display(Name = "Enlem")]
        public string EnlemMetni { get; set; } = string.Empty;

        [Required(ErrorMessage = "Boylam zorunludur.")]
        [Display(Name = "Boylam")]
        public string BoylamMetni { get; set; } = string.Empty;

        [Display(Name = "Eczacı")]
        public string? EczaciId { get; set; }

        public List<SelectListItem> Eczacilar { get; set; } = new();
    }
}