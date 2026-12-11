using System.Globalization;
using FarmaGo.Data;
using FarmaGo.Models;
using FarmaGo.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FarmaGo.Services
{
    public interface IStokServisi
    {
        EczaciStokViewModel Listele(string eczaciId);
        bool StokGuncelle(string eczaciId, int stokId, int yeniMiktar);
        IlacEkleViewModel EkleFormuHazirla();
        (bool Basarili, string Mesaj) IlacEkle(string eczaciId, IlacEkleViewModel model, decimal fiyat);
        IlacDuzenleViewModel? DuzenleFormuGetir(string eczaciId, int stokId);
        (bool Basarili, string Mesaj) IlacDuzenle(string eczaciId, IlacDuzenleViewModel model, decimal fiyat);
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

        // Formdaki kategori listesini doldurur
        public IlacEkleViewModel EkleFormuHazirla()
        {
            return new IlacEkleViewModel
            {
                Kategoriler = KategoriListesi()
            };
        }

        public (bool Basarili, string Mesaj) IlacEkle(string eczaciId, IlacEkleViewModel model, decimal fiyat)
        {
            var eczane = _db.Eczaneler.FirstOrDefault(e => e.EczaciId == eczaciId);
            if (eczane == null)
                return (false, "Hesabına bağlı bir eczane yok.");

            if (!_db.IlacKategorileri.Any(k => k.Id == model.KategoriId))
                return (false, "Seçilen kategori bulunamadı.");

            var ad = model.Ad.Trim();

            // Aynı adlı ilaç kataloğda var mı? (büyük/küçük harf farkı önemsenmez)
            var ilac = _db.Ilaclar.FirstOrDefault(i => i.Ad == ad);
            bool yeniIlac = ilac == null;

            if (ilac == null)
            {
                ilac = new Ilac
                {
                    Ad = ad,
                    Aciklama = string.IsNullOrWhiteSpace(model.Aciklama) ? null : model.Aciklama.Trim(),
                    Fiyat = fiyat,
                    ReceteGerekliMi = model.ReceteGerekliMi,
                    KategoriId = model.KategoriId
                };
                _db.Ilaclar.Add(ilac);
            }
            else if (_db.Stoklar.Any(s => s.EczaneId == eczane.Id && s.IlacId == ilac.Id))
            {
                return (false, "Bu ilaç zaten stoğunda var. Miktarı ana sayfadan güncelleyebilirsin.");
            }

            var stok = new Stok
            {
                Eczane = eczane,
                Ilac = ilac,
                KritikSeviye = model.KritikSeviye
            };
            stok.MiktarAyarla(model.BaslangicStok);
            _db.Stoklar.Add(stok);

            _db.SaveChanges();

            return yeniIlac
                ? (true, "Yeni ilaç eklendi ve stoğuna kaydedildi.")
                : (true, "Bu ilaç kataloğda zaten vardı, eczanenin stoğuna eklendi.");
        }

        // Düzenleme formunu mevcut bilgilerle doldurur. İlaç bu eczacının stoğunda değilse null döner.
        public IlacDuzenleViewModel? DuzenleFormuGetir(string eczaciId, int stokId)
        {
            var stok = _db.Stoklar
                .Include(s => s.Eczane)
                .Include(s => s.Ilac)
                .FirstOrDefault(s => s.Id == stokId);

            if (stok == null || stok.Eczane == null || stok.Ilac == null || stok.Eczane.EczaciId != eczaciId)
                return null;

            return new IlacDuzenleViewModel
            {
                StokId = stok.Id,
                IlacAdi = stok.Ilac.Ad,
                Aciklama = stok.Ilac.Aciklama,
                // Türkçe yazımla göster: 45,90
                FiyatMetni = stok.Ilac.Fiyat.ToString("0.00", CultureInfo.GetCultureInfo("tr-TR")),
                KategoriId = stok.Ilac.KategoriId,
                ReceteGerekliMi = stok.Ilac.ReceteGerekliMi,
                KritikSeviye = stok.KritikSeviye,
                Kategoriler = KategoriListesi()
            };
        }

        public (bool Basarili, string Mesaj) IlacDuzenle(string eczaciId, IlacDuzenleViewModel model, decimal fiyat)
        {
            var stok = _db.Stoklar
                .Include(s => s.Eczane)
                .Include(s => s.Ilac)
                .FirstOrDefault(s => s.Id == model.StokId);

            // Başka eczanenin ilacını değiştirmeye çalışırsa engelle
            if (stok == null || stok.Eczane == null || stok.Ilac == null || stok.Eczane.EczaciId != eczaciId)
                return (false, "Bu ilacı düzenleme yetkin yok.");

            if (!_db.IlacKategorileri.Any(k => k.Id == model.KategoriId))
                return (false, "Seçilen kategori bulunamadı.");

            stok.Ilac.Aciklama = string.IsNullOrWhiteSpace(model.Aciklama) ? null : model.Aciklama.Trim();
            stok.Ilac.Fiyat = fiyat;
            stok.Ilac.KategoriId = model.KategoriId;
            stok.Ilac.ReceteGerekliMi = model.ReceteGerekliMi;
            stok.KritikSeviye = model.KritikSeviye;

            _db.SaveChanges();
            return (true, "İlaç bilgileri güncellendi.");
        }

        private List<SelectListItem> KategoriListesi()
        {
            return _db.IlacKategorileri
                .OrderBy(k => k.Ad)
                .Select(k => new SelectListItem { Value = k.Id.ToString(), Text = k.Ad })
                .ToList();
        }
    }
}