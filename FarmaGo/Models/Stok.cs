namespace FarmaGo.Models
{
    // Eczane ile Ilac arasındaki köprü: hangi eczanede hangi ilaçtan kaç adet var.
    public class Stok : BaseEntity
    {
        public int EczaneId { get; set; }
        public Eczane? Eczane { get; set; }

        public int IlacId { get; set; }
        public Ilac? Ilac { get; set; }

        // private set: Miktar dışarıdan doğrudan değiştirilemez, sadece aşağıdaki metotlarla değişir.
        public int Miktar { get; private set; }

        // Bu seviyenin altına düşünce eczacıya uyarı verilecek
        public int KritikSeviye { get; set; } = 10;

        public bool StoktaVarMi => Miktar > 0;
        public bool KritikMi => Miktar > 0 && Miktar <= KritikSeviye;

        // Eczacı stoğu elle güncellerken kullanılır
        public void MiktarAyarla(int yeniMiktar)
        {
            if (yeniMiktar < 0)
                throw new ArgumentException("Stok miktarı negatif olamaz.");
            Miktar = yeniMiktar;
        }

        // Sipariş verilince stoktan düşer
        public void StokDus(int adet)
        {
            if (adet <= 0)
                throw new ArgumentException("Adet sıfırdan büyük olmalı.");
            if (adet > Miktar)
                throw new InvalidOperationException("Yetersiz stok.");
            Miktar -= adet;
        }
    }
}