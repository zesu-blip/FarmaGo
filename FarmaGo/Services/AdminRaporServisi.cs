using FarmaGo.Data;
using FarmaGo.Models.Enums;
using FarmaGo.ViewModels;

namespace FarmaGo.Services
{
    public interface IAdminRaporServisi
    {
        AdminOzetViewModel Ozet();
        AdminRaporViewModel Rapor();
    }

    public class AdminRaporServisi : IAdminRaporServisi
    {
        private readonly FarmaGoDbContext _db;

        public AdminRaporServisi(FarmaGoDbContext db)
        {
            _db = db;
        }

        public AdminOzetViewModel Ozet()
        {
            return new AdminOzetViewModel
            {
                EczaneSayisi = _db.Eczaneler.Count(),
                IlacSayisi = _db.Ilaclar.Count(),
                MusteriSayisi = _db.Musteriler.Count(),
                EczaciSayisi = _db.Eczacilar.Count(),
                SiparisSayisi = _db.Siparisler.Count(),
                AktifSiparisSayisi = _db.Siparisler.Count(s => s.Durum != SiparisDurumu.TeslimEdildi),
                // Hiç sipariş yoksa toplam 0 olsun
                ToplamCiro = _db.Siparisler.Select(s => (decimal?)s.ToplamTutar).Sum() ?? 0,
                BekleyenReceteSayisi = _db.Receteler.Count(r =>
                    r.Durum == ReceteDurumu.Beklemede || r.Durum == ReceteDurumu.Inceleniyor),
                // Stoğu kritik seviyenin altında ya da biten kalemler
                KritikStokSayisi = _db.Stoklar.Count(s => s.Miktar <= s.KritikSeviye)
            };
        }

        public AdminRaporViewModel Rapor()
        {
            var model = new AdminRaporViewModel();

            // ---- En çok sipariş edilen 5 ilaç ----
            var ilacToplamlari = _db.SiparisDetaylari
                .GroupBy(d => d.IlacId)
                .Select(g => new { IlacId = g.Key, Adet = g.Sum(x => x.Adet) })
                .OrderByDescending(x => x.Adet)
                .Take(5)
                .ToList();

            var ilacIdleri = ilacToplamlari.Select(x => x.IlacId).ToList();
            var ilacAdlari = _db.Ilaclar
                .Where(i => ilacIdleri.Contains(i.Id))
                .ToDictionary(i => i.Id, i => i.Ad);

            int enCokAdet = ilacToplamlari.Any() ? ilacToplamlari.Max(x => x.Adet) : 1;

            model.EnCokSiparisEdilenIlaclar = ilacToplamlari
                .Select(x => new RaporSatiri
                {
                    Ad = ilacAdlari.GetValueOrDefault(x.IlacId, "?"),
                    DegerYazisi = $"{x.Adet} adet",
                    Oran = (int)Math.Round(100.0 * x.Adet / enCokAdet)
                })
                .ToList();

            // ---- Eczane bazlı ciro ----
            var eczaneToplamlari = _db.Siparisler
                .GroupBy(s => s.EczaneId)
                .Select(g => new { EczaneId = g.Key, Sayi = g.Count(), Tutar = g.Sum(x => x.ToplamTutar) })
                .OrderByDescending(x => x.Tutar)
                .ToList();

            var eczaneAdlari = _db.Eczaneler.ToDictionary(e => e.Id, e => e.Ad);
            decimal enCokTutar = eczaneToplamlari.Any() ? eczaneToplamlari.Max(x => x.Tutar) : 1;
            if (enCokTutar <= 0) enCokTutar = 1;

            model.EczaneCirolari = eczaneToplamlari
                .Select(x => new RaporSatiri
                {
                    Ad = eczaneAdlari.GetValueOrDefault(x.EczaneId, "?"),
                    DegerYazisi = $"{x.Tutar:N2} ₺ ({x.Sayi} sipariş)",
                    Oran = (int)Math.Round(100m * x.Tutar / enCokTutar)
                })
                .ToList();

            // ---- Son 7 gün ----
            var baslangic = DateTime.Today.AddDays(-6);
            var siparisler = _db.Siparisler
                .Where(s => s.OlusturmaTarihi >= baslangic)
                .Select(s => new { s.OlusturmaTarihi, s.ToplamTutar })
                .ToList();

            var gunler = Enumerable.Range(0, 7)
                .Select(i => baslangic.AddDays(i))
                .Select(gun =>
                {
                    var gununSiparisleri = siparisler.Where(s => s.OlusturmaTarihi.Date == gun).ToList();
                    return new GunSatiri
                    {
                        Gun = gun,
                        SiparisSayisi = gununSiparisleri.Count,
                        Tutar = gununSiparisleri.Sum(s => s.ToplamTutar)
                    };
                })
                .ToList();

            int enCokSayi = Math.Max(1, gunler.Max(g => g.SiparisSayisi));
            foreach (var gun in gunler)
                gun.Oran = (int)Math.Round(100.0 * gun.SiparisSayisi / enCokSayi);

            model.SonYediGun = gunler;

            return model;
        }
    }
}