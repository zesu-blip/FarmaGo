using FarmaGo.Data;
using FarmaGo.Models;
using FarmaGo.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FarmaGo.Services
{
    public interface IProfilServisi
    {
        Task<ProfilPanelViewModel?> GetirAsync(string kullaniciId);
        Task<(bool Basarili, string Mesaj)> GuncelleAsync(string kullaniciId, ProfilGuncelleViewModel form);
        Task<(bool Basarili, string Mesaj)> SifreDegistirAsync(string kullaniciId, SifreDegistirViewModel model);
    }

    public class ProfilServisi : IProfilServisi
    {
        private readonly FarmaGoDbContext _db;
        private readonly UserManager<Kullanici> _kullaniciYoneticisi;
        private readonly SignInManager<Kullanici> _girisYoneticisi;

        public ProfilServisi(FarmaGoDbContext db,
                             UserManager<Kullanici> kullaniciYoneticisi,
                             SignInManager<Kullanici> girisYoneticisi)
        {
            _db = db;
            _kullaniciYoneticisi = kullaniciYoneticisi;
            _girisYoneticisi = girisYoneticisi;
        }

        public async Task<ProfilPanelViewModel?> GetirAsync(string kullaniciId)
        {
            var kullanici = await _kullaniciYoneticisi.FindByIdAsync(kullaniciId);
            if (kullanici == null) return null;

            var roller = await _kullaniciYoneticisi.GetRolesAsync(kullanici);

            var model = new ProfilPanelViewModel
            {
                Form = new ProfilGuncelleViewModel
                {
                    Ad = kullanici.Ad,
                    Soyad = kullanici.Soyad,
                    Telefon = kullanici.PhoneNumber
                },
                Eposta = kullanici.Email ?? "",
                MusteriMi = roller.Contains("Musteri"),
                EczaciMi = roller.Contains("Eczaci"),
                AdminMi = roller.Contains("Admin")
            };

            model.Rol = model.AdminMi ? "Admin" : model.EczaciMi ? "Eczacı" : "Müşteri";

            if (model.MusteriMi)
            {
                model.SiparisSayisi = _db.Siparisler.Count(s => s.MusteriId == kullaniciId);
                model.ReceteSayisi = _db.Receteler.Count(r => r.MusteriId == kullaniciId);
                model.AdresSayisi = _db.Adresler.Count(a => a.MusteriId == kullaniciId);

                var sonSiparisler = _db.Siparisler
                    .Include(s => s.Eczane)
                    .Where(s => s.MusteriId == kullaniciId)
                    .OrderByDescending(s => s.OlusturmaTarihi)
                    .Take(3)
                    .ToList();

                model.SonSiparisler = sonSiparisler.Select(s => new SiparisOzetSatiri
                {
                    Id = s.Id,
                    Tarih = s.OlusturmaTarihi,
                    EczaneAdi = s.Eczane?.Ad ?? "",
                    Toplam = s.ToplamTutar,
                    Durum = s.Durum
                }).ToList();
            }

            if (model.EczaciMi)
            {
                model.EczaneAdi = _db.Eczaneler
                    .Where(e => e.EczaciId == kullaniciId)
                    .Select(e => e.Ad)
                    .FirstOrDefault();
            }

            return model;
        }

        public async Task<(bool Basarili, string Mesaj)> GuncelleAsync(string kullaniciId, ProfilGuncelleViewModel form)
        {
            var kullanici = await _kullaniciYoneticisi.FindByIdAsync(kullaniciId);
            if (kullanici == null)
                return (false, "Kullanıcı bulunamadı.");

            kullanici.Ad = form.Ad.Trim();
            kullanici.Soyad = form.Soyad.Trim();
            kullanici.PhoneNumber = string.IsNullOrWhiteSpace(form.Telefon) ? null : form.Telefon.Trim();

            var sonuc = await _kullaniciYoneticisi.UpdateAsync(kullanici);
            if (!sonuc.Succeeded)
                return (false, string.Join(" ", sonuc.Errors.Select(HataMetni)));

            return (true, "Profil bilgilerin güncellendi.");
        }

        public async Task<(bool Basarili, string Mesaj)> SifreDegistirAsync(string kullaniciId, SifreDegistirViewModel model)
        {
            var kullanici = await _kullaniciYoneticisi.FindByIdAsync(kullaniciId);
            if (kullanici == null)
                return (false, "Kullanıcı bulunamadı.");

            var sonuc = await _kullaniciYoneticisi.ChangePasswordAsync(kullanici, model.MevcutSifre, model.YeniSifre);
            if (!sonuc.Succeeded)
                return (false, string.Join(" ", sonuc.Errors.Select(HataMetni)));

            // Şifre değişince güvenlik damgası yenilenir, oturumu açık tutmak için tekrar giriş yaptır
            await _girisYoneticisi.RefreshSignInAsync(kullanici);
            return (true, "Şifren değiştirildi.");
        }

        // Identity'nin İngilizce hata mesajlarının yaygın olanlarını Türkçeye çevirir
        private static string HataMetni(IdentityError hata) => hata.Code switch
        {
            "PasswordMismatch" => "Mevcut şifren yanlış.",
            "PasswordTooShort" => "Yeni şifre en az 6 karakter olmalı.",
            "PasswordRequiresDigit" => "Yeni şifre en az bir rakam içermeli.",
            "PasswordRequiresLower" => "Yeni şifre en az bir küçük harf içermeli.",
            _ => hata.Description
        };
    }
}