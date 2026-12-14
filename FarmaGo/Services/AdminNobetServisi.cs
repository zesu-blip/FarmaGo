using System.Globalization;
using FarmaGo.Data;
using FarmaGo.Models;
using FarmaGo.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FarmaGo.Services
{
    public interface IAdminNobetServisi
    {
        AdminNobetViewModel Getir();
        (bool Basarili, string Mesaj) Ekle(int eczaneId, string? baslangic, string? bitis);
        (bool Basarili, string Mesaj) Sil(int id);
    }

    public class AdminNobetServisi : IAdminNobetServisi
    {
        private const int EnFazlaGun = 7;

        private readonly FarmaGoDbContext _db;

        public AdminNobetServisi(FarmaGoDbContext db)
        {
            _db = db;
        }

        public AdminNobetViewModel Getir()
        {
            var simdi = DateTime.Now;

            // Son 7 günden bu yana biten kayıtlar ve ileride olanlar
            var kayitlar = _db.NobetKayitlari
                .Include(n => n.Eczane)
                .Where(n => n.Bitis >= simdi.AddDays(-7))
                .OrderByDescending(n => n.Baslangic)
                .ToList();

            return new AdminNobetViewModel
            {
                Kayitlar = kayitlar.Select(n => new AdminNobetSatiri
                {
                    Id = n.Id,
                    EczaneAdi = n.Eczane?.Ad ?? "",
                    Baslangic = n.Baslangic,
                    Bitis = n.Bitis,
                    Durum = n.SuAnNobetciMi(simdi) ? "Şu an nöbetçi" : n.Baslangic > simdi ? "Yaklaşan" : "Bitti",
                    DurumRenk = n.SuAnNobetciMi(simdi) ? "bg-success" : n.Baslangic > simdi ? "bg-info text-dark" : "bg-secondary"
                }).ToList(),

                Eczaneler = _db.Eczaneler
                    .OrderBy(e => e.Ad)
                    .Select(e => new SelectListItem { Value = e.Id.ToString(), Text = e.Ad })
                    .ToList(),

                // Nöbetler genelde sabah 09:00'da başlar ve ertesi sabah biter
                VarsayilanBaslangic = DateTime.Today.AddHours(9).ToString("yyyy-MM-dd'T'HH:mm", CultureInfo.InvariantCulture),
                VarsayilanBitis = DateTime.Today.AddDays(1).AddHours(9).ToString("yyyy-MM-dd'T'HH:mm", CultureInfo.InvariantCulture)
            };
        }

        public (bool Basarili, string Mesaj) Ekle(int eczaneId, string? baslangic, string? bitis)
        {
            if (!_db.Eczaneler.Any(e => e.Id == eczaneId))
                return (false, "Lütfen bir eczane seç.");

            if (!TarihCoz(baslangic, out var bas) || !TarihCoz(bitis, out var bit))
                return (false, "Başlangıç ve bitiş tarih-saatini seç.");

            if (bit <= bas)
                return (false, "Bitiş, başlangıçtan sonra olmalı.");

            if ((bit - bas).TotalDays > EnFazlaGun)
                return (false, $"Bir nöbet kaydı en fazla {EnFazlaGun} gün olabilir.");

            // Aynı eczane için çakışan kayıt olamaz
            if (_db.NobetKayitlari.Any(n => n.EczaneId == eczaneId && n.Baslangic < bit && n.Bitis > bas))
                return (false, "Bu eczane için bu aralıkta zaten bir nöbet kaydı var.");

            _db.NobetKayitlari.Add(new NobetKaydi
            {
                EczaneId = eczaneId,
                Baslangic = bas,
                Bitis = bit
            });
            _db.SaveChanges();

            return (true, "Nöbet kaydı eklendi.");
        }

        public (bool Basarili, string Mesaj) Sil(int id)
        {
            var kayit = _db.NobetKayitlari.FirstOrDefault(n => n.Id == id);
            if (kayit == null)
                return (false, "Nöbet kaydı bulunamadı.");

            _db.NobetKayitlari.Remove(kayit);
            _db.SaveChanges();
            return (true, "Nöbet kaydı silindi.");
        }

        // Tarayıcının gönderdiği "2026-12-14T09:00" biçimini çözer
        private static bool TarihCoz(string? metin, out DateTime tarih)
        {
            tarih = default;
            return !string.IsNullOrWhiteSpace(metin)
                   && DateTime.TryParse(metin, CultureInfo.InvariantCulture, DateTimeStyles.None, out tarih);
        }
    }
}