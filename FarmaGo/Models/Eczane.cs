namespace FarmaGo.Models
{
    public class Eczane : BaseEntity
    {
        public string Ad { get; set; } = string.Empty;
        public string AcikAdres { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;

        // Harita ve uzaklık hesabı için konum bilgisi
        public double Enlem { get; set; }
        public double Boylam { get; set; }

        // Eczanenin sahibi olan eczacı
        public string? EczaciId { get; set; }
        public Eczaci? Eczaci { get; set; }

        public List<Stok> Stoklar { get; set; } = new();
    }
}