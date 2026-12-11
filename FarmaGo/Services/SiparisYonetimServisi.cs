using FarmaGo.Data;
using FarmaGo.Models.Enums;
using FarmaGo.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FarmaGo.Services
{
    public interface ISiparisYonetimServisi
    {
        List<SiparisOzetSatiri> MusteriSiparisleri(string musteriId);
        List<EczaciSiparisSatiri> EczaciSiparisleri(string eczaciId);
        (bool Basarili, string Mesaj) DurumIlerlet(string eczaciId, int siparisId);
    }

    public class SiparisYonetimServisi : ISiparisYonetimServisi
    {
        private readonly FarmaGoDbContext _db;

        public SiparisYonetimServisi(FarmaGoDbContext db)
        {
            _db = db;
        }

        public List<SiparisOzetSatiri> MusteriSiparisleri(string musteriId)
        {
            var siparisler = _db.Siparisler
                .Include(s => s.Eczane)
                .Where(s => s.MusteriId == musteriId)
                .OrderByDescending(s => s.OlusturmaTarihi)
                .ToList();

            return siparisler.Select(s => new SiparisOzetSatiri
            {
                Id = s.Id,
                Tarih = s.OlusturmaTarihi,
                EczaneAdi = s.Eczane?.Ad ?? "",
                Toplam = s.ToplamTutar,
                Durum = s.Durum
            }).ToList();
        }

        public List<EczaciSiparisSatiri> EczaciSiparisleri(string eczaciId)
        {
            var eczane = _db.Eczaneler.FirstOrDefault(e => e.EczaciId == eczaciId);
            if (eczane == null) return new List<EczaciSiparisSatiri>();

            var siparisler = _db.Siparisler
                .Include(s => s.Musteri)
                .Include(s => s.TeslimatAdresi)
                .Include(s => s.Detaylar)
                    .ThenInclude(d => d.Ilac)
                .Where(s => s.EczaneId == eczane.Id)
                .ToList();

            // Teslim edilmemişler üstte, kendi içinde en yeni sipariş önce
            return siparisler
                .OrderBy(s => s.Durum == SiparisDurumu.TeslimEdildi ? 1 : 0)
                .ThenByDescending(s => s.OlusturmaTarihi)
                .Select(s => new EczaciSiparisSatiri
                {
                    Id = s.Id,
                    Tarih = s.OlusturmaTarihi,
                    MusteriAdSoyad = s.Musteri?.AdSoyad ?? "",
                    AdresBasligi = s.TeslimatAdresi?.Baslik ?? "",
                    TeslimatAdresi = s.TeslimatAdresi?.AcikAdres ?? "",
                    Toplam = s.ToplamTutar,
                    Durum = s.Durum,
                    Urunler = s.Detaylar
                        .Select(d => $"{d.Adet} x {d.Ilac?.Ad}")
                        .ToList()
                })
                .ToList();
        }

        public (bool Basarili, string Mesaj) DurumIlerlet(string eczaciId, int siparisId)
        {
            var siparis = _db.Siparisler
                .Include(s => s.Eczane)
                .FirstOrDefault(s => s.Id == siparisId);

            // Başka eczanenin siparişine dokunulamaz
            if (siparis == null || siparis.Eczane == null || siparis.Eczane.EczaciId != eczaciId)
                return (false, "Sipariş bulunamadı.");

            if (!siparis.SonrakiAsamayaGec())
                return (false, "Bu sipariş zaten teslim edilmiş.");

            _db.SaveChanges();
            return (true, $"Sipariş #{siparis.Id} durumu: {SiparisDurumMetni.Yazi(siparis.Durum)}");
        }
    }
}