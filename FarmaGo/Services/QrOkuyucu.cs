using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using ZXing;
using ZXing.Common;

namespace FarmaGo.Services
{
    public interface IQrOkuyucu
    {
        // Görüntüdeki QR kodun yazısını döndürür, bulunamazsa null
        string? Oku(Stream goruntu);
    }

    public class QrOkuyucu : IQrOkuyucu
    {
        public string? Oku(Stream goruntu)
        {
            try
            {
                // Resmi aç
                using var resim = Image.Load<Rgba32>(goruntu);

                // Piksel verisini bayt dizisine kopyala (her piksel R, G, B, A)
                var pikseller = new byte[resim.Width * resim.Height * 4];
                resim.CopyPixelDataTo(pikseller);

                var okuyucu = new BarcodeReaderGeneric();
                okuyucu.Options.TryHarder = true;

                var sonuc = okuyucu.Decode(pikseller, resim.Width, resim.Height, RGBLuminanceSource.BitmapFormat.RGBA32);
                return sonuc?.Text;
            }
            catch (Exception)
            {
                // Geçersiz ya da bozuk görüntü
                return null;
            }
        }
    }
}