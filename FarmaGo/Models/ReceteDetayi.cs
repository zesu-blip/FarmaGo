namespace FarmaGo.Models
{
    // Reçetedeki her ilaç satırı
    public class ReceteDetayi : BaseEntity
    {
        public int ReceteId { get; set; }
        public Recete? Recete { get; set; }

        public int IlacId { get; set; }
        public Ilac? Ilac { get; set; }

        public int Adet { get; set; } = 1;
    }
}