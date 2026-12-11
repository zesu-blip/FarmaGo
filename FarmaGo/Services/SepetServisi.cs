using System.Text.Json;
using FarmaGo.Data;
using FarmaGo.ViewModels;

namespace FarmaGo.Services
{
    // Oturumda JSON olarak saklanan sepet bilgisi
    public class SepetKalemi
    {
        public int IlacId { get; set; }
        public int Adet { get; set; }
    }

    public class SepetOturum
    {
        public int EczaneId { get; set; }
        public List<SepetKalemi> Kalemler { get; set; } = new();
    }

    public interface ISepetServisi
    {
        SepetViewModel Getir();
        (bool Basarili, string Mesaj) Ekle(int eczaneId, int ilacId);
        (bool Basarili, string Mesaj) AdetGuncelle(int ilacId, int adet);
        void Cikar(int ilacId);
        void Bosalt();
    }

    public class SepetServisi : ISepetServisi
    {
        private const string OturumAnahtari = "Sepet";

        private readonly FarmaGoDbContext _db;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SepetServisi(FarmaGoDbContext db, IHttpContextAccessor httpContextAccessor)
        {
            _db = db;
            _httpContextAccessor = httpContextAccessor;
        }

        private ISession Oturum => _httpContextAccessor.HttpContext!.Session;

        private SepetOturum Oku()
        {
            var json = Oturum.GetString(OturumAnahtari);
            if (string.IsNullOrEmpty(json)) return new SepetOturum();
            return JsonSerializer.Deserialize<SepetOturum>(json) ?? new SepetOturum();
        }

        private void Yaz(SepetOturum sepet)
        {
            Oturum.SetString(OturumAnahtari, JsonSerializer.Serialize(sepet));
        }

        public SepetViewModel Getir()
        {
            var sepet = Oku();
            var model = new SepetViewModel();
            if (!sepet.Kalemler.Any()) return model;

            var eczane = _db.Eczaneler.FirstOrDefault(e => e.Id == sepet.EczaneId);
            model.EczaneId = sepet.EczaneId;
            model.EczaneAdi = eczane?.Ad;

            var idler = sepet.Kalemler.Select(k => k.IlacId).ToList();
            var ilaclar = _db.Ilaclar.Where(i => idler.Contains(i.Id)).ToList();

            foreach (var kalem in sepet.Kalemler)
            {
                var ilac = ilaclar.FirstOrDefault(i => i.Id == kalem.IlacId);
                if (ilac == null) continue;

                model.Satirlar.Add(new SepetSatiri
                {
                    IlacId = ilac.Id,
                    IlacAdi = ilac.Ad,
                    BirimFiyat = ilac.Fiyat,
                    Adet = kalem.Adet,
                    ReceteGerekliMi = ilac.ReceteGerekliMi
                });
            }

            return model;
        }

        public (bool Basarili, string Mesaj) Ekle(int eczaneId, int ilacId)
        {
            var stok = _db.Stoklar.FirstOrDefault(s => s.EczaneId == eczaneId && s.IlacId == ilacId);
            if (stok == null || !stok.StoktaVarMi)
                return (false, "Bu ilaç seçilen eczanede stokta yok.");

            var sepet = Oku();

            // Sepet tek eczaneye ait olabilir
            if (sepet.Kalemler.Any() && sepet.EczaneId != eczaneId)
                return (false, "Sepetinde başka bir eczanenin ürünleri var. Önce sepetini boşaltmalısın.");

            if (!sepet.Kalemler.Any())
                sepet.EczaneId = eczaneId;

            var kalem = sepet.Kalemler.FirstOrDefault(k => k.IlacId == ilacId);
            int yeniAdet = (kalem?.Adet ?? 0) + 1;

            if (yeniAdet > stok.Miktar)
                return (false, "Bu eczanede istediğin kadar ürün yok.");

            if (kalem == null)
                sepet.Kalemler.Add(new SepetKalemi { IlacId = ilacId, Adet = 1 });
            else
                kalem.Adet = yeniAdet;

            Yaz(sepet);
            return (true, "Ürün sepete eklendi.");
        }

        public (bool Basarili, string Mesaj) AdetGuncelle(int ilacId, int adet)
        {
            var sepet = Oku();
            var kalem = sepet.Kalemler.FirstOrDefault(k => k.IlacId == ilacId);
            if (kalem == null)
                return (false, "Ürün sepette bulunamadı.");

            // 0 ve altı: üründen vazgeç
            if (adet <= 0)
            {
                Cikar(ilacId);
                return (true, "Ürün sepetten çıkarıldı.");
            }

            var stok = _db.Stoklar.FirstOrDefault(s => s.EczaneId == sepet.EczaneId && s.IlacId == ilacId);
            if (stok == null || adet > stok.Miktar)
            {
                int mevcut = stok?.Miktar ?? 0;
                return (false, $"Bu eczanede en fazla {mevcut} adet var.");
            }

            kalem.Adet = adet;
            Yaz(sepet);
            return (true, "Sepet güncellendi.");
        }

        public void Cikar(int ilacId)
        {
            var sepet = Oku();
            sepet.Kalemler.RemoveAll(k => k.IlacId == ilacId);
            if (!sepet.Kalemler.Any()) sepet.EczaneId = 0;
            Yaz(sepet);
        }

        public void Bosalt()
        {
            Oturum.Remove(OturumAnahtari);
        }
    }
}