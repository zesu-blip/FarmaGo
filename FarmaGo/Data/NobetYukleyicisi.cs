using FarmaGo.Models;

namespace FarmaGo.Data
{
    // Tablo boşsa önümüzdeki 7 gün için örnek nöbet çizelgesi oluşturur (her gün bir eczane).
    public static class NobetYukleyici
    {
        public static void Yukle(FarmaGoDbContext db)
        {
            if (db.NobetKayitlari.Any()) return;

            var eczaneler = db.Eczaneler.OrderBy(e => e.Id).ToList();
            if (!eczaneler.Any()) return;

            for (int gun = 0; gun < 7; gun++)
            {
                db.NobetKayitlari.Add(new NobetKaydi
                {
                    Eczane = eczaneler[gun % eczaneler.Count],
                    Baslangic = DateTime.Today.AddDays(gun),
                    Bitis = DateTime.Today.AddDays(gun + 1)
                });
            }

            db.SaveChanges();
        }
    }
}