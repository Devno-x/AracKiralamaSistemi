using AracKiralamaSistemi.Data;
using AracKiralamaSistemi.Entities;
using Microsoft.EntityFrameworkCore;

namespace AracKiralamaSistemi.Services;

/// <summary>
/// Kategori işlemleri.
/// </summary>
public class KategoriService
{
    public List<Kategori> Listele()
    {
        using var db = new AppDbContext();
        return db.Kategoriler.AsNoTracking().OrderBy(k => k.Ad).ToList();
    }

    public void Kaydet(Kategori kategori)
    {
        Dogrulama.BosOlamaz(kategori.Ad, "Kategori adı");

        using var db = new AppDbContext();

        var ad = kategori.Ad.Trim();
        var ayniAdVar = db.Kategoriler.Any(k => k.Ad == ad && k.Id != kategori.Id);
        if (ayniAdVar)
        {
            throw new IsKuraliException("Bu isimde bir kategori zaten var.");
        }

        if (kategori.Id == 0)
        {
            kategori.Ad = ad;
            kategori.Aciklama = kategori.Aciklama.Trim();
            db.Kategoriler.Add(kategori);
        }
        else
        {
            var mevcut = db.Kategoriler.Find(kategori.Id)
                         ?? throw new IsKuraliException("Güncellenecek kategori bulunamadı.");

            mevcut.Ad = ad;
            mevcut.Aciklama = kategori.Aciklama.Trim();
        }

        db.SaveChanges();
    }

    public void Sil(int kategoriId)
    {
        using var db = new AppDbContext();

        var kategori = db.Kategoriler.Find(kategoriId)
                       ?? throw new IsKuraliException("Silinecek kategori bulunamadı.");

        if (db.Araclar.Any(a => a.KategoriId == kategoriId))
        {
            throw new IsKuraliException("Bu kategoriye bağlı araçlar olduğu için silinemez.");
        }

        db.Kategoriler.Remove(kategori);
        db.SaveChanges();
    }
}
