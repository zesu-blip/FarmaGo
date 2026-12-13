using System.Globalization;

namespace FarmaGo.Services
{
    // "45,90" ya da "45.90" gibi yazılmış sayıları çevirir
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
    }
}