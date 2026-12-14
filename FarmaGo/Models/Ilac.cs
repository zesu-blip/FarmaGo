using System.ComponentModel.DataAnnotations.Schema;

namespace FarmaGo.Models
{
    public class Ilac : BaseEntity
    {
        public string Ad { get; set; } = string.Empty;
        public string? Aciklama { get; set; }

        // Alternatif ilaçları bulmak için (örn. Parasetamol)
        public string? EtkenMadde { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Fiyat { get; set; }

        public bool ReceteGerekliMi { get; set; }

        // Diskte saklanan fotoğraf dosyasının adı (yoksa null)
        public string? GorselYolu { get; set; }

        // Hangi kategoriye ait olduğu (yabancı anahtar + bağlantı)
        public int KategoriId { get; set; }
        public IlacKategorisi? Kategori { get; set; }

        // Bu ilacın hangi eczanelerde, ne kadar stoğu var
        public List<Stok> Stoklar { get; set; } = new();
    }
}