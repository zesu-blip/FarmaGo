using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FarmaGo.ViewModels
{
    // Eczacının kendi eczane bilgileri formu
    public class EczaciEczaneViewModel
    {
        // Sadece gösterilir, eczacı değiştiremez
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Adres zorunludur.")]
        [StringLength(300, ErrorMessage = "Adres en fazla 300 karakter olabilir.")]
        [Display(Name = "Açık adres")]
        public string AcikAdres { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon zorunludur.")]
        [StringLength(30, ErrorMessage = "Telefon en fazla 30 karakter olabilir.")]
        [Display(Name = "Telefon")]
        public string Telefon { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enlem zorunludur.")]
        [Display(Name = "Enlem")]
        public string EnlemMetni { get; set; } = string.Empty;

        [Required(ErrorMessage = "Boylam zorunludur.")]
        [Display(Name = "Boylam")]
        public string BoylamMetni { get; set; } = string.Empty;
    }

    // Kataloğdan seçerek stoğa ekleme formu
    public class KatalogdanEkleViewModel
    {
        // null ise eczacının bağlı olduğu bir eczane yok demektir
        public string? EczaneAdi { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir ürün seç.")]
        [Display(Name = "Ürün")]
        public int IlacId { get; set; }

        [Range(0, 100000, ErrorMessage = "Stok 0 ile 100000 arasında olmalı.")]
        [Display(Name = "Başlangıç stoğu")]
        public int BaslangicStok { get; set; }

        [Range(0, 1000, ErrorMessage = "Kritik seviye 0 ile 1000 arasında olmalı.")]
        [Display(Name = "Kritik stok seviyesi")]
        public int KritikSeviye { get; set; } = 10;

        // Eczanenin stoğunda henüz olmayan ürünler
        public List<SelectListItem> Ilaclar { get; set; } = new();
    }
}