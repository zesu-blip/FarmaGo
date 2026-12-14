using FarmaGo.Data;
using FarmaGo.Models;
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
        private const int EnFazlaAlternatif = 4;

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

            // İlaç adına ya da etken maddeye göre ara
            if (!string.IsNullOrWhiteSpace(arama))
                sorgu = sorgu.Where(i => i.Ad.Contains(arama) ||
                                         (i.EtkenMadde != null && i.EtkenMadde.Contains(arama)));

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

            var alternatifler = AlternatifleriBul(ilac, out bool etkenMaddeli);

            return new IlacDetayViewModel
            {
                Id = ilac.Id,
                Ad = ilac.Ad,
                Aciklama = ilac.Aciklama,
                EtkenMadde = ilac.EtkenMadde,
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
                    }).ToList(),
                Alternatifler = alternatifler,
                AlternatifEtkenMaddeli = etkenMaddeli
            };
        }

        // Önce aynı etken maddeli ilaçları arar, bulamazsa aynı kategoridekileri döndürür
        private List<AlternatifIlacSatiri> AlternatifleriBul(Ilac ilac, out bool etkenMaddeli)
        {
            var digerleri = _db.Ilaclar
                .Include(i => i.Stoklar)
                .Where(i => i.Id != ilac.Id);

            List<Ilac> adaylar = new();
            etkenMaddeli = false;

            if (!string.IsNullOrWhiteSpace(ilac.EtkenMadde))
            {
                var etken = ilac.EtkenMadde.Trim();
                adaylar = digerleri.Where(i => i.EtkenMadde == etken).ToList();
                etkenMaddeli = adaylar.Any();
            }

            // Aynı etken maddeli ilaç yoksa aynı kategoriden benzer ürünler
            if (!adaylar.Any())
                adaylar = digerleri.Where(i => i.KategoriId == ilac.KategoriId).ToList();

            return adaylar
                .Select(a =>
                {
                    var stoklu = a.Stoklar.Where(s => s.StoktaVarMi).ToList();
                    return new AlternatifIlacSatiri
                    {
                        Id = a.Id,
                        Ad = a.Ad,
                        Fiyat = a.Fiyat,
                        ReceteGerekliMi = a.ReceteGerekliMi,
                        GorselYolu = a.GorselYolu,
                        StoktaVar = stoklu.Count > 0,
                        AzKaldi = stoklu.Count > 0 && stoklu.All(s => s.KritikMi)
                    };
                })
                // Stokta olanlar önce, kendi içinde ucuz olan önce
                .OrderByDescending(a => a.StoktaVar)
                .ThenBy(a => a.Fiyat)
                .Take(EnFazlaAlternatif)
                .ToList();
        }
    }
}