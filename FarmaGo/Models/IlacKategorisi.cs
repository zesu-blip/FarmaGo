namespace FarmaGo.Models
{
    public class IlacKategorisi : BaseEntity
    {
        public string Ad { get; set; } = string.Empty;

        // Bir kategoride birçok ilaç olabilir.
        public List<Ilac> Ilaclar { get; set; } = new();
    }
}