using FarmaGo.Models.Enums;

namespace FarmaGo.ViewModels
{
    // Yönetim ana sayfasındaki özet sayılar
    public class AdminOzetViewModel
    {
        public int EczaneSayisi { get; set; }
        public int IlacSayisi { get; set; }
        public int MusteriSayisi { get; set; }
        public int EczaciSayisi { get; set; }
        public int SiparisSayisi { get; set; }
        public int AktifSiparisSayisi { get; set; }
        public decimal ToplamCiro { get; set; }
        public int BekleyenReceteSayisi { get; set; }
        public int KritikStokSayisi { get; set; }
    }

    // Raporlardaki çubuk grafik satırı
    public class RaporSatiri
    {
        public string Ad { get; set; } = string.Empty;
        public string DegerYazisi { get; set; } = string.Empty;

        // Çubuğun doluluğu (0-100)
        public int Oran { get; set; }
    }

    public class GunSatiri
    {
        public DateTime Gun { get; set; }
        public int SiparisSayisi { get; set; }
        public decimal Tutar { get; set; }
        public int Oran { get; set; }
    }

    public class AdminRaporViewModel
    {
        public List<RaporSatiri> EnCokSiparisEdilenIlaclar { get; set; } = new();
        public List<RaporSatiri> EczaneCirolari { get; set; } = new();
        public List<GunSatiri> SonYediGun { get; set; } = new();
    }

    // Admin sipariş listesindeki satır
    public class AdminSiparisSatiri
    {
        public int Id { get; set; }
        public DateTime Tarih { get; set; }
        public string MusteriAdSoyad { get; set; } = string.Empty;
        public string EczaneAdi { get; set; } = string.Empty;
        public decimal Toplam { get; set; }
        public SiparisDurumu Durum { get; set; }

        public string DurumYazisi => SiparisDurumMetni.Yazi(Durum);
        public string DurumRenk => SiparisDurumMetni.Renk(Durum);
    }

    public class AdminSiparisListeViewModel
    {
        public List<AdminSiparisSatiri> Siparisler { get; set; } = new();

        // null ise tüm durumlar
        public SiparisDurumu? SeciliDurum { get; set; }

        public decimal ToplamTutar => Siparisler.Sum(s => s.Toplam);
    }

    // Müşterinin sipariş detayına müşteri bilgisini ekler
    public class AdminSiparisDetayViewModel : SiparisDetayViewModel
    {
        public string MusteriAdSoyad { get; set; } = string.Empty;
        public string MusteriEposta { get; set; } = string.Empty;
    }
}