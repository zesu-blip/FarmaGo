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

        // Konum verilmezse kullanılacak demo konum (Bursa merkez civarı)
        private const double DemoEnlem = 40.1885;
        private const double DemoBoylam = 29.0610;

        public EczaneServisi(FarmaGoDbContext db)
        {
            _db = db;
        }

        public EczaneListeViewModel Listele(double? enlem, double? boylam)
        {
            bool demo = !enlem.HasValue || !boylam.HasValue;
            double kullaniciEnlem = enlem ?? DemoEnlem;
            double kullaniciBoylam = boylam ?? DemoBoylam;

            var eczaneler = _db.Eczaneler.ToList()
                .Select(e => new EczaneSatiri
                {
                    Id = e.Id,
                    Ad = e.Ad,
                    AcikAdres = e.AcikAdres,
                    Telefon = e.Telefon,
                    Enlem = e.Enlem,
                    Boylam = e.Boylam,
                    UzaklikKm = MesafeKm(kullaniciEnlem, kullaniciBoylam, e.Enlem, e.Boylam),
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

        // Haversine formülü: iki koordinat arasındaki mesafe (km)
        private static double MesafeKm(double enlem1, double boylam1, double enlem2, double boylam2)
        {
            const double DunyaYaricapiKm = 6371;

            double dEnlem = Radyan(enlem2 - enlem1);
            double dBoylam = Radyan(boylam2 - boylam1);

            double a = Math.Sin(dEnlem / 2) * Math.Sin(dEnlem / 2) +
                       Math.Cos(Radyan(enlem1)) * Math.Cos(Radyan(enlem2)) *
                       Math.Sin(dBoylam / 2) * Math.Sin(dBoylam / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return DunyaYaricapiKm * c;
        }

        private static double Radyan(double derece)
        {
            return derece * Math.PI / 180;
        }
    }
}