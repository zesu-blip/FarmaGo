using FarmaGo.Models;

namespace FarmaGo.Data
{
    // Örnek ilaçlara etken madde yazar ve alternatif ilaç demosu için bir ilaç ekler.
    // Sadece hiçbir ilaçta etken madde yokken (ilk çalıştırmada) çalışır.
    public static class EtkenMaddeYukleyici
    {
        private static readonly Dictionary<string, string> Eslesmeler = new()
        {
            ["Parasetamol 500 mg"] = "Parasetamol",
            ["İbuprofen 400 mg"] = "İbuprofen",
            ["Burun Spreyi"] = "Ksilometazolin",
            ["C Vitamini 1000 mg"] = "Askorbik asit",
            ["D Vitamini 1000 IU"] = "Kolekalsiferol",
            ["Amoksisilin 500 mg"] = "Amoksisilin",
            ["Azitromisin 250 mg"] = "Azitromisin"
        };

        public static void Yukle(FarmaGoDbContext db)
        {
            // Daha önce etken madde girildiyse dokunma
            if (db.Ilaclar.Any(i => i.EtkenMadde != null)) return;

            // 1) Bilinen ilaçlara etken madde yaz
            foreach (var ilac in db.Ilaclar.ToList())
            {
                if (Eslesmeler.TryGetValue(ilac.Ad, out var etkenMadde))
                    ilac.EtkenMadde = etkenMadde;
            }

            // 2) Demo: Parasetamol 500 mg'a alternatif bir ilaç ekle
            var parasetamol = db.Ilaclar.FirstOrDefault(i => i.Ad == "Parasetamol 500 mg");
            if (parasetamol != null && !db.Ilaclar.Any(i => i.Ad == "Parasetamol 500 mg Film Tablet"))
            {
                var alternatif = new Ilac
                {
                    Ad = "Parasetamol 500 mg Film Tablet",
                    Aciklama = "Ağrı ve ateş düşürücü (alternatif marka).",
                    EtkenMadde = "Parasetamol",
                    Fiyat = 39.90m,
                    ReceteGerekliMi = false,
                    KategoriId = parasetamol.KategoriId
                };
                db.Ilaclar.Add(alternatif);

                var eczaneler = db.Eczaneler.ToList();
                var stoklar = new[] { ("Şifa Eczanesi", 30), ("Merkez Eczanesi", 20) };

                foreach (var (eczaneAdi, miktar) in stoklar)
                {
                    var eczane = eczaneler.FirstOrDefault(e => e.Ad == eczaneAdi);
                    if (eczane == null) continue;

                    var stok = new Stok { Eczane = eczane, Ilac = alternatif };
                    stok.MiktarAyarla(miktar);
                    db.Stoklar.Add(stok);
                }
            }

            db.SaveChanges();
        }
    }
}