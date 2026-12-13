using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FarmaGo.ViewModels
{
    // Kullanıcı listesindeki satır
    public class AdminKullaniciSatiri
    {
        public string Id { get; set; } = string.Empty;
        public string AdSoyad { get; set; } = string.Empty;
        public string Eposta { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public string? EczaneAdi { get; set; }
        public bool Aktif { get; set; }
        public bool KendisiMi { get; set; }

        public string RolRenk => Rol switch
        {
            "Admin" => "bg-dark",
            "Eczacı" => "bg-info text-dark",
            _ => "bg-secondary"
        };
    }

    // Yeni eczacı hesabı formu
    public class EczaciEkleViewModel
    {
        [Required(ErrorMessage = "Ad zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Ad")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Soyad")]
        public string Soyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        [Display(Name = "E-posta")]
        public string Eposta { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalı.")]
        [Display(Name = "Geçici şifre")]
        public string Sifre { get; set; } = string.Empty;

        [StringLength(30)]
        [Display(Name = "Diploma no (isteğe bağlı)")]
        public string? DiplomaNo { get; set; }

        // 0 = eczane atanmasın
        [Display(Name = "Eczane")]
        public int EczaneId { get; set; }

        public List<SelectListItem> Eczaneler { get; set; } = new();
    }
}