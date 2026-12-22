namespace FarmaGo.Services
{
    // Reçetedeki tek bir ilaç (ad + adet)
    public record DemoReceteIlaci(string IlacAdi, int Adet);

    public class ReceteDogrulamaSonucu
    {
        public bool Gecerli { get; set; }
        public string? Mesaj { get; set; }
        public List<DemoReceteIlaci> Ilaclar { get; set; } = new();
    }

    // Reçete kodunu doğrulayan her sınıf bu arayüzü uygular.
    public interface IReceteDogrulayici
    {
        ReceteDogrulamaSonucu Dogrula(string kod);
    }

    // Gerçek e-Reçete servisi yerine kullanılan demo sürüm
    public class DemoReceteDogrulayici : IReceteDogrulayici
    {
        private static readonly Dictionary<string, List<DemoReceteIlaci>> DemoReceteler = new()
        {
            ["RX-100001"] = new List<DemoReceteIlaci>
            {
                new DemoReceteIlaci("Amoksisilin 500 mg", 1),
                new DemoReceteIlaci("Parasetamol 500 mg", 2)
            },
            ["RX-100002"] = new List<DemoReceteIlaci>
            {
                new DemoReceteIlaci("Azitromisin 250 mg", 1)
            },
            ["RX-100003"] = new List<DemoReceteIlaci>
            {
                new DemoReceteIlaci("Amoksisilin 500 mg", 2),
                new DemoReceteIlaci("C Vitamini 1000 mg", 1)
            },
            ["RX-100004"] = new List<DemoReceteIlaci>
            {
                new DemoReceteIlaci("Parasetamol 500 mg", 2),
                new DemoReceteIlaci("Grip Tableti", 1)
            },
            ["RX-100005"] = new List<DemoReceteIlaci>
            {
                new DemoReceteIlaci("Burun Spreyi", 1),
                new DemoReceteIlaci("C Vitamini 1000 mg", 1)
            },
            ["RX-100006"] = new List<DemoReceteIlaci>
            {
                new DemoReceteIlaci("Azitromisin 250 mg", 1),
                new DemoReceteIlaci("Burun Spreyi", 1)
            },
            ["RX-100007"] = new List<DemoReceteIlaci>
            {
                new DemoReceteIlaci("Amoksisilin 500 mg", 1),
                new DemoReceteIlaci("C Vitamini 1000 mg", 1)
            },
            ["RX-100008"] = new() { new("Parasetamol 500 mg", 1) },
            ["RX-100009"] = new() { new("Amoksisilin 500 mg", 1), new("Burun Spreyi", 1) },
            ["RX-100010"] = new() { new("Azitromisin 250 mg", 1), new("Parasetamol 500 mg", 1) },
            ["RX-100011"] = new() { new("Grip Tableti", 2) },
            ["RX-100012"] = new() { new("C Vitamini 1000 mg", 2), new("Parasetamol 500 mg", 1) },
            ["RX-100013"] = new() { new("Burun Spreyi", 2) },
            ["RX-100014"] = new() { new("Amoksisilin 500 mg", 1), new("Grip Tableti", 1) },
            ["RX-100015"] = new() { new("Azitromisin 250 mg", 1), new("C Vitamini 1000 mg", 1) },
            ["RX-100016"] = new() { new("Parasetamol 500 mg", 2), new("Burun Spreyi", 1) },
            ["RX-100017"] = new() { new("Amoksisilin 500 mg", 2), new("Parasetamol 500 mg", 1) }
        };

        public ReceteDogrulamaSonucu Dogrula(string kod)
        {
            var duz = (kod ?? "").Trim().ToUpperInvariant();

            if (DemoReceteler.TryGetValue(duz, out var ilaclar))
            {
                return new ReceteDogrulamaSonucu
                {
                    Gecerli = true,
                    Ilaclar = ilaclar.ToList()
                };
            }

            return new ReceteDogrulamaSonucu
            {
                Gecerli = false,
                Mesaj = "Bu reçete kodu bulunamadı. Kodu kontrol edip tekrar dene."
            };
        }
    }
}