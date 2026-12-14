using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FarmaGo.ViewModels
{
    public class AdminKategoriSatiri
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public int IlacSayisi { get; set; }
    }

    public class AdminIlacSatiri
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string KategoriAdi { get; set; } = string.Empty;
        public decimal Fiyat { get; set; }
        public bool ReceteGerekliMi { get; set; }
        public string? GorselYolu { get; set; }

        // Kaç eczanede kayıtlı
        public int EczaneSayisi { get; set; }
    }

    // Admin ilaç ekleme / düzenleme formu
    public class AdminIlacFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "İlaç adı zorunludur.")]
        [StringLength(100, ErrorMessage = "İlaç adı en fazla 100 karakter olabilir.")]
        [Display(Name = "İlaç adı")]
        public string Ad { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
        [Display(Name = "Açıklama")]
        public string? Aciklama { get; set; }
        [StringLength(100, ErrorMessage = "Etken madde en fazla 100 karakter olabilir.")]
        [Display(Name = "Etken madde (isteğe bağlı)")]
        public string? EtkenMadde { get; set; }

        [Required(ErrorMessage = "Fiyat zorunludur.")]
        [Display(Name = "Fiyat (₺)")]
        public string FiyatMetni { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir kategori seçin.")]
        [Display(Name = "Kategori")]
        public int KategoriId { get; set; }

        [Display(Name = "Reçete gerekli")]
        public bool ReceteGerekliMi { get; set; }

        // Yeni yüklenecek fotoğraf (isteğe bağlı)
        [Display(Name = "İlaç fotoğrafı (isteğe bağlı)")]
        public IFormFile? Gorsel { get; set; }

        // Şu an kayıtlı fotoğraf (sadece ekranda göstermek için)
        public string? MevcutGorsel { get; set; }

        [Display(Name = "Mevcut fotoğrafı kaldır")]
        public bool GorseliKaldir { get; set; }

        public List<SelectListItem> Kategoriler { get; set; } = new();
    }
}