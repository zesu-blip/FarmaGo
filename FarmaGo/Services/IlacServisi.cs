using FarmaGo.Data;
using FarmaGo.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FarmaGo.Services
{
    public interface IIlacServisi
    {
        IlacListeViewModel Listele(string? arama, int? kategoriId, bool sadeceStokta, bool? receteGerekli);
        IlacDetayViewModel? DetayGetir(int id);
    }

    public class IlacServisi : IIlacServisi
    {
        private readonly FarmaGoDbContext _db;

        public IlacServisi(FarmaGoDbContext db)
        {
            _db = db;
        }

        public IlacListeViewModel Listele(string? arama, int? kategoriId, bool sadeceStokta, bool? receteGerekli)
        {
            var sorgu = _db.Ilaclar
                .Include(i => i.Kategori)
                .Include(i => i.Stoklar)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(arama))
                sorgu = sorgu.Where(i => i.Ad.Contains(arama));

            if (kategoriId.HasValue)
                sorgu = sorgu.Where(i => i.KategoriId == kategoriId.Value);

            // En az bir eczanede stoğu olanlar
            if (sadeceStokta)
                sorgu = sorgu.Where(i => i.Stoklar.Any(s => s.Miktar > 0));

            if (receteGerekli.HasValue)
                sorgu = sorgu.Where(i => i.ReceteGerekliMi == receteGerekli.Value);

            var ilaclar = sorgu.OrderBy(i => i.Ad).ToList();

            var satirlar = ilaclar.Select(i =>
            {
                // Stoğu olan eczanelerin stok satırları
                var stoklu = i.Stoklar.Where(s => s.StoktaVarMi).ToList();

                return new IlacListeSatiri
                {
                    Id = i.Id,
                    Ad = i.Ad,
                    Aciklama = i.Aciklama,
                    Fiyat = i.Fiyat,
                    ReceteGerekliMi = i.ReceteGerekliMi,
                    KategoriAdi = i.Kategori?.Ad ?? "",
                    GorselYolu = i.GorselYolu,
                    EczaneSayisi = stoklu.Count,
                    StoktaVar = stoklu.Count > 0,
                    // Stoğu olan tüm eczanelerde kritik seviyedeyse "az kaldı"
                    AzKaldi = stoklu.Count > 0 && stoklu.All(s => s.KritikMi)
                };
            }).ToList();

            return new IlacListeViewModel
            {
                Ilaclar = satirlar,
                Kategoriler = _db.IlacKategorileri.OrderBy(k => k.Ad).ToList(),
                Arama = arama,
                KategoriId = kategoriId,
                SadeceStokta = sadeceStokta,
                ReceteGerekli = receteGerekli
            };
        }

        public IlacDetayViewModel? DetayGetir(int id)
        {
            var ilac = _db.Ilaclar
                .Include(i => i.Kategori)
                .Include(i => i.Stoklar)
                    .ThenInclude(s => s.Eczane)
                .FirstOrDefault(i => i.Id == id);

            // Böyle bir ilaç yoksa null döner
            if (ilac == null) return null;

            return new IlacDetayViewModel
            {
                Id = ilac.Id,
                Ad = ilac.Ad,
                Aciklama = ilac.Aciklama,
                Fiyat = ilac.Fiyat,
                ReceteGerekliMi = ilac.ReceteGerekliMi,
                KategoriAdi = ilac.Kategori?.Ad ?? "",
                GorselYolu = ilac.GorselYolu,
                // Stoğu olan eczaneler üstte görünsün
                Eczaneler = ilac.Stoklar
                    .OrderByDescending(s => s.StoktaVarMi)
                    .ThenBy(s => s.Eczane!.Ad)
                    .Select(s => new EczaneStokSatiri
                    {
                        EczaneId = s.EczaneId,
                        EczaneAdi = s.Eczane!.Ad,
                        AcikAdres = s.Eczane.AcikAdres,
                        Telefon = s.Eczane.Telefon,
                        StoktaVar = s.StoktaVarMi,
                        AzKaldi = s.KritikMi
                    }).ToList()
            };
        }
    }
}