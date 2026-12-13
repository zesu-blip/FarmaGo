using FarmaGo.Data;
using FarmaGo.Models;
using FarmaGo.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FarmaGo.Services
{
    public interface IAdminKullaniciServisi
    {
        List<AdminKullaniciSatiri> Listele(string adminId);
        EczaciEkleViewModel EczaciFormuHazirla();
        Task<(bool Basarili, string Mesaj)> EczaciOlusturAsync(EczaciEkleViewModel model);
        Task<(bool Basarili, string Mesaj)> DurumDegistirAsync(string adminId, string hedefId);
    }

    public class AdminKullaniciServisi : IAdminKullaniciServisi
    {
        private readonly FarmaGoDbContext _db;
        private readonly UserManager<Kullanici> _kullaniciYoneticisi;

        public AdminKullaniciServisi(FarmaGoDbContext db, UserManager<Kullanici> kullaniciYoneticisi)
        {
            _db = db;
            _kullaniciYoneticisi = kullaniciYoneticisi;
        }

        public List<AdminKullaniciSatiri> Listele(string adminId)
        {
            var kullanicilar = _db.Users.ToList();

            // Kullanıcı -> rol adı eşleşmeleri tek sorguda
            var roller = (from kr in _db.UserRoles
                          join r in _db.Roles on kr.RoleId equals r.Id
                          select new { kr.UserId, RolAdi = r.Name })
                         .ToList()
                         .GroupBy(x => x.UserId)
                         .ToDictionary(g => g.Key, g => g.First().RolAdi);

            // Eczacı -> eczane adı eşleşmeleri
            var eczaneler = _db.Eczaneler
                .Where(e => e.EczaciId != null)
                .ToList()
                .ToDictionary(e => e.EczaciId!, e => e.Ad);

            return kullanicilar
                .Select(k =>
                {
                    roller.TryGetValue(k.Id, out var rolAdi);
                    eczaneler.TryGetValue(k.Id, out var eczaneAdi);

                    return new AdminKullaniciSatiri
                    {
                        Id = k.Id,
                        AdSoyad = k.AdSoyad,
                        Eposta = k.Email ?? "",
                        Rol = RolYazisi(rolAdi),
                        EczaneAdi = eczaneAdi,
                        Aktif = !(k.LockoutEnd.HasValue && k.LockoutEnd > DateTimeOffset.UtcNow),
                        KendisiMi = k.Id == adminId
                    };
                })
                .OrderBy(s => s.Rol)
                .ThenBy(s => s.AdSoyad)
                .ToList();
        }

        public EczaciEkleViewModel EczaciFormuHazirla()
        {
            return new EczaciEkleViewModel
            {
                // Henüz eczacısı olmayan eczaneler
                Eczaneler = _db.Eczaneler
                    .Where(e => e.EczaciId == null)
                    .OrderBy(e => e.Ad)
                    .Select(e => new SelectListItem { Value = e.Id.ToString(), Text = e.Ad })
                    .ToList()
            };
        }

        public async Task<(bool Basarili, string Mesaj)> EczaciOlusturAsync(EczaciEkleViewModel model)
        {
            // Eczane seçildiyse önce kontrol et, hesap oluştuktan sonra yarım kalmasın
            Eczane? eczane = null;
            if (model.EczaneId > 0)
            {
                eczane = _db.Eczaneler.FirstOrDefault(e => e.Id == model.EczaneId);
                if (eczane == null)
                    return (false, "Seçilen eczane bulunamadı.");
                if (eczane.EczaciId != null)
                    return (false, "Seçilen eczanenin zaten bir eczacısı var.");
            }

            var eposta = model.Eposta.Trim();
            var eczaci = new Eczaci
            {
                UserName = eposta,
                Email = eposta,
                Ad = model.Ad.Trim(),
                Soyad = model.Soyad.Trim(),
                DiplomaNo = string.IsNullOrWhiteSpace(model.DiplomaNo) ? null : model.DiplomaNo.Trim(),
                EmailConfirmed = true
            };

            var sonuc = await _kullaniciYoneticisi.CreateAsync(eczaci, model.Sifre);
            if (!sonuc.Succeeded)
                return (false, string.Join(" ", sonuc.Errors.Select(h => h.Description)));

            await _kullaniciYoneticisi.AddToRoleAsync(eczaci, "Eczaci");

            if (eczane != null)
            {
                eczane.EczaciId = eczaci.Id;
                await _db.SaveChangesAsync();
            }

            return (true, $"{eczaci.AdSoyad} için eczacı hesabı oluşturuldu.");
        }

        public async Task<(bool Basarili, string Mesaj)> DurumDegistirAsync(string adminId, string hedefId)
        {
            if (hedefId == adminId)
                return (false, "Kendi hesabını devre dışı bırakamazsın.");

            var kullanici = await _kullaniciYoneticisi.FindByIdAsync(hedefId);
            if (kullanici == null)
                return (false, "Kullanıcı bulunamadı.");

            bool kapali = kullanici.LockoutEnd.HasValue && kullanici.LockoutEnd > DateTimeOffset.UtcNow;

            if (kapali)
            {
                // Yeniden etkinleştir
                await _kullaniciYoneticisi.SetLockoutEndDateAsync(kullanici, null);
                await _kullaniciYoneticisi.ResetAccessFailedCountAsync(kullanici);
                return (true, $"{kullanici.AdSoyad} hesabı yeniden etkinleştirildi.");
            }

            // Devre dışı bırak: giriş yapamaz, açık oturumu da sona erer
            await _kullaniciYoneticisi.SetLockoutEnabledAsync(kullanici, true);
            await _kullaniciYoneticisi.SetLockoutEndDateAsync(kullanici, DateTimeOffset.MaxValue);
            await _kullaniciYoneticisi.UpdateSecurityStampAsync(kullanici);
            return (true, $"{kullanici.AdSoyad} hesabı devre dışı bırakıldı.");
        }

        private static string RolYazisi(string? rolAdi) => rolAdi switch
        {
            "Admin" => "Admin",
            "Eczaci" => "Eczacı",
            "Musteri" => "Müşteri",
            _ => "-"
        };
    }
}