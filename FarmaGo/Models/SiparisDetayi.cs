using System.ComponentModel.DataAnnotations.Schema;

namespace FarmaGo.Models
{
    public class SiparisDetayi : BaseEntity
    {
        public int SiparisId { get; set; }
        public Siparis? Siparis { get; set; }

        public int IlacId { get; set; }
        public Ilac? Ilac { get; set; }

        public int Adet { get; set; }

        // Fiyat sonradan değişebilir, o yüzden sipariş anındaki fiyatı burada saklıyoruz
        [Column(TypeName = "decimal(18,2)")]
        public decimal BirimFiyat { get; set; }

        public decimal AraToplam => Adet * BirimFiyat;
    }
}