using System.Globalization;

namespace FarmaGo.Services
{
    // "45,90" ya da "40.1885" gibi yazılmış sayıları çevirir
    public static class SayiCozucu
    {
        public static bool FiyatCoz(string? metin, out decimal fiyat)
        {
            fiyat = 0;
            if (string.IsNullOrWhiteSpace(metin)) return false;

            var duz = metin.Trim().Replace(',', '.');
            return decimal.TryParse(duz, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out fiyat)
                   && fiyat > 0;
        }

        // Koordinatı çevirir ve verilen aralıkta mı diye bakar
        public static bool KoordinatCoz(string? metin, double enAz, double enCok, out double deger)
        {
            deger = 0;
            if (string.IsNullOrWhiteSpace(metin)) return false;

            var duz = metin.Trim().Replace(',', '.');
            return double.TryParse(duz, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                                   CultureInfo.InvariantCulture, out deger)
                   && deger >= enAz && deger <= enCok;
        }
    }
}