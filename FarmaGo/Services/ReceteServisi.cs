using FarmaGo.Data;
using FarmaGo.Models;
using FarmaGo.Models.Enums;
using FarmaGo.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FarmaGo.Services
{
    // Diskteki dosyanın yolu ve türü
    public record DosyaBilgisi(string Yol, string IcerikTuru);

    public interface IReceteServisi
    {
        ReceteYukleViewModel FormuHazirla();
        (bool Basarili, string Mesaj) Yukle(string musteriId, ReceteYukleViewModel model);
        List<ReceteSatiri> Listele(string musteriId);
        DosyaBilgisi? DosyaBilgisiGetir(string kullaniciId, bool admin, int receteId);
    }

    public class ReceteServisi : IReceteServisi
    {
        private const long MaksBoyut = 5 * 1024 * 1024; // 5 MB

        // Kabul edilen uzantılar ve türleri
        private static readonly Dictionary<string, string> IzinliTurler = new()
        {
            { ".pdf", "application/pdf" },
            { ".jpg", "image/jpeg" },
            { ".jpeg", "image/jpeg" },
            { ".png", "image/png" }
        };

        private readonly FarmaGoDbContext _db;
        private readonly IWebHostEnvironment _env;

        public ReceteServisi(FarmaGoDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        // Herkese açık wwwroot'un DIŞINDA, özel klasör
        private string Klasor => Path.Combine(_env.ContentRootPath, "App_Data", "receteler");

        public ReceteYukleViewModel FormuHazirla()
        {
            return new ReceteYukleViewModel
            {
                Eczaneler = _db.Eczaneler
                    .OrderBy(e => e.Ad)
                    .Select(e => new SelectListItem { Value = e.Id.ToString(), Text = e.Ad })
                    .ToList()
            };
        }

        public (bool Basarili, string Mesaj) Yukle(string musteriId, ReceteYukleViewModel model)
        {
            var dosya = model.Dosya;
            if (dosya == null || dosya.Length == 0)
                return (false, "Lütfen bir dosya seç.");

            if (dosya.Length > MaksBoyut)
                return (false, "Dosya en fazla 5 MB olabilir.");

            var uzanti = Path.GetExtension(dosya.FileName).ToLowerInvariant();
            if (!IzinliTurler.ContainsKey(uzanti))
                return (false, "Sadece PDF, JPG ve PNG dosyaları yükleyebilirsin.");

            // Uzantıya değil, dosyanın gerçek içeriğine de bak
            if (!IcerikGecerliMi(dosya, uzanti))
                return (false, "Dosyanın içeriği seçilen türle uyuşmuyor.");

            if (!_db.Eczaneler.Any(e => e.Id == model.EczaneId))
                return (false, "Seçilen eczane bulunamadı.");

            // Dosyayı rastgele bir adla kaydet, kullanıcının verdiği ad diske yazılmaz
            Directory.CreateDirectory(Klasor);
            var kayitAdi = Guid.NewGuid().ToString("N") + uzanti;

            using (var akis = new FileStream(Path.Combine(Klasor, kayitAdi), FileMode.Create))
            {
                dosya.CopyTo(akis);
            }

            var orijinalAd = Path.GetFileName(dosya.FileName);
            if (orijinalAd.Length > 150) orijinalAd = orijinalAd.Substring(0, 150);

            _db.Receteler.Add(new Recete
            {
                MusteriId = musteriId,
                EczaneId = model.EczaneId,
                DosyaYolu = kayitAdi,
                OrijinalDosyaAdi = orijinalAd,
                Durum = ReceteDurumu.Beklemede
            });
            _db.SaveChanges();

            return (true, "Reçeten yüklendi. Eczacı incelemesi bekleniyor.");
        }

        public List<ReceteSatiri> Listele(string musteriId)
        {
            var receteler = _db.Receteler
                .Include(r => r.Eczane)
                .Where(r => r.MusteriId == musteriId)
                .OrderByDescending(r => r.OlusturmaTarihi)
                .ToList();

            return receteler.Select(r => new ReceteSatiri
            {
                Id = r.Id,
                Tarih = r.OlusturmaTarihi,
                EczaneAdi = r.Eczane?.Ad ?? "",
                OrijinalDosyaAdi = r.OrijinalDosyaAdi,
                ReceteKodu = r.ReceteKodu,
                DosyaVar = !string.IsNullOrEmpty(r.DosyaYolu),
                EczaciNotu = r.EczaciNotu,
                Durum = r.Durum
            }).ToList();
        }

        // Dosyayı sadece sahibi, reçetenin gönderildiği eczanenin eczacısı ve admin görebilir
        public DosyaBilgisi? DosyaBilgisiGetir(string kullaniciId, bool admin, int receteId)
        {
            var recete = _db.Receteler
                .Include(r => r.Eczane)
                .FirstOrDefault(r => r.Id == receteId);

            if (recete == null || string.IsNullOrEmpty(recete.DosyaYolu))
                return null;

            bool sahibi = recete.MusteriId == kullaniciId;
            bool eczacisi = recete.Eczane != null && recete.Eczane.EczaciId == kullaniciId;

            if (!sahibi && !eczacisi && !admin)
                return null;

            // Sadece dosya adı kısmını kullan, klasör dışına çıkılamasın
            var yol = Path.Combine(Klasor, Path.GetFileName(recete.DosyaYolu));
            if (!File.Exists(yol)) return null;

            var uzanti = Path.GetExtension(yol).ToLowerInvariant();
            if (!IzinliTurler.TryGetValue(uzanti, out var icerikTuru)) return null;

            return new DosyaBilgisi(yol, icerikTuru);
        }

        // Dosyanın ilk baytlarına bakarak gerçekten PDF/JPG/PNG olup olmadığını kontrol eder
        private static bool IcerikGecerliMi(IFormFile dosya, string uzanti)
        {
            var baslik = new byte[8];
            int okunan;
            using (var akis = dosya.OpenReadStream())
            {
                okunan = akis.Read(baslik, 0, baslik.Length);
            }

            return uzanti switch
            {
                ".pdf" => okunan >= 4 && baslik[0] == 0x25 && baslik[1] == 0x50 && baslik[2] == 0x44 && baslik[3] == 0x46,
                ".jpg" or ".jpeg" => okunan >= 3 && baslik[0] == 0xFF && baslik[1] == 0xD8 && baslik[2] == 0xFF,
                ".png" => okunan >= 8 && baslik[0] == 0x89 && baslik[1] == 0x50 && baslik[2] == 0x4E && baslik[3] == 0x47
                          && baslik[4] == 0x0D && baslik[5] == 0x0A && baslik[6] == 0x1A && baslik[7] == 0x0A,
                _ => false
            };
        }
    }
}