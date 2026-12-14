using Microsoft.AspNetCore.Mvc.Rendering;

namespace FarmaGo.ViewModels
{
    // ---- Müşteri tarafı ----
    public class NobetciEczaneSatiri
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string AcikAdres { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public double Enlem { get; set; }
        public double Boylam { get; set; }
        public double UzaklikKm { get; set; }
        public DateTime NobetBitis { get; set; }
    }

    public class NobetciListeViewModel
    {
        public List<NobetciEczaneSatiri> Eczaneler { get; set; } = new();
        public DateTime Simdi { get; set; }

        // Uzaklığın hesaplandığı konum
        public double Enlem { get; set; }
        public double Boylam { get; set; }
        public bool DemoKonum { get; set; }
    }

    // ---- Admin tarafı ----
    public class AdminNobetSatiri
    {
        public int Id { get; set; }
        public string EczaneAdi { get; set; } = string.Empty;
        public DateTime Baslangic { get; set; }
        public DateTime Bitis { get; set; }
        public string Durum { get; set; } = string.Empty;
        public string DurumRenk { get; set; } = string.Empty;
    }

    public class AdminNobetViewModel
    {
        public List<AdminNobetSatiri> Kayitlar { get; set; } = new();
        public List<SelectListItem> Eczaneler { get; set; } = new();

        // Formdaki varsayılan tarih-saatler (yyyy-MM-ddTHH:mm)
        public string VarsayilanBaslangic { get; set; } = string.Empty;
        public string VarsayilanBitis { get; set; } = string.Empty;
    }
}