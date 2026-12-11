using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FarmaGo.ViewModels
{
    public class IlacDuzenleViewModel
    {
        // Hangi stok satırının (ve dolayısıyla ilacın) düzenlendiğini belirler
        public int StokId { get; set; }

        // Sadece ekranda gösterilir, değiştirilemez
        public string IlacAdi { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
        [Display(Name = "Açıklama")]
        public string? Aciklama { get; set; }

        [Required(ErrorMessage = "Fiyat zorunludur.")]
        [Display(Name = "Fiyat (₺)")]
        public string FiyatMetni { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir kategori seçin.")]
        [Display(Name = "Kategori")]
        public int KategoriId { get; set; }

        [Display(Name = "Reçete gerekli")]
        public bool ReceteGerekliMi { get; set; }

        [Range(0, 1000, ErrorMessage = "Kritik seviye 0 ile 1000 arasında olmalı.")]
        [Display(Name = "Kritik stok seviyesi")]
        public int KritikSeviye { get; set; }

        public List<SelectListItem> Kategoriler { get; set; } = new();
    }
}