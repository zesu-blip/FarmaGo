namespace FarmaGo.Services
{
    public interface IGorselDepolama
    {
        (bool Basarili, string Mesaj, string? DosyaAdi) IlacGorseliKaydet(IFormFile dosya);
        void IlacGorseliSil(string? dosyaAdi);
    }

    public class GorselDepolama : IGorselDepolama
    {
        private const long MaksBoyut = 2 * 1024 * 1024; // 2 MB

        private static readonly HashSet<string> IzinliUzantilar = new() { ".jpg", ".jpeg", ".png", ".webp" };

        private readonly IWebHostEnvironment _env;

        public GorselDepolama(IWebHostEnvironment env)
        {
            _env = env;
        }

        // wwwroot/uploads/ilaclar (herkese açık klasör)
        private string Klasor => Path.Combine(_env.WebRootPath, "uploads", "ilaclar");

        public (bool Basarili, string Mesaj, string? DosyaAdi) IlacGorseliKaydet(IFormFile dosya)
        {
            if (dosya.Length == 0)
                return (false, "Seçilen dosya boş.", null);

            if (dosya.Length > MaksBoyut)
                return (false, "Fotoğraf en fazla 2 MB olabilir.", null);

            var uzanti = Path.GetExtension(dosya.FileName).ToLowerInvariant();
            if (!IzinliUzantilar.Contains(uzanti))
                return (false, "Sadece JPG, PNG ve WEBP fotoğraf yükleyebilirsin.", null);

            // Uzantıya değil, dosyanın gerçek içeriğine de bak
            if (!IcerikGecerliMi(dosya, uzanti))
                return (false, "Dosyanın içeriği seçilen türle uyuşmuyor.", null);

            Directory.CreateDirectory(Klasor);

            // Kullanıcının verdiği ad kullanılmaz, rastgele ad üretilir
            var dosyaAdi = Guid.NewGuid().ToString("N") + uzanti;

            using (var akis = new FileStream(Path.Combine(Klasor, dosyaAdi), FileMode.Create))
            {
                dosya.CopyTo(akis);
            }

            return (true, "Fotoğraf kaydedildi.", dosyaAdi);
        }

        public void IlacGorseliSil(string? dosyaAdi)
        {
            if (string.IsNullOrEmpty(dosyaAdi)) return;

            try
            {
                // Sadece dosya adı kısmı kullanılır, klasör dışına çıkılamaz
                var yol = Path.Combine(Klasor, Path.GetFileName(dosyaAdi));
                if (File.Exists(yol))
                    File.Delete(yol);
            }
            catch (IOException)
            {
                // Silinemezse sorun değil, kayıt zaten güncellendi
            }
        }

        // Dosyanın ilk baytlarına bakarak gerçekten JPG/PNG/WEBP olup olmadığını kontrol eder
        private static bool IcerikGecerliMi(IFormFile dosya, string uzanti)
        {
            var b = new byte[12];
            int okunan;
            using (var akis = dosya.OpenReadStream())
            {
                okunan = akis.Read(b, 0, b.Length);
            }

            return uzanti switch
            {
                ".jpg" or ".jpeg" => okunan >= 3 && b[0] == 0xFF && b[1] == 0xD8 && b[2] == 0xFF,
                ".png" => okunan >= 8 && b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47
                          && b[4] == 0x0D && b[5] == 0x0A && b[6] == 0x1A && b[7] == 0x0A,
                // WEBP dosyaları "RIFF" ile başlar, 8. bayttan itibaren "WEBP" yazar
                ".webp" => okunan >= 12 && b[0] == 0x52 && b[1] == 0x49 && b[2] == 0x46 && b[3] == 0x46
                           && b[8] == 0x57 && b[9] == 0x45 && b[10] == 0x42 && b[11] == 0x50,
                _ => false
            };
        }
    }
}