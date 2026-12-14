using FarmaGo.Data;
using FarmaGo.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FarmaGo.Services
{
    public interface INobetciEczaneServisi
    {
        NobetciListeViewModel Listele(double? enlem, double? boylam);
    }

    public class NobetciEczaneServisi : INobetciEczaneServisi
    {
        private readonly FarmaGoDbContext _db;

        public NobetciEczaneServisi(FarmaGoDbContext db)
        {
            _db = db;
        }

        public NobetciListeViewModel Listele(double? enlem, double? boylam)
        {
            var simdi = DateTime.Now;
            bool demo = !enlem.HasValue || !boylam.HasValue;
            double kullaniciEnlem = enlem ?? Konum.DemoEnlem;
            double kullaniciBoylam = boylam ?? Konum.DemoBoylam;

            // Şu an nöbet aralığında olan kayıtlar
            var kayitlar = _db.NobetKayitlari
                .Include(n => n.Eczane)
                .Where(n => n.Baslangic <= simdi && n.Bitis > simdi)
                .ToList();

            var eczaneler = kayitlar
                .Where(n => n.Eczane != null)
                // Bir eczanenin birden çok kaydı varsa en geç bitenini al
                .GroupBy(n => n.EczaneId)
                .Select(g => g.OrderByDescending(n => n.Bitis).First())
                .Select(n => new NobetciEczaneSatiri
                {
                    Id = n.Eczane!.Id,
                    Ad = n.Eczane.Ad,
                    AcikAdres = n.Eczane.AcikAdres,
                    Telefon = n.Eczane.Telefon,
                    Enlem = n.Eczane.Enlem,
                    Boylam = n.Eczane.Boylam,
                    UzaklikKm = Konum.MesafeKm(kullaniciEnlem, kullaniciBoylam, n.Eczane.Enlem, n.Eczane.Boylam),
                    NobetBitis = n.Bitis
                })
                .OrderBy(e => e.UzaklikKm)
                .ToList();

            return new NobetciListeViewModel
            {
                Eczaneler = eczaneler,
                Simdi = simdi,
                Enlem = kullaniciEnlem,
                Boylam = kullaniciBoylam,
                DemoKonum = demo
            };
        }
    };
};