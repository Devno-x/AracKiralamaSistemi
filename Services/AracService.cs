using AracKiralamaSistemi.Data;
using AracKiralamaSistemi.Entities;
using AracKiralamaSistemi.Models;
using Microsoft.EntityFrameworkCore;

namespace AracKiralamaSistemi.Services;

public sealed record AracSecenegi(int Id, string Etiket, decimal GunlukUcret);

/// <summary>
/// Araç listeleme, kaydetme ve silme iş kuralları.
/// </summary>
public class AracService
{
    public List<AracListeDto> Listele(string? arama = null)
    {
        using var db = new AppDbContext();

        var sorgu = db.Araclar.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(arama))
        {
            var kelime = arama.Trim();
            sorgu = sorgu.Where(a =>
                a.Plaka.Contains(kelime) ||
                a.Marka.Contains(kelime) ||
                a.Model.Contains(kelime));
        }

        var satirlar = sorgu
            .OrderBy(a => a.Plaka)
            .Select(a => new
            {
                a.Id,
                a.Plaka,
                a.Marka,
                a.Model,
                a.Yil,
                a.KategoriId,
                Kategori = a.Kategori.Ad,
                a.GunlukUcret,
                a.Durum,
                a.Resim
            })
            .ToList();

        return satirlar
            .Select(a => new AracListeDto(
                a.Id, a.Plaka, a.Marka, a.Model, a.Yil, a.KategoriId,
                a.Kategori, a.GunlukUcret, a.Durum, a.Durum.Metin(), a.Resim))
            .ToList();
    }

    public List<Kategori> Kategoriler()
    {
        using var db = new AppDbContext();
        return db.Kategoriler.AsNoTracking().OrderBy(k => k.Ad).ToList();
    }

    public List<AracSecenegi> MusaitAraclar()
    {
        using var db = new AppDbContext();
        return db.Araclar.AsNoTracking()
            .Where(a => a.Durum == AracDurumu.Musait)
            .OrderBy(a => a.Plaka)
            .Select(a => new AracSecenegi(
                a.Id,
                a.Plaka + " • " + a.Marka + " " + a.Model,
                a.GunlukUcret))
            .ToList();
    }

    public void Kaydet(Arac arac)
    {
        Dogrulama.BosOlamaz(arac.Plaka, "Plaka");
        Dogrulama.BosOlamaz(arac.Marka, "Marka");
        Dogrulama.BosOlamaz(arac.Model, "Model");
        Dogrulama.PozitifOlmalidir(arac.GunlukUcret, "Günlük ücret");

        if (arac.KategoriId <= 0)
        {
            throw new IsKuraliException("Lütfen bir kategori seçin.");
        }

        if (arac.Yil < 1980 || arac.Yil > DateTime.Today.Year + 1)
        {
            throw new IsKuraliException($"Model yılı 1980 ile {DateTime.Today.Year + 1} arasında olmalıdır.");
        }

        using var db = new AppDbContext();

        var plaka = arac.Plaka.Trim().ToUpperInvariant();
        var ayniPlakaVar = db.Araclar.Any(a => a.Plaka == plaka && a.Id != arac.Id);
        if (ayniPlakaVar)
        {
            throw new IsKuraliException("Bu plaka ile kayıtlı başka bir araç var.");
        }

        if (arac.Id == 0)
        {
            arac.Plaka = plaka;
            arac.Marka = arac.Marka.Trim();
            arac.Model = arac.Model.Trim();
            db.Araclar.Add(arac);
        }
        else
        {
            var mevcut = db.Araclar.Find(arac.Id)
                         ?? throw new IsKuraliException("Güncellenecek araç bulunamadı.");

            var aktifKiralama = db.Kiralamalar.Any(k =>
                k.AracId == arac.Id && k.Durum == KiralamaDurumu.Aktif);

            if (aktifKiralama && arac.Durum == AracDurumu.Musait)
            {
                throw new IsKuraliException(
                    "Bu aracın aktif kiralaması var. Teslim alınmadan müsait duruma getirilemez.");
            }

            mevcut.Plaka = plaka;
            mevcut.Marka = arac.Marka.Trim();
            mevcut.Model = arac.Model.Trim();
            mevcut.Yil = arac.Yil;
            mevcut.GunlukUcret = arac.GunlukUcret;
            mevcut.KategoriId = arac.KategoriId;
            mevcut.Durum = arac.Durum;
            mevcut.Resim = arac.Resim;
        }

        db.SaveChanges();
    }

    public void Sil(int aracId)
    {
        using var db = new AppDbContext();

        var arac = db.Araclar.Find(aracId)
                   ?? throw new IsKuraliException("Silinecek araç bulunamadı.");

        if (db.Kiralamalar.Any(k => k.AracId == aracId))
        {
            throw new IsKuraliException("Bu araca ait kiralama kayıtları olduğu için silinemez.");
        }

        db.Araclar.Remove(arac);
        db.SaveChanges();
    }
}
