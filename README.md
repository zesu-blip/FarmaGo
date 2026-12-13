# FarmaGo – Dijital Eczane ve İlaç Yönetim Sistemi

İleri Nesne Tabanlı Programlama dersi kapsamında geliştirilen ASP.NET Core MVC web uygulaması.
Kullanıcılar ilaç arayabilir, reçetelerini (dosya, kod veya QR ile) sisteme ekleyebilir, stoğu olan yakın eczaneleri
görebilir, sipariş verip teslimatı takip edebilir.

## Özellikler

**Müşteri**
- Üyelik, giriş, profil ve şifre yönetimi, adres kaydı
- İlaç arama ve kategoriye göre filtreleme, ilaç fotoğrafları
- Eczaneleri liste ve harita (OpenStreetMap) üzerinde, uzaklığa göre görme
- Reçete yükleme (PDF/JPG/PNG), reçete kodu girme ve QR okutma (demo)
- Reçeteden uygun eczane bulma, sepet, sipariş ve sipariş takibi

**Eczacı**
- Kendi eczanesinin stok yönetimi, kritik stok uyarısı
- İlaç ekleme ve düzenleme
- Gelen reçeteleri inceleme (onay/red) ve siparişlerin durumunu ilerletme

**Admin**
- Eczane, eczacı hesabı, kullanıcı, ilaç ve kategori yönetimi
- Tüm siparişleri görüntüleme, özet sayılar ve raporlar

## Teknolojiler
C#, ASP.NET Core MVC (.NET 10), Entity Framework Core, SQL Server, ASP.NET Core Identity,
Bootstrap 5, JavaScript, Leaflet/OpenStreetMap, ZXing.Net (QR okuma), SixLabors.ImageSharp

## Nesne tabanlı programlama
- **Kalıtım:** `BaseEntity`, `Kullanici` -> `Musteri` / `Eczaci`
- **Kapsülleme:** `Stok` (stok düşme kuralları), `Siparis` (durum geçişleri), `Recete` (karar kuralları)
- **Soyutlama ve çok biçimlilik:** `IReceteDogrulayici`, `IQrOkuyucu` ve servis arayüzleri
- **SOLID:** iş mantığı controller yerine servis sınıflarında, bağımlılıklar arayüzlerle enjekte edilir

## Kurulum
1. Depoyu klonla ve `FarmaGo.sln` dosyasını Visual Studio ile aç.
2. `appsettings.json` içindeki `DefaultConnection` bağlantı cümlesini kendi SQL Server'ına göre düzenle.
3. Paket Yöneticisi Konsolu'nda `Update-Database` komutunu çalıştır.
4. Uygulamayı **Debug** modunda çalıştır (Ctrl+F5). Örnek veriler ve demo hesaplar ilk açılışta oluşturulur.

## Demo hesaplar ve kodlar
| Rol | E-posta | Şifre |
|---|---|---|
| Admin | admin@farmago.com | Admin123 |
| Eczacı | eczaci@farmago.com | Eczaci123 |

Müşteri hesabı için **Kayıt Ol** sayfasını kullan.
Demo reçete kodları (her biri bir kez kullanılabilir): `RX-100001` ... `RX-100007`

Not: Hesaplar ve kodlar sadece ders projesi içindir. Reçete dosyaları `App_Data/receteler` klasöründe,
dışarıdan erişilemeyecek şekilde saklanır.
