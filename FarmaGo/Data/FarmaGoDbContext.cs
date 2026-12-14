using FarmaGo.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace FarmaGo.Data
{
    // IdentityDbContext: kullanıcı, rol, şifre tablolarını hazır getirir.
    public class FarmaGoDbContext : IdentityDbContext<Kullanici>
    {
        public FarmaGoDbContext(DbContextOptions<FarmaGoDbContext> options) : base(options)
        {
        }

        // Her DbSet, veritabanında bir tabloya karşılık gelir.
        public DbSet<Musteri> Musteriler { get; set; }
        public DbSet<Eczaci> Eczacilar { get; set; }
        public DbSet<Eczane> Eczaneler { get; set; }
        public DbSet<NobetKaydi> NobetKayitlari { get; set; }
        public DbSet<IlacKategorisi> IlacKategorileri { get; set; }
        public DbSet<Ilac> Ilaclar { get; set; }
        public DbSet<Stok> Stoklar { get; set; }
        public DbSet<Adres> Adresler { get; set; }
        public DbSet<Recete> Receteler { get; set; }
        public DbSet<ReceteDetayi> ReceteDetaylari { get; set; }
        public DbSet<Siparis> Siparisler { get; set; }
        public DbSet<SiparisDetayi> SiparisDetaylari { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Eczacı ile Eczane arasında bire bir ilişki
            builder.Entity<Eczane>()
                .HasOne(e => e.Eczaci)
                .WithOne(c => c.Eczane)
                .HasForeignKey<Eczane>(e => e.EczaciId)
                .OnDelete(DeleteBehavior.SetNull);

            // Aynı eczanede aynı ilaç için tek stok satırı olabilir
            builder.Entity<Stok>()
                .HasIndex(s => new { s.EczaneId, s.IlacId })
                .IsUnique();

            // Sipariş geçmişi silinmesin: eczane, adres veya ilaç silinse bile siparişler kalsın.
            // (SQL Server'da birden fazla zincirleme silme yolu olursa hata verdiği için de gerekli.)
            builder.Entity<Siparis>()
                .HasOne(s => s.Eczane).WithMany().HasForeignKey(s => s.EczaneId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Siparis>()
                .HasOne(s => s.TeslimatAdresi).WithMany().HasForeignKey(s => s.AdresId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<SiparisDetayi>()
                .HasOne(d => d.Ilac).WithMany().HasForeignKey(d => d.IlacId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ReceteDetayi>()
                .HasOne(d => d.Ilac).WithMany().HasForeignKey(d => d.IlacId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}