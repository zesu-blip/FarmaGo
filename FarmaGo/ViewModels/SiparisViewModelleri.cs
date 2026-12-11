using FarmaGo.Models;
using FarmaGo.Models.Enums;

namespace FarmaGo.ViewModels
{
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

        public string DurumYazisi => Durum switch
        {
            SiparisDurumu.Hazirlaniyor => "Hazırlanıyor",
            SiparisDurumu.KuryeyeVerildi => "Kuryeye verildi",
            SiparisDurumu.TeslimEdildi => "Teslim edildi",
            _ => ""
        };

        // İlerleme çubuğu için yüzde
        public int Ilerleme => Durum switch
        {
            SiparisDurumu.Hazirlaniyor => 33,
            SiparisDurumu.KuryeyeVerildi => 66,
            SiparisDurumu.TeslimEdildi => 100,
            _ => 0
        };
    }
}