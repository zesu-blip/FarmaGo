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

        (bool Basarili, string Mesaj, int ReceteId) KodlaOlustur(string musteriId, string? kod);
        (bool Basarili, string Mesaj, int ReceteId) QrIleOlustur(string musteriId, IFormFile? dosya);
        ReceteDetayViewModel? Detay(string musteriId, int receteId, double? enlem, double? boylam);
        (bool Basarili, string Mesaj) SepeteAktar(string musteriId, int receteId, int eczaneId);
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
        private readonly IReceteDogrulayici _dogrulayici;
        private readonly IQrOkuyucu _qrOkuyucu;
        private readonly ISepetServisi _sepetServisi;

        public ReceteServisi(FarmaGoDbContext db,
                             IWebHostEnvironment env,
                             IReceteDogrulayici dogrulayici,
                             IQrOkuyucu qrOkuyucu,
                             ISepetServisi sepetServisi)
        {
            _db = db;
            _env = env;
            _dogrulayici = dogrulayici;
            _qrOkuyucu = qrOkuyucu;
            _sepetServisi = sepetServisi;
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

        // ---------- DOSYA İLE YÜKLEME ----------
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
                .Include(r => r.Detaylar)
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
                IlacListesiVar = r.Detaylar.Any(),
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

        // ---------- KOD İLE EKLEME (DEMO) ----------
        public (bool Basarili, string Mesaj, int ReceteId) KodlaOlustur(string musteriId, string? kod)
        {
            if (string.IsNullOrWhiteSpace(kod))
                return (false, "Lütfen reçete kodunu yaz.", 0);

            var duz = kod.Trim().ToUpperInvariant();
            if (duz.Length > 50)
                return (false, "Reçete kodu çok uzun.", 0);

            var sonuc = _dogrulayici.Dogrula(duz);
            if (!sonuc.Gecerli)
                return (false, sonuc.Mesaj ?? "Reçete kodu doğrulanamadı.", 0);

            // Her reçete kodu bir kez kullanılabilir
            if (_db.Receteler.Any(r => r.ReceteKodu == duz))
                return (false, "Bu reçete kodu daha önce kullanılmış.", 0);

            var adlar = sonuc.Ilaclar.Select(i => i.IlacAdi).ToList();
            var ilaclar = _db.Ilaclar.Where(i => adlar.Contains(i.Ad)).ToList();

            var recete = new Recete
            {
                MusteriId = musteriId,
                ReceteKodu = duz,
                Durum = ReceteDurumu.Onaylandi,
                EczaciNotu = "Reçete kodu doğrulandı (demo)."
            };

            foreach (var satir in sonuc.Ilaclar)
            {
                var ilac = ilaclar.FirstOrDefault(i => i.Ad == satir.IlacAdi);
                if (ilac == null)
                    return (false, $"{satir.IlacAdi} sistemde kayıtlı değil.", 0);

                recete.Detaylar.Add(new ReceteDetayi { IlacId = ilac.Id, Adet = satir.Adet });
            }

            _db.Receteler.Add(recete);
            _db.SaveChanges();

            return (true, "Reçete doğrulandı ve hesabına eklendi.", recete.Id);
        }

        // ---------- QR İLE EKLEME (DEMO) ----------
        public (bool Basarili, string Mesaj, int ReceteId) QrIleOlustur(string musteriId, IFormFile? dosya)
        {
            if (dosya == null || dosya.Length == 0)
                return (false, "Lütfen bir QR görüntüsü seç.", 0);

            if (dosya.Length > MaksBoyut)
                return (false, "Dosya en fazla 5 MB olabilir.", 0);

            var uzanti = Path.GetExtension(dosya.FileName).ToLowerInvariant();
            if (uzanti != ".jpg" && uzanti != ".jpeg" && uzanti != ".png")
                return (false, "QR görüntüsü JPG ya da PNG olmalı.", 0);

            if (!IcerikGecerliMi(dosya, uzanti))
                return (false, "Dosyanın içeriği seçilen türle uyuşmuyor.", 0);

            string? kod;
            using (var akis = dosya.OpenReadStream())
            {
                kod = _qrOkuyucu.Oku(akis);
            }

            if (string.IsNullOrWhiteSpace(kod))
                return (false, "Görüntüde okunabilir bir QR kod bulunamadı.", 0);

            // QR'dan çıkan kod, elle girilen kod gibi doğrulanır
            return KodlaOlustur(musteriId, kod);
        }

        // ---------- REÇETE DETAYI ----------
        public ReceteDetayViewModel? Detay(string musteriId, int receteId, double? enlem, double? boylam)
        {
            // Sadece kendi reçetesini görebilir
            var recete = _db.Receteler
                .Include(r => r.Detaylar)
                    .ThenInclude(d => d.Ilac)
                .FirstOrDefault(r => r.Id == receteId && r.MusteriId == musteriId);

            if (recete == null) return null;

            bool demo = !enlem.HasValue || !boylam.HasValue;
            double kullaniciEnlem = enlem ?? Konum.DemoEnlem;
            double kullaniciBoylam = boylam ?? Konum.DemoBoylam;

            var model = new ReceteDetayViewModel
            {
                Id = recete.Id,
                Tarih = recete.OlusturmaTarihi,
                Durum = recete.Durum,
                ReceteKodu = recete.ReceteKodu,
                OrijinalDosyaAdi = recete.OrijinalDosyaAdi,
                DosyaVar = !string.IsNullOrEmpty(recete.DosyaYolu),
                EczaciNotu = recete.EczaciNotu,
                Enlem = kullaniciEnlem,
                Boylam = kullaniciBoylam,
                DemoKonum = demo,
                Ilaclar = recete.Detaylar.Select(d => new ReceteIlacSatiri
                {
                    IlacAdi = d.Ilac?.Ad ?? "",
                    Adet = d.Adet
                }).ToList()
            };

            // Reçete onaylıysa ve ilaç listesi varsa, uygun eczaneleri hesapla
            if (recete.Durum == ReceteDurumu.Onaylandi && recete.Detaylar.Any())
            {
                var eczaneler = _db.Eczaneler.Include(e => e.Stoklar).ToList();

                model.Eczaneler = eczaneler.Select(e =>
                {
                    // Bu eczanede yeterli olmayan ilaçlar
                    var eksikler = recete.Detaylar
                        .Where(d =>
                        {
                            var stok = e.Stoklar.FirstOrDefault(s => s.IlacId == d.IlacId);
                            return stok == null || stok.Miktar < d.Adet;
                        })
                        .Select(d => d.Ilac?.Ad ?? "")
                        .ToList();

                    return new UygunEczaneSatiri
                    {
                        EczaneId = e.Id,
                        Ad = e.Ad,
                        AcikAdres = e.AcikAdres,
                        Telefon = e.Telefon,
                        UzaklikKm = Konum.MesafeKm(kullaniciEnlem, kullaniciBoylam, e.Enlem, e.Boylam),
                        TumuMevcut = !eksikler.Any(),
                        Eksikler = eksikler
                    };
                })
                // Önce hepsi mevcut olanlar, kendi içinde en yakın önce
                .OrderByDescending(e => e.TumuMevcut)
                .ThenBy(e => e.UzaklikKm)
                .ToList();
            }

            return model;
        }

        // ---------- REÇETEYİ SEPETE AKTAR ----------
        public (bool Basarili, string Mesaj) SepeteAktar(string musteriId, int receteId, int eczaneId)
        {
            var recete = _db.Receteler
                .Include(r => r.Detaylar)
                    .ThenInclude(d => d.Ilac)
                .FirstOrDefault(r => r.Id == receteId && r.MusteriId == musteriId);

            if (recete == null)
                return (false, "Reçete bulunamadı.");

            if (recete.Durum != ReceteDurumu.Onaylandi || !recete.Detaylar.Any())
                return (false, "Bu reçete henüz siparişe uygun değil.");

            // Önce bu eczanede her şey yeterli mi bak
            var stoklar = _db.Stoklar.Where(s => s.EczaneId == eczaneId).ToList();
            foreach (var d in recete.Detaylar)
            {
                var stok = stoklar.FirstOrDefault(s => s.IlacId == d.IlacId);
                if (stok == null || stok.Miktar < d.Adet)
                    return (false, $"{d.Ilac?.Ad} bu eczanede yeterli değil.");
            }

            // Sepet bu reçeteye göre yeniden doldurulur
            _sepetServisi.Bosalt();

            foreach (var d in recete.Detaylar)
            {
                // Ekle her çağrıda 1 adet ekler
                for (int i = 0; i < d.Adet; i++)
                {
                    var (basarili, mesaj) = _sepetServisi.Ekle(eczaneId, d.IlacId);
                    if (!basarili)
                    {
                        _sepetServisi.Bosalt();
                        return (false, mesaj);
                    }
                }
            }

            return (true, "Reçetedeki ilaçlar sepetine eklendi.");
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