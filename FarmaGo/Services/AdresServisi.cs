using FarmaGo.Data;
using FarmaGo.Models;
using FarmaGo.ViewModels;

namespace FarmaGo.Services
{
    public interface IAdresServisi
    {
        List<Adres> Listele(string musteriId);
        void Ekle(string musteriId, AdresViewModel model);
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