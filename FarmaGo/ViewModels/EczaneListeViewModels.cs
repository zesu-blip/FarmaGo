namespace FarmaGo.ViewModels
{
    public class EczaneSatiri
    {
        public int Id { get; set; }
        public string Ad { get; set; } = string.Empty;
        public string AcikAdres { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;

        // Kullanıcının konumuna olan uzaklık (km)
        public double UzaklikKm { get; set; }
        public double Enlem { get; set; }
        public double Boylam { get; set; }
    }

    public class EczaneListeViewModel
    {
        public List<EczaneSatiri> Eczaneler { get; set; } = new();

        // Uzaklığın hesaplandığı konum
        public double Enlem { get; set; }
        public double Boylam { get; set; }

        // true ise konum demo konumdur, gerçek konum değildir
        public bool DemoKonum { get; set; }
    }
}