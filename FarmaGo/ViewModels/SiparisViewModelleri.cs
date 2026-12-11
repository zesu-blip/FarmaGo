using FarmaGo.Models;
using FarmaGo.Models.Enums;

namespace FarmaGo.ViewModels
{
    // Durum yazısı ve rengi tek yerden gelsin diye
    public static class SiparisDurumMetni
    {
        public static string Yazi(SiparisDurumu durum) => durum switch
        {
            SiparisDurumu.Hazirlaniyor => "Hazırlanıyor",
            SiparisDurumu.KuryeyeVerildi => "Kuryeye verildi",
            SiparisDurumu.TeslimEdildi => "Teslim edildi",
            _ => ""
        };

        public static string Renk(SiparisDurumu durum) => durum switch
        {
            SiparisDurumu.Hazirlaniyor => "bg-warning text-dark",
            SiparisDurumu.KuryeyeVerildi => "bg-info text-dark",
            SiparisDurumu.TeslimEdildi => "bg-success",
            _ => "bg-secondary"
        };
    }

    // Sipariş onay sayfası: sepet özeti + adres seçimi
    public class SiparisOlusturViewModel
    {
        public SepetViewModel Sepet { get; set; } = new();
        public List<Adres> Adresler { get; set; } = new();
    }

    public class SiparisKalemSatiri
    {
        public string IlacAdi { get; set; } = string.Empty;
        public int Adet { get; set; }
        public decimal BirimFiyat { get; set; }
        public decimal AraToplam => Adet * BirimFiyat;
    }

    // Sipariş detay ve takip sayfası
    public class SiparisDetayViewModel
    {
        public int Id { get; set; }
        public DateTime Tarih { get; set; }

        public string EczaneAdi { get; set; } = string.Empty;
        public string EczaneAdres { get; set; } = string.Empty;
        public string EczaneTelefon { get; set; } = string.Empty;

        public string AdresBasligi { get; set; } = string.Empty;
        public string TeslimatAdresi { get; set; } = string.Empty;

        public SiparisDurumu Durum { get; set; }
        public DateTime TahminiTeslimat { get; set; }
        public decimal Toplam { get; set; }

        public List<SiparisKalemSatiri> Satirlar { get; set; } = new();

        public string DurumYazisi => SiparisDurumMetni.Yazi(Durum);

        // İlerleme çubuğu için yüzde
        public int Ilerleme => Durum switch
        {
            SiparisDurumu.Hazirlaniyor => 33,
            SiparisDurumu.KuryeyeVerildi => 66,
            SiparisDurumu.TeslimEdildi => 100,
            _ => 0
        };
    }

    // Müşterinin sipariş listesindeki satır
    public class SiparisOzetSatiri
    {
        public int Id { get; set; }
        public DateTime Tarih { get; set; }
        public string EczaneAdi { get; set; } = string.Empty;
        public decimal Toplam { get; set; }
        public SiparisDurumu Durum { get; set; }

        public string DurumYazisi => SiparisDurumMetni.Yazi(Durum);
        public string DurumRenk => SiparisDurumMetni.Renk(Durum);
    }

    // Eczacının sipariş ekranındaki kart
    public class EczaciSiparisSatiri
    {
        public int Id { get; set; }
        public DateTime Tarih { get; set; }
        public string MusteriAdSoyad { get; set; } = string.Empty;
        public string AdresBasligi { get; set; } = string.Empty;
        public string TeslimatAdresi { get; set; } = string.Empty;
        public decimal Toplam { get; set; }
        public SiparisDurumu Durum { get; set; }
        public List<string> Urunler { get; set; } = new();

        public string DurumYazisi => SiparisDurumMetni.Yazi(Durum);
        public string DurumRenk => SiparisDurumMetni.Renk(Durum);

        // Eczacının basacağı düğmenin yazısı. Sipariş teslim edildiyse null.
        public string? SonrakiAdimYazisi => Durum switch
        {
            SiparisDurumu.Hazirlaniyor => "Kuryeye ver",
            SiparisDurumu.KuryeyeVerildi => "Teslim edildi olarak işaretle",
            _ => null
        };
    }
}