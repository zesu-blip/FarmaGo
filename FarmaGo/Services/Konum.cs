namespace FarmaGo.Services
{
    // Konumla ilgili ortak işler (demo konum + uzaklık hesabı)
    public static class Konum
    {
        // Konum verilmezse kullanılacak demo konum (Bursa merkez civarı)
        public const double DemoEnlem = 40.1885;
        public const double DemoBoylam = 29.0610;

        // Haversine formülü: iki koordinat arasındaki mesafe (km)
        public static double MesafeKm(double enlem1, double boylam1, double enlem2, double boylam2)
        {
            const double DunyaYaricapiKm = 6371;

            double dEnlem = Radyan(enlem2 - enlem1);
            double dBoylam = Radyan(boylam2 - boylam1);

            double a = Math.Sin(dEnlem / 2) * Math.Sin(dEnlem / 2) +
                       Math.Cos(Radyan(enlem1)) * Math.Cos(Radyan(enlem2)) *
                       Math.Sin(dBoylam / 2) * Math.Sin(dBoylam / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return DunyaYaricapiKm * c;
        }

        private static double Radyan(double derece)
        {
            return derece * Math.PI / 180;
        }
    }
}