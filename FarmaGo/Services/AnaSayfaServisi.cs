using FarmaGo.Data;
using FarmaGo.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FarmaGo.Services
{
    public interface IAnaSayfaServisi
    {
        AnaSayfaViewModel Getir();
    }

    public class AnaSayfaServisi : IAnaSayfaServisi
    {
        private readonly FarmaGoDbContext _db;

        public AnaSayfaServisi(FarmaGoDbContext db)
        {
            _db = db;
        }

        public AnaSayfaViewModel Getir()
        {
            var eczaneler = _db.Eczaneler.Include(e => e.Stoklar).ToList();

            return new AnaSayfaViewModel
            {
                IlacSayisi = _db.Ilaclar.Count(),
                EczaneSayisi = eczaneler.Count,
                // Stokta en çok ilaç çeşidi olan 3 eczane öne çıkar
                OneCikanEczaneler = eczaneler
                    .OrderByDescending(e => e.Stoklar.Count(s => s.StoktaVarMi))
                    .ThenBy(e => e.Ad)
                    .Take(3)
                    .Select(e => new OneCikanEczane
                    {
                        Id = e.Id,
                        Ad = e.Ad,
                        AcikAdres = e.AcikAdres,
                        Telefon = e.Telefon,
                        IlacCesidi = e.Stoklar.Count(s => s.StoktaVarMi)
                    })
                    .ToList()
            };
        }
    }
}