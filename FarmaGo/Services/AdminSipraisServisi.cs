using FarmaGo.Data;
using FarmaGo.Models.Enums;
using FarmaGo.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FarmaGo.Services
{
    public interface IAdminSiparisServisi
    {
        AdminSiparisListeViewModel Listele(SiparisDurumu? durum);
        AdminSiparisDetayViewModel? Detay(int id);
    }

    public class AdminSiparisServisi : IAdminSiparisServisi
    {
        private readonly FarmaGoDbContext _db;

        public AdminSiparisServisi(FarmaGoDbContext db)
        {
            _db = db;
        }

        public AdminSiparisListeViewModel Listele(SiparisDurumu? durum)
        {
            var sorgu = _db.Siparisler
                .Include(s => s.Musteri)
                .Include(s => s.Eczane)
                .AsQueryable();

            if (durum.HasValue)
                sorgu = sorgu.Where(s => s.Durum == durum.Value);

            var siparisler = sorgu
                .OrderByDescending(s => s.OlusturmaTarihi)
                .ToList();

            return new AdminSiparisListeViewModel
            {
                SeciliDurum = durum,
                Siparisler = siparisler.Select(s => new AdminSiparisSatiri
                {
                    Id = s.Id,
                    Tarih = s.OlusturmaTarihi,
                    MusteriAdSoyad = s.Musteri?.AdSoyad ?? "",
                    EczaneAdi = s.Eczane?.Ad ?? "",
                    Toplam = s.ToplamTutar,
                    Durum = s.Durum
                }).ToList()
            };
        }

        public AdminSiparisDetayViewModel? Detay(int id)
        {
            var siparis = _db.Siparisler
                .Include(s => s.Musteri)
                .Include(s => s.Eczane)
                .Include(s => s.TeslimatAdresi)
                .Include(s => s.Detaylar)
                    .ThenInclude(d => d.Ilac)
                .FirstOrDefault(s => s.Id == id);

            if (siparis == null) return null;

            return new AdminSiparisDetayViewModel
            {
                Id = siparis.Id,
                Tarih = siparis.OlusturmaTarihi,
                MusteriAdSoyad = siparis.Musteri?.AdSoyad ?? "",
                MusteriEposta = siparis.Musteri?.Email ?? "",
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