using AracKiralamaSistemi.Entities;
using Microsoft.EntityFrameworkCore;

namespace AracKiralamaSistemi.Data;

/// <summary>
/// EF Core veritabanı bağlamı (Code-First).
/// Tablolar, ilişkiler ve kısıtlar burada tanımlanır.
/// </summary>
public class AppDbContext : DbContext
{
    public DbSet<Kategori> Kategoriler => Set<Kategori>();
    public DbSet<Arac> Araclar => Set<Arac>();
    public DbSet<Musteri> Musteriler => Set<Musteri>();
    public DbSet<Kiralama> Kiralamalar => Set<Kiralama>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(Baglanti.Metin);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Kategori>(e =>
        {
            e.ToTable("Kategoriler");
            e.Property(x => x.Ad).HasMaxLength(60).IsRequired();
            e.Property(x => x.Aciklama).HasMaxLength(250);
            e.HasIndex(x => x.Ad).IsUnique();
        });

        modelBuilder.Entity<Arac>(e =>
        {
            e.ToTable("Araclar");
            e.Property(x => x.Plaka).HasMaxLength(15).IsRequired();
            e.Property(x => x.Marka).HasMaxLength(60).IsRequired();
            e.Property(x => x.Model).HasMaxLength(60).IsRequired();
            e.Property(x => x.GunlukUcret).HasPrecision(18, 2);
            e.Property(x => x.Durum).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.Resim).HasColumnType("varbinary(max)");
            e.HasIndex(x => x.Plaka).IsUnique();

            e.HasOne(x => x.Kategori)
                .WithMany(k => k.Araclar)
                .HasForeignKey(x => x.KategoriId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Musteri>(e =>
        {
            e.ToTable("Musteriler");
            e.Property(x => x.AdSoyad).HasMaxLength(100).IsRequired();
            e.Property(x => x.TcNo).HasMaxLength(11).IsRequired();
            e.Property(x => x.Telefon).HasMaxLength(20).IsRequired();
            e.Property(x => x.EhliyetNo).HasMaxLength(20).IsRequired();
            e.HasIndex(x => x.TcNo).IsUnique();
        });

        modelBuilder.Entity<Kiralama>(e =>
        {
            e.ToTable("Kiralamalar");
            e.Property(x => x.ToplamTutar).HasPrecision(18, 2);
            e.Property(x => x.Durum).HasConversion<string>().HasMaxLength(20);

            e.HasOne(x => x.Arac)
                .WithMany(a => a.Kiralamalar)
                .HasForeignKey(x => x.AracId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Musteri)
                .WithMany(m => m.Kiralamalar)
                .HasForeignKey(x => x.MusteriId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    public override int SaveChanges()
    {
        foreach (var kayit in ChangeTracker.Entries<BaseEntity>()
                     .Where(x => x.State == EntityState.Added && x.Entity.OlusturmaTarihi == default))
        {
            kayit.Entity.OlusturmaTarihi = DateTime.Now;
        }

        return base.SaveChanges();
    }
}
