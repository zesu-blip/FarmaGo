using FarmaGo.Data;
using FarmaGo.Models;
using FarmaGo.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Veritabanı bağlantısı
builder.Services.AddDbContext<FarmaGoDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Kullanıcı sistemi (Identity)
builder.Services.AddIdentity<Kullanici, IdentityRole>(options =>
{
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<FarmaGoDbContext>()
.AddDefaultTokenProviders();

// Giriş yapmamış kullanıcı hangi sayfaya yönlensin
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Hesap/Giris";
    options.AccessDeniedPath = "/Hesap/ErisimEngellendi";
});

// Devre dışı bırakılan kullanıcının açık oturumu bir sonraki istekte sona ersin
builder.Services.Configure<SecurityStampValidatorOptions>(options =>
{
    options.ValidationInterval = TimeSpan.Zero;
});

// Oturum (session): sepet burada tutulur
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddHttpContextAccessor();

// Servislerimiz
builder.Services.AddScoped<IIlacServisi, IlacServisi>();
builder.Services.AddScoped<IEczaneServisi, EczaneServisi>();
builder.Services.AddScoped<IStokServisi, StokServisi>();
builder.Services.AddScoped<IAdresServisi, AdresServisi>();
builder.Services.AddScoped<ISepetServisi, SepetServisi>();
builder.Services.AddScoped<ISiparisServisi, SiparisServisi>();
builder.Services.AddScoped<ISiparisYonetimServisi, SiparisYonetimServisi>();
builder.Services.AddScoped<IReceteServisi, ReceteServisi>();
builder.Services.AddSingleton<IReceteDogrulayici, DemoReceteDogrulayici>();
builder.Services.AddSingleton<IQrOkuyucu, QrOkuyucu>();
builder.Services.AddScoped<IEczaciReceteServisi, EczaciReceteServisi>();
builder.Services.AddScoped<IAdminEczaneServisi, AdminEczaneServisi>();
builder.Services.AddScoped<IAdminKullaniciServisi, AdminKullaniciServisi>();
builder.Services.AddScoped<IAdminKategoriServisi, AdminKategoriServisi>();
builder.Services.AddScoped<IAdminIlacServisi, AdminIlacServisi>();
builder.Services.AddScoped<IAdminRaporServisi, AdminRaporServisi>();
builder.Services.AddScoped<IAdminSiparisServisi, AdminSiparisServisi>();
builder.Services.AddScoped<IAnaSayfaServisi, AnaSayfaServisi>();
builder.Services.AddScoped<IProfilServisi, ProfilServisi>();
builder.Services.AddSingleton<IGorselDepolama, GorselDepolama>();
builder.Services.AddScoped<INobetciEczaneServisi, NobetciEczaneServisi>();
builder.Services.AddScoped<IAdminNobetServisi, AdminNobetServisi>();
builder.Services.AddScoped<IFaturaServisi, FaturaServisi>();
builder.Services.AddScoped<IEczaciEczaneServisi, EczaciEczaneServisi>();
builder.Services.AddScoped<IEczaciKatalogServisi, EczaciKatalogServisi>();

var app = builder.Build();

// Uygulama açılırken örnek verileri, rolleri ve deneme hesaplarını hazırla
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<FarmaGoDbContext>();
    VeriYukleyici.Yukle(db);
    EtkenMaddeYukleyici.Yukle(db);
    NobetYukleyici.Yukle(db);
    await RolYukleyici.YukleAsync(scope.ServiceProvider);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
// Çalışırken yüklenen dosyaları (ilaç fotoğrafları) sunmak için
app.UseStaticFiles();
app.UseRouting();

app.UseSession();

// Sıra önemli: önce kimlik doğrulama, sonra yetkilendirme
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();