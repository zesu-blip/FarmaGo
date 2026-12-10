namespace FarmaGo.Models
{
    // Tüm tabloların ortak alanları burada. abstract: bu sınıftan nesne üretilemez, sadece miras alınır.
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    }
}