using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FarmaGo.ViewModels
{
    public class IlacEkleViewModel
    {
        [Required(ErrorMessage = "İlaç adı zorunludur.")]
        [StringLength(100, ErrorMessage = "İlaç adı en fazla 100 karakter olabilir.")]
        [Display(Name = "İlaç adı")]
        public string Ad { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
        [Display(Name = "Açıklama")]
        public string? Aciklama { get; set; }

        // Fiyatı metin olarak alıyoruz, kendimiz sayıya çeviriyoruz
        [Required(ErrorMessage = "Fiyat zorunludur.")]
        [Display(Name = "Fiyat (₺)")]
        public string FiyatMetni { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir kategori seçin.")]
        [Display(Name = "Kategori")]
        public int KategoriId { get; set; }

        [Display(Name = "Reçete gerekli")]
        public bool ReceteGerekliMi { get; set; }

        [Range(0, 100000, ErrorMessage = "Stok 0 ile 100000 arasında olmalı.")]
        [Display(Name = "Başlangıç stoğu")]
        public int BaslangicStok { get; set; }

        [Range(0, 1000, ErrorMessage = "Kritik seviye 0 ile 1000 arasında olmalı.")]
        [Display(Name = "Kritik stok seviyesi")]
        public int KritikSeviye { get; set; } = 10;

        // Kategori açılır listesi için
        public List<SelectListItem> Kategoriler { get; set; } = new();
    }
}