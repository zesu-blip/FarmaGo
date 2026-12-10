using FarmaGo.Models;

namespace FarmaGo.Data
{
    // Veritabanı boşsa örnek ilaç, eczane ve stok ekler.
    public static class VeriYukleyici
    {
        public static void Yukle(FarmaGoDbContext db)
        {
            // Daha önce veri eklendiyse tekrar ekleme
            if (db.Ilaclar.Any()) return;

            // Kategoriler
            var agriKesici = new IlacKategorisi { Ad = "Ağrı Kesici" };
            var soguk = new IlacKategorisi { Ad = "Soğuk Algınlığı" };
            var vitamin = new IlacKategorisi { Ad = "Vitamin ve Takviye" };
            var antibiyotik = new IlacKategorisi { Ad = "Antibiyotik" };

            // İlaçlar
            var parasetamol = new Ilac { Ad = "Parasetamol 500 mg", Aciklama = "Ağrı ve ateş düşürücü.", Fiyat = 45.90m, ReceteGerekliMi = false, Kategori = agriKesici };
            var ibuprofen = new Ilac { Ad = "İbuprofen 400 mg", Aciklama = "Ağrı ve iltihap giderici.", Fiyat = 62.50m, ReceteGerekliMi = false, Kategori = agriKesici };
            var gripTableti = new Ilac { Ad = "Grip Tableti", Aciklama = "Grip belirtilerini hafifletir.", Fiyat = 89.00m, ReceteGerekliMi = false, Kategori = soguk };
            var burunSpreyi = new Ilac { Ad = "Burun Spreyi", Aciklama = "Burun tıkanıklığına karşı.", Fiyat = 74.75m, ReceteGerekliMi = false, Kategori = soguk };
            var cVitamini = new Ilac { Ad = "C Vitamini 1000 mg", Aciklama = "Bağışıklık desteği.", Fiyat = 120.00m, ReceteGerekliMi = false, Kategori = vitamin };
            var dVitamini = new Ilac { Ad = "D Vitamini 1000 IU", Aciklama = "D vitamini takviyesi.", Fiyat = 98.30m, ReceteGerekliMi = false, Kategori = vitamin };
            var amoksisilin = new Ilac { Ad = "Amoksisilin 500 mg", Aciklama = "Antibiyotik, reçete ile satılır.", Fiyat = 135.00m, ReceteGerekliMi = true, Kategori = antibiyotik };
            var azitromisin = new Ilac { Ad = "Azitromisin 250 mg", Aciklama = "Antibiyotik, reçete ile satılır.", Fiyat = 158.40m, ReceteGerekliMi = true, Kategori = antibiyotik };

            // Eczaneler (demo koordinatlar)
            var eczane1 = new Eczane { Ad = "Yeşil Hayat Eczanesi", AcikAdres = "Osmangazi, Atatürk Cad. No:12", Telefon = "0224 000 00 01", Enlem = 40.1826, Boylam = 29.0665 };
            var eczane2 = new Eczane { Ad = "Şifa Eczanesi", AcikAdres = "Nilüfer, İhsaniye Mah. No:5", Telefon = "0224 000 00 02", Enlem = 40.2134, Boylam = 28.9857 };
            var eczane3 = new Eczane { Ad = "Merkez Eczanesi", AcikAdres = "Yıldırım, Fevzi Çakmak Cad. No:20", Telefon = "0224 000 00 03", Enlem = 40.1906, Boylam = 29.0911 };
            var eczane4 = new Eczane { Ad = "Kampüs Eczanesi", AcikAdres = "Nilüfer, Görükle Mah. No:8", Telefon = "0224 000 00 04", Enlem = 40.2210, Boylam = 28.8540 };

            // Stoklar (eczane, ilaç, miktar)
            var stoklar = new List<Stok>
            {
                StokOlustur(eczane1, parasetamol, 50),
                StokOlustur(eczane1, ibuprofen, 8),      // az kaldı
                StokOlustur(eczane1, cVitamini, 30),
                StokOlustur(eczane1, amoksisilin, 15),

                StokOlustur(eczane2, parasetamol, 0),    // stokta yok
                StokOlustur(eczane2, gripTableti, 40),
                StokOlustur(eczane2, burunSpreyi, 25),
                StokOlustur(eczane2, azitromisin, 12),

                StokOlustur(eczane3, ibuprofen, 35),
                StokOlustur(eczane3, dVitamini, 20),
                StokOlustur(eczane3, gripTableti, 5),    // az kaldı
                StokOlustur(eczane3, amoksisilin, 0),    // stokta yok

                StokOlustur(eczane4, parasetamol, 60),
                StokOlustur(eczane4, cVitamini, 18),
                StokOlustur(eczane4, dVitamini, 9),      // az kaldı
                StokOlustur(eczane4, burunSpreyi, 30)
            };

            db.Eczaneler.AddRange(eczane1, eczane2, eczane3, eczane4);
            db.Ilaclar.AddRange(parasetamol, ibuprofen, gripTableti, burunSpreyi,
                                cVitamini, dVitamini, amoksisilin, azitromisin);
            db.Stoklar.AddRange(stoklar);

            db.SaveChanges();
        }

        // Stok nesnesi üretir. Miktar private set olduğu için MiktarAyarla ile verilir.
        private static Stok StokOlustur(Eczane eczane, Ilac ilac, int miktar)
        {
            var stok = new Stok { Eczane = eczane, Ilac = ilac };
            stok.MiktarAyarla(miktar);
            return stok;
        }
    }
}