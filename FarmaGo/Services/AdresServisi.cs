using FarmaGo.Data;
using FarmaGo.Models;
using FarmaGo.ViewModels;

namespace FarmaGo.Services
{
    public interface IAdresServisi
    {
        // Sipariş sayfasında adres seçmek için
        List<Adres> Listele(string musteriId);

        // Adreslerim sayfası için (kullanılmış mı bilgisiyle)
        List<AdresSatiri> ListeleDetayli(string musteriId);

        void Ekle(string musteriId, AdresViewModel model);
        AdresDuzenleViewModel? DuzenleFormu(string musteriId, int adresId);
        (bool Basarili, string Mesaj) Guncelle(string musteriId, AdresDuzenleViewModel model);
        (bool Basarili, string Mesaj) Sil(string musteriId, int adresId);
    }

    public class AdresServisi : IAdresServisi
    {
        private readonly FarmaGoDbContext _db;

        public AdresServisi(FarmaGoDbContext db)
        {
            _db = db;
        }

        public List<Adres> Listele(string musteriId)
        {
            return _db.Adresler
                .Where(a => a.MusteriId == musteriId)
                .OrderBy(a => a.OlusturmaTarihi)
                .ToList();
        }

        public List<AdresSatiri> ListeleDetayli(string musteriId)
        {
            var adresler = Listele(musteriId);

            // Müşterinin siparişlerinde geçen adresler
            var kullanilanlar = _db.Siparisler
                .Where(s => s.MusteriId == musteriId)
                .Select(s => s.AdresId)
                .Distinct()
                .ToList();

            return adresler.Select(a => new AdresSatiri
            {
                Id = a.Id,
                Baslik = a.Baslik,
                AcikAdres = a.AcikAdres,
                SiparisteKullanildi = kullanilanlar.Contains(a.Id)
            }).ToList();
        }

        public void Ekle(string musteriId, AdresViewModel model)
        {
            _db.Adresler.Add(new Adres
            {
                MusteriId = musteriId,
                Baslik = model.Baslik.Trim(),
                AcikAdres = model.AcikAdres.Trim()
            });
            _db.SaveChanges();
        }

        // Sadece kendi adresi için form döner, başkasınınki null
        public AdresDuzenleViewModel? DuzenleFormu(string musteriId, int adresId)
        {
            var adres = _db.Adresler.FirstOrDefault(a => a.Id == adresId && a.MusteriId == musteriId);
            if (adres == null) return null;

            return new AdresDuzenleViewModel
            {
                Id = adres.Id,
                Baslik = adres.Baslik,
                AcikAdres = adres.AcikAdres
            };
        }

        public (bool Basarili, string Mesaj) Guncelle(string musteriId, AdresDuzenleViewModel model)
        {
            // Sadece kendi adresini güncelleyebilir
            var adres = _db.Adresler.FirstOrDefault(a => a.Id == model.Id && a.MusteriId == musteriId);
            if (adres == null)
                return (false, "Adres bulunamadı.");

            // Siparişte kullanılmış adres değişirse eski siparişlerin ve faturaların adresi de değişirdi
            if (_db.Siparisler.Any(s => s.AdresId == adres.Id))
                return (false, "Bu adres bir siparişte kullanıldığı için düzenlenemez. Yeni bir adres ekleyebilirsin.");

            adres.Baslik = model.Baslik.Trim();
            adres.AcikAdres = model.AcikAdres.Trim();
            _db.SaveChanges();

            return (true, "Adres güncellendi.");
        }

        public (bool Basarili, string Mesaj) Sil(string musteriId, int adresId)
        {
            // Sadece kendi adresini silebilir
            var adres = _db.Adresler.FirstOrDefault(a => a.Id == adresId && a.MusteriId == musteriId);
            if (adres == null)
                return (false, "Adres bulunamadı.");

            // Siparişte kullanılan adres silinirse sipariş geçmişi bozulur
            if (_db.Siparisler.Any(s => s.AdresId == adresId))
                return (false, "Bu adres bir siparişte kullanıldığı için silinemez.");

            _db.Adresler.Remove(adres);
            _db.SaveChanges();
            return (true, "Adres silindi.");
        }
    }
}