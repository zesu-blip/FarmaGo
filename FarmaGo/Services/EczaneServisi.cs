using FarmaGo.Data;
using FarmaGo.ViewModels;

namespace FarmaGo.Services
{
    public interface IEczaneServisi
    {
        EczaneListeViewModel Listele(double? enlem, double? boylam);
    }

    public class EczaneServisi : IEczaneServisi
    {
        private readonly FarmaGoDbContext _db;

        public EczaneServisi(FarmaGoDbContext db)
        {
            _db = db;
        }

        public EczaneListeViewModel Listele(double? enlem, double? boylam)
        {
            bool demo = !enlem.HasValue || !boylam.HasValue;
            double kullaniciEnlem = enlem ?? Konum.DemoEnlem;
            double kullaniciBoylam = boylam ?? Konum.DemoBoylam;

            var eczaneler = _db.Eczaneler.ToList()
                .Select(e => new EczaneSatiri
                {
                    Id = e.Id,
                    Ad = e.Ad,
                    AcikAdres = e.AcikAdres,
                    Telefon = e.Telefon,
                    Enlem = e.Enlem,
                    Boylam = e.Boylam,
                    UzaklikKm = Konum.MesafeKm(kullaniciEnlem, kullaniciBoylam, e.Enlem, e.Boylam)
                })
                .OrderBy(e => e.UzaklikKm)   // en yakın üstte
                .ToList();

            return new EczaneListeViewModel
            {
                Eczaneler = eczaneler,
                Enlem = kullaniciEnlem,
                Boylam = kullaniciBoylam,
                DemoKonum = demo
            };
        }
    }
}