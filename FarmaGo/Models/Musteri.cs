namespace FarmaGo.Models
{
    public class Musteri : Kullanici
    {
        public List<Adres> Adresler { get; set; } = new();
        public List<Recete> Receteler { get; set; } = new();
        public List<Siparis> Siparisler { get; set; } = new();
    }
}