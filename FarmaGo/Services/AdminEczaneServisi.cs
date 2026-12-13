using System.Globalization;
using FarmaGo.Data;
using FarmaGo.Models;
using FarmaGo.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FarmaGo.Services
{
    public interface IAdminEczaneServisi
    {
        List<AdminEczaneSatiri> Listele();
        EczaneFormViewModel YeniForm();
        EczaneFormViewModel? DuzenleFormu(int id);
        void FormuDoldur(EczaneFormViewModel model);
        (bool Basarili, string Mesaj) Kaydet(EczaneFormViewModel model, double enlem, double boylam);
    }

    public class AdminEczaneServisi : IAdminEczaneServisi
    {
        private readonly FarmaGoDbContext _db;

        public AdminEczaneServisi(FarmaGoDbContext db)
        {
            _db = db;
        }

        public List<AdminEczaneSatiri> Listele()
        {
            var eczaneler = _db.Eczaneler
                .Include(e => e.Eczaci)
                .Include(e => e.Stoklar)
                .OrderBy(e => e.Ad)
                .ToList();

            return eczaneler.Select(e => new AdminEczaneSatiri
            {
                Id = e.Id,
                Ad = e.Ad,
                AcikAdres = e.AcikAdres,
                Telefon = e.Telefon,
                EczaciAdi = e.Eczaci == null ? null : $"{e.Eczaci.Ad} {e.Eczaci.Soyad}",
                StokKalemSayisi = e.Stoklar.Count
            }).ToList();
        }

        public EczaneFormViewModel YeniForm()
        {
            return new EczaneFormViewModel
            {
                Eczacilar = EczaciSecenekleri(null)
            };
        }

        public EczaneFormViewModel? DuzenleFormu(int id)
        {
            var eczane = _db.Eczaneler.FirstOrDefault(e => e.Id == id);
            if (eczane == null) return null;

            return new EczaneFormViewModel
            {
                Id = eczane.Id,
                Ad = eczane.Ad,
                AcikAdres = eczane.AcikAdres,
                Telefon = eczane.Telefon,
                // Noktalı yazım: 40.188500
                EnlemMetni = eczane.Enlem.ToString("0.000000", CultureInfo.InvariantCulture),
                BoylamMetni = eczane.Boylam.ToString("0.000000", CultureInfo.InvariantCulture),
                EczaciId = eczane.EczaciId,
                Eczacilar = EczaciSecenekleri(eczane.EczaciId)
            };
        }

        // Hatalı formu geri gösterirken eczacı listesini yeniden doldurur
        public void FormuDoldur(EczaneFormViewModel model)
        {
            string? mevcut = model.Id == 0
                ? null
                : _db.Eczaneler.Where(e => e.Id == model.Id).Select(e => e.EczaciId).FirstOrDefault();

            model.Eczacilar = EczaciSecenekleri(mevcut);
        }

        public (bool Basarili, string Mesaj) Kaydet(EczaneFormViewModel model, double enlem, double boylam)
        {
            string? eczaciId = string.IsNullOrEmpty(model.EczaciId) ? null : model.EczaciId;

            if (eczaciId != null)
            {
                if (!_db.Eczacilar.Any(c => c.Id == eczaciId))
                    return (false, "Seçilen eczacı bulunamadı.");

                // Bir eczacı sadece tek eczanenin sahibi olabilir
                if (_db.Eczaneler.Any(e => e.EczaciId == eczaciId && e.Id != model.Id))
                    return (false, "Bu eczacı başka bir eczaneye atanmış.");
            }

            Eczane eczane;
            if (model.Id == 0)
            {
                eczane = new Eczane();
                _db.Eczaneler.Add(eczane);
            }
            else
            {
                var mevcut = _db.Eczaneler.FirstOrDefault(e => e.Id == model.Id);
                if (mevcut == null)
                    return (false, "Eczane bulunamadı.");
                eczane = mevcut;
            }

            eczane.Ad = model.Ad.Trim();
            eczane.AcikAdres = model.AcikAdres.Trim();
            eczane.Telefon = model.Telefon.Trim();
            eczane.Enlem = enlem;
            eczane.Boylam = boylam;
            eczane.EczaciId = eczaciId;

            _db.SaveChanges();

            return (true, model.Id == 0 ? "Eczane eklendi." : "Eczane güncellendi.");
        }

        // Henüz eczanesi olmayan eczacılar (düzenlerken eczanenin kendi eczacısı da listede kalır)
        private List<SelectListItem> EczaciSecenekleri(string? mevcutEczaciId)
        {
            var atananlar = _db.Eczaneler
                .Where(e => e.EczaciId != null)
                .Select(e => e.EczaciId!)
                .ToList();

            return _db.Eczacilar
                .ToList()
                .Where(c => !atananlar.Contains(c.Id) || c.Id == mevcutEczaciId)
                .OrderBy(c => c.Ad)
                .Select(c => new SelectListItem
                {
                    Value = c.Id,
                    Text = $"{c.Ad} {c.Soyad} ({c.Email})"
                })
                .ToList();
        }
    }
}