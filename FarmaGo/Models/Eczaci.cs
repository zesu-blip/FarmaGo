namespace FarmaGo.Models
{
    public class Eczaci : Kullanici
    {
        public string? DiplomaNo { get; set; }

        // Eczacının çalıştığı eczane
        public Eczane? Eczane { get; set; }
    }
}