using FarmaGo.Data;
using FarmaGo.Models;
using FarmaGo.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FarmaGo.Services
{
    public interface IEczaciKatalogServisi
    {
        KatalogdanEkleViewModel FormuHazirla(string eczaciId);
        (bool Basarili, string Mesaj) Ekle(string eczaciId, KatalogdanEkleViewModel model);
    }

    public class EczaciKatalogServisi : IEczaciKatalogServisi
    {
        private readonly FarmaGoDbContext _db;

        public EczaciKatalogServisi(FarmaGoDbContext db)
        {
            _db = db;
        }

        public KatalogdanEkleViewModel FormuHazirla(string eczaciId)
        {
            var eczane = _db.Eczaneler.FirstOrDefault(e => e.EczaciId == eczaciId);
            if (eczane == null) return new KatalogdanEkleViewModel();

            // Eczanenin stoğunda zaten olan ürünler listede çıkmaz
            var stoktakiler = _db.Stoklar
                .Where(s => s.EczaneId == eczane.Id)
                .Select(s => s.IlacId)
                .ToList();

            var secenekler = _db.Ilaclar
                .Include(i => i.Kategori)
                .Where(i => !stoktakiler.Contains(i.Id))
                .OrderBy(i => i.Ad)
                .ToList()
                .Select(i => new SelectListItem
                {
                    Value = i.Id.ToString(),
                    Text = $"{i.Ad} ({i.Kategori?.Ad})"
                })
                .ToList();

            return new KatalogdanEkleViewModel
            {
                EczaneAdi = eczane.Ad,
                Ilaclar = secenekler
            };
        }

        public (bool Basarili, string Mesaj) Ekle(string eczaciId, KatalogdanEkleViewModel model)
        {
            var eczane = _db.Eczaneler.FirstOrDefault(e => e.EczaciId == eczaciId);
            if (eczane == null)
                return (false, "Hesabına bağlı bir eczane yok.");

            var ilac = _db.Ilaclar.FirstOrDefault(i => i.Id == model.IlacId);
            if (ilac == null)
                return (false, "Seçilen ürün bulunamadı.");

            if (_db.Stoklar.Any(s => s.EczaneId == eczane.Id && s.IlacId == ilac.Id))
                return (false, "Bu ürün zaten stoğunda var.");

            var stok = new Stok
            {
                EczaneId = eczane.Id,
                IlacId = ilac.Id,
                KritikSeviye = model.KritikSeviye
            };
            stok.MiktarAyarla(model.BaslangicStok);

            _db.Stoklar.Add(stok);
            _db.SaveChanges();

            return (true, $"{ilac.Ad} stoğuna eklendi.");
        }
    }
}