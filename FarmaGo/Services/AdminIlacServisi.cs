using System.Globalization;
using FarmaGo.Data;
using FarmaGo.Models;
using FarmaGo.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FarmaGo.Services
{
    public interface IAdminIlacServisi
    {
        List<AdminIlacSatiri> Listele(string? arama);
        AdminIlacFormViewModel YeniForm();
        AdminIlacFormViewModel? DuzenleFormu(int id);
        void KategorileriDoldur(AdminIlacFormViewModel model);
        (bool Basarili, string Mesaj) Kaydet(AdminIlacFormViewModel model, decimal fiyat);
        (bool Basarili, string Mesaj) Sil(int id);
    }

    public class AdminIlacServisi : IAdminIlacServisi
    {
        private readonly FarmaGoDbContext _db;
        private readonly IGorselDepolama _gorselDepolama;

        public AdminIlacServisi(FarmaGoDbContext db, IGorselDepolama gorselDepolama)
        {
            _db = db;
            _gorselDepolama = gorselDepolama;
        }

        public List<AdminIlacSatiri> Listele(string? arama)
        {
            var sorgu = _db.Ilaclar
                .Include(i => i.Kategori)
                .Include(i => i.Stoklar)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(arama))
                sorgu = sorgu.Where(i => i.Ad.Contains(arama));

            return sorgu
                .OrderBy(i => i.Ad)
                .ToList()
                .Select(i => new AdminIlacSatiri
                {
                    Id = i.Id,
                    Ad = i.Ad,
                    KategoriAdi = i.Kategori?.Ad ?? "",
                    Fiyat = i.Fiyat,
                    ReceteGerekliMi = i.ReceteGerekliMi,
                    GorselYolu = i.GorselYolu,
                    EczaneSayisi = i.Stoklar.Count
                })
                .ToList();
        }

        public AdminIlacFormViewModel YeniForm()
        {
            return new AdminIlacFormViewModel { Kategoriler = KategoriListesi() };
        }

        public AdminIlacFormViewModel? DuzenleFormu(int id)
        {
            var ilac = _db.Ilaclar.FirstOrDefault(i => i.Id == id);
            if (ilac == null) return null;

            return new AdminIlacFormViewModel
            {
                Id = ilac.Id,
                Ad = ilac.Ad,
                Aciklama = ilac.Aciklama,
                EtkenMadde = ilac.EtkenMadde,
                // Türkçe yazımla göster: 45,90
                FiyatMetni = ilac.Fiyat.ToString("0.00", CultureInfo.GetCultureInfo("tr-TR")),
                KategoriId = ilac.KategoriId,
                ReceteGerekliMi = ilac.ReceteGerekliMi,
                MevcutGorsel = ilac.GorselYolu,
                Kategoriler = KategoriListesi()
            };
        }

        public void KategorileriDoldur(AdminIlacFormViewModel model)
        {
            model.Kategoriler = KategoriListesi();
        }

        public (bool Basarili, string Mesaj) Kaydet(AdminIlacFormViewModel model, decimal fiyat)
        {
            if (!_db.IlacKategorileri.Any(k => k.Id == model.KategoriId))
                return (false, "Seçilen kategori bulunamadı.");

            var ad = model.Ad.Trim();

            // Aynı adda başka ilaç olamaz (büyük/küçük harf farkı önemsenmez)
            if (_db.Ilaclar.Any(i => i.Ad == ad && i.Id != model.Id))
                return (false, "Bu adda bir ilaç zaten var.");

            Ilac ilac;
            if (model.Id == 0)
            {
                ilac = new Ilac();
                _db.Ilaclar.Add(ilac);
            }
            else
            {
                var mevcut = _db.Ilaclar.FirstOrDefault(i => i.Id == model.Id);
                if (mevcut == null)
                    return (false, "İlaç bulunamadı.");
                ilac = mevcut;
            }

            // Önce diğer kontroller geçti, şimdi yeni fotoğraf varsa kaydet
            string? yeniDosya = null;
            if (model.Gorsel != null && model.Gorsel.Length > 0)
            {
                var gorselSonuc = _gorselDepolama.IlacGorseliKaydet(model.Gorsel);
                if (!gorselSonuc.Basarili)
                {
                    // Henüz kaydedilmemiş yeni ilaç takip edilmesin
                    if (model.Id == 0) _db.Ilaclar.Remove(ilac);
                    return (false, gorselSonuc.Mesaj);
                }
                yeniDosya = gorselSonuc.DosyaAdi;
            }

            string? eskiDosya = ilac.GorselYolu;

            ilac.Ad = ad;
            ilac.Aciklama = string.IsNullOrWhiteSpace(model.Aciklama) ? null : model.Aciklama.Trim();
            ilac.EtkenMadde = string.IsNullOrWhiteSpace(model.EtkenMadde) ? null : model.EtkenMadde.Trim();
            ilac.Fiyat = fiyat;
            ilac.KategoriId = model.KategoriId;
            ilac.ReceteGerekliMi = model.ReceteGerekliMi;

            if (yeniDosya != null)
                ilac.GorselYolu = yeniDosya;
            else if (model.GorseliKaldir)
                ilac.GorselYolu = null;

            _db.SaveChanges();

            // Kayıt başarılı oldu, değişen ya da kaldırılan eski dosyayı sil
            if (eskiDosya != null && ilac.GorselYolu != eskiDosya)
                _gorselDepolama.IlacGorseliSil(eskiDosya);

            return (true, model.Id == 0 ? "İlaç eklendi." : "İlaç güncellendi.");
        }

        public (bool Basarili, string Mesaj) Sil(int id)
        {
            var ilac = _db.Ilaclar.FirstOrDefault(i => i.Id == id);
            if (ilac == null)
                return (false, "İlaç bulunamadı.");

            // Geçmiş siparişler ve reçeteler bozulmasın
            if (_db.SiparisDetaylari.Any(d => d.IlacId == id) || _db.ReceteDetaylari.Any(d => d.IlacId == id))
                return (false, "Siparişte ya da reçetede kullanılmış bir ilaç silinemez.");

            var gorsel = ilac.GorselYolu;

            // Eczanelerdeki stok satırları da birlikte silinir
            _db.Ilaclar.Remove(ilac);
            _db.SaveChanges();

            // İlaçla birlikte fotoğrafı da silinir
            _gorselDepolama.IlacGorseliSil(gorsel);

            return (true, "İlaç silindi.");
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