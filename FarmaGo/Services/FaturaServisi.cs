using FarmaGo.Data;
using FarmaGo.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FarmaGo.Services
{
    public interface IFaturaServisi
    {
        FaturaViewModel? Getir(string kullaniciId, bool admin, int siparisId);
    }

    public class FaturaServisi : IFaturaServisi
    {
        // Demo KDV oranı (%10). Gerçek oranlar için muhasebeci kontrolü gerekir.
        private const decimal KdvOrani = 0.10m;

        private readonly FarmaGoDbContext _db;

        public FaturaServisi(FarmaGoDbContext db)
        {
            _db = db;
        }

        public FaturaViewModel? Getir(string kullaniciId, bool admin, int siparisId)
        {
            var siparis = _db.Siparisler
                .Include(s => s.Musteri)
                .Include(s => s.Eczane)
                .Include(s => s.TeslimatAdresi)
                .Include(s => s.Detaylar)
                    .ThenInclude(d => d.Ilac)
                .FirstOrDefault(s => s.Id == siparisId);

            if (siparis == null) return null;

            // Faturayı sadece siparişin sahibi, siparişin verildiği eczanenin eczacısı ve admin görebilir
            bool sahibi = siparis.MusteriId == kullaniciId;
            bool eczacisi = siparis.Eczane != null && siparis.Eczane.EczaciId == kullaniciId;

            if (!sahibi && !eczacisi && !admin)
                return null;

            // Fiyatlar KDV dahil, KDV tutarı toplamdan geri hesaplanır
            decimal genelToplam = siparis.ToplamTutar;
            decimal kdvHaric = Math.Round(genelToplam / (1 + KdvOrani), 2);
            decimal kdvTutari = genelToplam - kdvHaric;

            return new FaturaViewModel
            {
                FaturaNo = $"FG-{siparis.OlusturmaTarihi.Year}-{siparis.Id:D6}",
                Tarih = siparis.OlusturmaTarihi,
                DurumYazisi = SiparisDurumMetni.Yazi(siparis.Durum),
                EczaneAdi = siparis.Eczane?.Ad ?? "",
                EczaneAdres = siparis.Eczane?.AcikAdres ?? "",
                EczaneTelefon = siparis.Eczane?.Telefon ?? "",
                MusteriAdSoyad = siparis.Musteri?.AdSoyad ?? "",
                MusteriEposta = siparis.Musteri?.Email ?? "",
                AdresBasligi = siparis.TeslimatAdresi?.Baslik ?? "",
                TeslimatAdresi = siparis.TeslimatAdresi?.AcikAdres ?? "",
                Satirlar = siparis.Detaylar.Select(d => new SiparisKalemSatiri
                {
                    IlacAdi = d.Ilac?.Ad ?? "",
                    Adet = d.Adet,
                    BirimFiyat = d.BirimFiyat
                }).ToList(),
                KdvOrani = KdvOrani,
                KdvHaricToplam = kdvHaric,
                KdvTutari = kdvTutari,
                GenelToplam = genelToplam
            };
        }
    }
}