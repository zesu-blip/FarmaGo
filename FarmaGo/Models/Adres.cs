namespace FarmaGo.Models
{
    // Müşterinin kayıtlı teslimat adresleri (Ev, İş gibi)
    public class Adres : BaseEntity
    {
        public string MusteriId { get; set; } = string.Empty;
        public Musteri? Musteri { get; set; }

        public string Baslik { get; set; } = string.Empty;
        public string AcikAdres { get; set; } = string.Empty;

        public double Enlem { get; set; }
        public double Boylam { get; set; }
    }
}