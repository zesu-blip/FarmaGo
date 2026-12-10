using FarmaGo.Data;
using FarmaGo.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FarmaGo.Services
{
    public interface IStokServisi
    {
        EczaciStokViewModel Listele(string eczaciId);
        bool StokGuncelle(string eczaciId, int stokId, int yeniMiktar);
    }

    public class StokServisi : IStokServisi
    {
        private readonly FarmaGoDbContext _db;

        public StokServisi(FarmaGoDbContext db)
        {
            _db = db;
        }

        public EczaciStokViewModel Listele(string eczaciId)
        {
            var eczane = _db.Eczaneler.FirstOrDefault(e => e.EczaciId == eczaciId);
            if (eczane == null) return new EczaciStokViewModel();

            var stoklar = _db.Stoklar
                .Include(s => s.Ilac)
                .Where(s => s.EczaneId == eczane.Id)
                .OrderBy(s => s.Ilac!.Ad)
                .ToList();

            var satirlar = stoklar.Select(s => new StokSatiri
            {
                StokId = s.Id,
                IlacAdi = s.Ilac!.Ad,
                Miktar = s.Miktar,
                KritikSeviye = s.KritikSeviye,
                Kritik = s.KritikMi,
                Tukendi = !s.StoktaVarMi
            }).ToList();

            return new EczaciStokViewModel
            {
                EczaneAdi = eczane.Ad,
                Stoklar = satirlar
            };
        }

        public bool StokGuncelle(string eczaciId, int stokId, int yeniMiktar)
        {
            if (yeniMiktar < 0) return false;

            var stok = _db.Stoklar.Include(s => s.Eczane).FirstOrDefault(s => s.Id == stokId);

            // Stok yoksa ya da bu eczacının eczanesine ait değilse işlem yapma
            if (stok == null || stok.Eczane == null || stok.Eczane.EczaciId != eczaciId)
                return false;

            stok.MiktarAyarla(yeniMiktar);
            _db.SaveChanges();
            return true;
        }
    }
}