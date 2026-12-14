namespace FarmaGo.Models
{
    // Bir eczanenin nöbetçi olduğu zaman aralığı
    public class NobetKaydi : BaseEntity
    {
        public int EczaneId { get; set; }
        public Eczane? Eczane { get; set; }

        public DateTime Baslangic { get; set; }
        public DateTime Bitis { get; set; }

        // Verilen anda bu eczane nöbetçi mi?
        public bool SuAnNobetciMi(DateTime an)
        {
            return an >= Baslangic && an < Bitis;
        }
    }
}