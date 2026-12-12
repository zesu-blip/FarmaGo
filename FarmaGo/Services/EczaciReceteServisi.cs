using FarmaGo.Data;
using FarmaGo.Models;
using FarmaGo.Models.Enums;
using FarmaGo.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FarmaGo.Services
{
    public interface IEczaciReceteServisi
    {
        List<EczaciReceteSatiri> Listele(string eczaciId);
        EczaciReceteInceleViewModel? Incele(string eczaciId, int receteId);
        (bool Basarili, string Mesaj) Onayla(string eczaciId, int receteId, int[]? secilen, Dictionary<int, int>? adetler, string? not);
        (bool Basarili, string Mesaj) Reddet(string eczaciId, int receteId, string? neden);
    }

    public class EczaciReceteServisi : IEczaciReceteServisi
    {
        private readonly FarmaGoDbContext _db;

        public EczaciReceteServisi(FarmaGoDbContext db)
        {
            _db = db;
        }

        // Reçeteyi getirir, ama sadece kendi eczanesine gönderilmişse
        private Recete? ReceteGetir(string eczaciId, int receteId)
        {
            var recete = _db.Receteler
                .Include(r => r.Eczane)
                .Include(r => r.Musteri)
                .Include(r => r.Detaylar)
                    .ThenInclude(d => d.Ilac)
                .FirstOrDefault(r => r.Id == receteId);

            if (recete == null || recete.Eczane == null || recete.Eczane.EczaciId != eczaciId)
                return null;

            return recete;
        }

        public List<EczaciReceteSatiri> Listele(string eczaciId)
        {
            var eczane = _db.Eczaneler.FirstOrDefault(e => e.EczaciId == eczaciId);
            if (eczane == null) return new List<EczaciReceteSatiri>();

            var receteler = _db.Receteler
                .Include(r => r.Musteri)
                .Where(r => r.EczaneId == eczane.Id)
                .ToList();

            // Karar bekleyenler üstte, kendi içinde en yeni önce
            return receteler
                .OrderBy(r => r.Durum is ReceteDurumu.Beklemede or ReceteDurumu.Inceleniyor ? 0 : 1)
                .ThenByDescending(r => r.OlusturmaTarihi)
                .Select(r => new EczaciReceteSatiri
                {
                    Id = r.Id,
                    Tarih = r.OlusturmaTarihi,
                    MusteriAdSoyad = r.Musteri?.AdSoyad ?? "",
                    OrijinalDosyaAdi = r.OrijinalDosyaAdi,
                    DosyaVar = !string.IsNullOrEmpty(r.DosyaYolu),
                    Durum = r.Durum
                })
                .ToList();
        }

        public EczaciReceteInceleViewModel? Incele(string eczaciId, int receteId)
        {
            var recete = ReceteGetir(eczaciId, receteId);
            if (recete == null) return null;

            // Eczacı reçeteyi açınca durum "İnceleniyor" olur
            if (recete.IncelemeyeAl())
                _db.SaveChanges();

            return new EczaciReceteInceleViewModel
            {
                Id = recete.Id,
                Tarih = recete.OlusturmaTarihi,
                MusteriAdSoyad = recete.Musteri?.AdSoyad ?? "",
                OrijinalDosyaAdi = recete.OrijinalDosyaAdi,
                DosyaVar = !string.IsNullOrEmpty(recete.DosyaYolu),
                Durum = recete.Durum,
                EczaciNotu = recete.EczaciNotu,
                Ilaclar = _db.Ilaclar
                    .OrderBy(i => i.Ad)
                    .Select(i => new IlacSecenegi { Id = i.Id, Ad = i.Ad })
                    .ToList(),
                OnayliIlaclar = recete.Detaylar.Select(d => new ReceteIlacSatiri
                {
                    IlacAdi = d.Ilac?.Ad ?? "",
                    Adet = d.Adet
                }).ToList()
            };
        }

        public (bool Basarili, string Mesaj) Onayla(string eczaciId, int receteId, int[]? secilen, Dictionary<int, int>? adetler, string? not)
        {
            var recete = ReceteGetir(eczaciId, receteId);
            if (recete == null)
                return (false, "Reçete bulunamadı.");

            if (secilen == null || secilen.Length == 0)
                return (false, "Onaylamak için reçetedeki ilaçlardan en az birini işaretlemelisin.");

            if (not != null && not.Length > 300)
                return (false, "Not en fazla 300 karakter olabilir.");

            var idler = secilen.Distinct().ToList();

            // Seçilen ilaçların hepsi sistemde var mı?
            var varOlanlar = _db.Ilaclar.Where(i => idler.Contains(i.Id)).Select(i => i.Id).ToList();
            if (varOlanlar.Count != idler.Count)
                return (false, "Seçilen ilaçlardan biri bulunamadı.");

            // Adetleri kontrol et
            var yeniDetaylar = new List<ReceteDetayi>();
            foreach (var id in idler)
            {
                int adet = 1;
                if (adetler != null && adetler.TryGetValue(id, out var girilen))
                    adet = girilen;

                if (adet < 1 || adet > 99)
                    return (false, "İlaç adetleri 1 ile 99 arasında olmalı.");

                yeniDetaylar.Add(new ReceteDetayi { IlacId = id, Adet = adet });
            }

            if (!recete.Onayla(string.IsNullOrWhiteSpace(not) ? null : not.Trim()))
                return (false, "Bu reçete için karar zaten verilmiş.");

            foreach (var detay in yeniDetaylar)
                recete.Detaylar.Add(detay);

            _db.SaveChanges();
            return (true, $"Reçete #{recete.Id} onaylandı.");
        }

        public (bool Basarili, string Mesaj) Reddet(string eczaciId, int receteId, string? neden)
        {
            var recete = ReceteGetir(eczaciId, receteId);
            if (recete == null)
                return (false, "Reçete bulunamadı.");

            if (string.IsNullOrWhiteSpace(neden))
                return (false, "Reddetmek için bir neden yazmalısın.");

            if (neden.Length > 300)
                return (false, "Red nedeni en fazla 300 karakter olabilir.");

            if (!recete.Reddet(neden.Trim()))
                return (false, "Bu reçete için karar zaten verilmiş.");

            _db.SaveChanges();
            return (true, $"Reçete #{recete.Id} reddedildi.");
        }
    }
}