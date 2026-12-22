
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
            var eczaneler = _db.Eczaneler
                .Include(e => e.Stoklar)
                .ToList();

            return new AnaSayfaViewModel
            {
                IlacSayisi = _db.Ilaclar.Count(),
                EczaneSayisi = eczaneler.Count,

                // Öne çıkan eczaneler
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
                    .ToList(),

                // Stokta bulunan popüler ürünler
                OneCikanUrunler = _db.Ilaclar
                    .Where(i => i.Stoklar.Any(s => s.Miktar > 0))
                    .OrderByDescending(i => i.Stoklar.Count(s => s.Miktar > 0))
                    .ThenBy(i => i.Ad)
                    .Take(8)
                    .Select(i => new OneCikanUrun
                    {
                        Id = i.Id,
                        Ad = i.Ad,
                        KategoriAdi = i.Kategori != null
                            ? i.Kategori.Ad
                            : "Kategorisiz",
                        Fiyat = i.Fiyat,
                        GorselYolu = i.GorselYolu,
                        StoktaBulunanEczaneSayisi =
                            i.Stoklar.Count(s => s.Miktar > 0)
                    })
                    .ToList()
            };
        }
    }
}
