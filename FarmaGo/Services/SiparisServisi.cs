using FarmaGo.Data;
using FarmaGo.Models;
using FarmaGo.Models.Enums;
using FarmaGo.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FarmaGo.Services
{
    public interface ISiparisServisi
    {
        (bool Basarili, string Mesaj, int SiparisId) Olustur(string musteriId, int adresId);
        SiparisDetayViewModel? Detay(string musteriId, int siparisId);
    }

    public class SiparisServisi : ISiparisServisi
    {
        private readonly FarmaGoDbContext _db;
        private readonly ISepetServisi _sepetServisi;

        public SiparisServisi(FarmaGoDbContext db, ISepetServisi sepetServisi)
        {
            _db = db;
            _sepetServisi = sepetServisi;
        }

        public (bool Basarili, string Mesaj, int SiparisId) Olustur(string musteriId, int adresId)
        {
            var sepet = _sepetServisi.Getir();
            if (sepet.Bos)
                return (false, "Sepetin boş.", 0);

            // Sadece kendi adresini seçebilir
            var adres = _db.Adresler.FirstOrDefault(a => a.Id == adresId && a.MusteriId == musteriId);
            if (adres == null)
                return (false, "Lütfen geçerli bir teslimat adresi seç.", 0);

            var eczane = _db.Eczaneler.FirstOrDefault(e => e.Id == sepet.EczaneId);
            if (eczane == null)
                return (false, "Eczane bulunamadı. Lütfen sepetini yenile.", 0);

            // Reçeteli ilaçlar için onaylı bir reçete gerekir
            var kullanilacakReceteler = new List<Recete>();
            var receteliSatirlar = sepet.Satirlar.Where(s => s.ReceteGerekliMi).ToList();

            if (receteliSatirlar.Any())
            {
                // Müşterinin onaylı ve henüz kullanılmamış reçeteleri (eskiden yeniye)
                var onayliReceteler = _db.Receteler
                    .Include(r => r.Detaylar)
                    .Where(r => r.MusteriId == musteriId && r.Durum == ReceteDurumu.Onaylandi)
                    .OrderBy(r => r.OlusturmaTarihi)
                    .ToList();

                foreach (var satir in receteliSatirlar)
                {
                    // Bu ilacı yeterli adette içeren bir reçete var mı?
                    var uygun = onayliReceteler.FirstOrDefault(r =>
                        r.Detaylar.Any(d => d.IlacId == satir.IlacId && d.Adet >= satir.Adet));

                    if (uygun == null)
                        return (false,
                            $"{satir.IlacAdi} reçeteli bir ilaç. Bu sipariş için onaylı ve kullanılmamış bir reçeten yok. Reçeteni \"Reçetelerim\" sayfasından ekleyebilirsin.",
                            0);

                    if (!kullanilacakReceteler.Contains(uygun))
                        kullanilacakReceteler.Add(uygun);
                }
            }

            var ilacIdleri = sepet.Satirlar.Select(s => s.IlacId).ToList();
            var stoklar = _db.Stoklar
                .Where(s => s.EczaneId == eczane.Id && ilacIdleri.Contains(s.IlacId))
                .ToList();

            // 1. geçiş: hepsi için yeterli stok var mı?
            foreach (var satir in sepet.Satirlar)
            {
                var stok = stoklar.FirstOrDefault(s => s.IlacId == satir.IlacId);
                if (stok == null || stok.Miktar < satir.Adet)
                    return (false, $"{satir.IlacAdi} için eczanede yeterli stok kalmadı. Sepetini güncelle.", 0);
            }

            var siparis = new Siparis
            {
                MusteriId = musteriId,
                EczaneId = eczane.Id,
                AdresId = adres.Id,
                Durum = SiparisDurumu.Hazirlaniyor,
                ToplamTutar = sepet.Toplam,
                // Demo amaçlı tahmini teslimat süresi
                TahminiTeslimat = DateTime.Now.AddMinutes(45)
            };

            // 2. geçiş: stoktan düş ve sipariş satırlarını oluştur
            foreach (var satir in sepet.Satirlar)
            {
                var stok = stoklar.First(s => s.IlacId == satir.IlacId);
                stok.StokDus(satir.Adet);

                siparis.Detaylar.Add(new SiparisDetayi
                {
                    IlacId = satir.IlacId,
                    Adet = satir.Adet,
                    // Fiyat sonradan değişse de sipariş anındaki fiyat saklanır
                    BirimFiyat = satir.BirimFiyat
                });
            }

            // Kullanılan reçeteler bir daha kullanılamaz
            foreach (var recete in kullanilacakReceteler)
                recete.Kullan();

            // Sipariş, stok düşümleri ve reçete durumu tek SaveChanges ile birlikte kaydedilir
            _db.Siparisler.Add(siparis);
            _db.SaveChanges();

            _sepetServisi.Bosalt();
            return (true, "Siparişin alındı.", siparis.Id);
        }

        public SiparisDetayViewModel? Detay(string musteriId, int siparisId)
        {
            var siparis = _db.Siparisler
                .Include(s => s.Eczane)
                .Include(s => s.TeslimatAdresi)
                .Include(s => s.Detaylar)
                    .ThenInclude(d => d.Ilac)
                .FirstOrDefault(s => s.Id == siparisId && s.MusteriId == musteriId);

            if (siparis == null) return null;

            return new SiparisDetayViewModel
            {
                Id = siparis.Id,
                Tarih = siparis.OlusturmaTarihi,
                EczaneAdi = siparis.Eczane?.Ad ?? "",
                EczaneAdres = siparis.Eczane?.AcikAdres ?? "",
                EczaneTelefon = siparis.Eczane?.Telefon ?? "",
                AdresBasligi = siparis.TeslimatAdresi?.Baslik ?? "",
                TeslimatAdresi = siparis.TeslimatAdresi?.AcikAdres ?? "",
                Durum = siparis.Durum,
                TahminiTeslimat = siparis.TahminiTeslimat,
                Toplam = siparis.ToplamTutar,
                Satirlar = siparis.Detaylar.Select(d => new SiparisKalemSatiri
                {
                    IlacAdi = d.Ilac?.Ad ?? "",
                    Adet = d.Adet,
                    BirimFiyat = d.BirimFiyat
                }).ToList()
            };
        }
    }
}