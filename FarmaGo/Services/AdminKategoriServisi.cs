using FarmaGo.Data;
using FarmaGo.Models;
using FarmaGo.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FarmaGo.Services
{
    public interface IAdminKategoriServisi
    {
        List<AdminKategoriSatiri> Listele();
        (bool Basarili, string Mesaj) Ekle(string? ad);
        (bool Basarili, string Mesaj) AdDegistir(int id, string? ad);
        (bool Basarili, string Mesaj) Sil(int id);
    }

    public class AdminKategoriServisi : IAdminKategoriServisi
    {
        private readonly FarmaGoDbContext _db;

        public AdminKategoriServisi(FarmaGoDbContext db)
        {
            _db = db;
        }

        public List<AdminKategoriSatiri> Listele()
        {
            return _db.IlacKategorileri
                .Include(k => k.Ilaclar)
                .OrderBy(k => k.Ad)
                .ToList()
                .Select(k => new AdminKategoriSatiri
                {
                    Id = k.Id,
                    Ad = k.Ad,
                    IlacSayisi = k.Ilaclar.Count
                })
                .ToList();
        }

        public (bool Basarili, string Mesaj) Ekle(string? ad)
        {
            var temiz = ad?.Trim();
            var hata = AdKontrol(temiz, 0);
            if (hata != null) return (false, hata);

            _db.IlacKategorileri.Add(new IlacKategorisi { Ad = temiz! });
            _db.SaveChanges();
            return (true, "Kategori eklendi.");
        }

        public (bool Basarili, string Mesaj) AdDegistir(int id, string? ad)
        {
            var kategori = _db.IlacKategorileri.FirstOrDefault(k => k.Id == id);
            if (kategori == null)
                return (false, "Kategori bulunamadı.");

            var temiz = ad?.Trim();
            var hata = AdKontrol(temiz, id);
            if (hata != null) return (false, hata);

            kategori.Ad = temiz!;
            _db.SaveChanges();
            return (true, "Kategori adı güncellendi.");
        }

        public (bool Basarili, string Mesaj) Sil(int id)
        {
            var kategori = _db.IlacKategorileri.FirstOrDefault(k => k.Id == id);
            if (kategori == null)
                return (false, "Kategori bulunamadı.");

            // İçinde ilaç varsa silinirse ilaçlar da giderdi, o yüzden engelle
            if (_db.Ilaclar.Any(i => i.KategoriId == id))
                return (false, "İçinde ilaç olan kategori silinemez. Önce ilaçları başka kategoriye taşı.");

            _db.IlacKategorileri.Remove(kategori);
            _db.SaveChanges();
            return (true, "Kategori silindi.");
        }

        // Ad boş mu, çok uzun mu, aynı adda başka kategori var mı?
        private string? AdKontrol(string? ad, int haricId)
        {
            if (string.IsNullOrWhiteSpace(ad))
                return "Kategori adı boş olamaz.";
            if (ad.Length > 100)
                return "Kategori adı en fazla 100 karakter olabilir.";
            if (_db.IlacKategorileri.Any(k => k.Ad == ad && k.Id != haricId))
                return "Bu adda bir kategori zaten var.";
            return null;
        }
    }
}