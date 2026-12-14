using System.Globalization;
using FarmaGo.Data;
using FarmaGo.ViewModels;

namespace FarmaGo.Services
{
    public interface IEczaciEczaneServisi
    {
        EczaciEczaneViewModel? Getir(string eczaciId);
        (bool Basarili, string Mesaj) Guncelle(string eczaciId, EczaciEczaneViewModel model, double enlem, double boylam);
    }

    public class EczaciEczaneServisi : IEczaciEczaneServisi
    {
        private readonly FarmaGoDbContext _db;

        public EczaciEczaneServisi(FarmaGoDbContext db)
        {
            _db = db;
        }

        // Eczacının kendi eczanesi, yoksa null
        public EczaciEczaneViewModel? Getir(string eczaciId)
        {
            var eczane = _db.Eczaneler.FirstOrDefault(e => e.EczaciId == eczaciId);
            if (eczane == null) return null;

            return new EczaciEczaneViewModel
            {
                Ad = eczane.Ad,
                AcikAdres = eczane.AcikAdres,
                Telefon = eczane.Telefon,
                EnlemMetni = eczane.Enlem.ToString("0.000000", CultureInfo.InvariantCulture),
                BoylamMetni = eczane.Boylam.ToString("0.000000", CultureInfo.InvariantCulture)
            };
        }

        public (bool Basarili, string Mesaj) Guncelle(string eczaciId, EczaciEczaneViewModel model, double enlem, double boylam)
        {
            // Hangi eczane olduğu formdan değil, giriş yapan eczacıdan bulunur
            var eczane = _db.Eczaneler.FirstOrDefault(e => e.EczaciId == eczaciId);
            if (eczane == null)
                return (false, "Hesabına bağlı bir eczane yok.");

            // Ad değiştirilemez, sadece adres, telefon ve konum
            eczane.AcikAdres = model.AcikAdres.Trim();
            eczane.Telefon = model.Telefon.Trim();
            eczane.Enlem = enlem;
            eczane.Boylam = boylam;

            _db.SaveChanges();
            return (true, "Eczane bilgilerin güncellendi.");
        }
    }
}