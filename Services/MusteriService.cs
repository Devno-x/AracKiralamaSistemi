using AracKiralamaSistemi.Data;
using AracKiralamaSistemi.Entities;
using AracKiralamaSistemi.Models;
using Microsoft.EntityFrameworkCore;

namespace AracKiralamaSistemi.Services;

/// <summary>
/// Müşteri listeleme, kaydetme ve silme iş kuralları.
/// </summary>
public class MusteriService
{
    public List<MusteriListeDto> Listele(string? arama = null)
    {
        using var db = new AppDbContext();

        var sorgu = db.Musteriler.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(arama))
        {
            var kelime = arama.Trim();
            sorgu = sorgu.Where(m =>
                m.AdSoyad.Contains(kelime) ||
                m.TcNo.Contains(kelime) ||
                m.Telefon.Contains(kelime));
        }

        return sorgu
            .OrderBy(m => m.AdSoyad)
            .Select(m => new MusteriListeDto(
                m.Id, m.AdSoyad, m.TcNo, m.Telefon, m.EhliyetNo))
            .ToList();
    }

    public List<Musteri> Musteriler()
    {
        using var db = new AppDbContext();
        return db.Musteriler.AsNoTracking().OrderBy(m => m.AdSoyad).ToList();
    }

    public void Kaydet(Musteri musteri)
    {
        Dogrulama.BosOlamaz(musteri.AdSoyad, "Ad soyad");
        Dogrulama.TcNoGecerliMi(musteri.TcNo);
        Dogrulama.BosOlamaz(musteri.Telefon, "Telefon");
        Dogrulama.BosOlamaz(musteri.EhliyetNo, "Ehliyet numarası");

        using var db = new AppDbContext();

        var tcNo = musteri.TcNo.Trim();
        var ayniTcVar = db.Musteriler.Any(m => m.TcNo == tcNo && m.Id != musteri.Id);
        if (ayniTcVar)
        {
            throw new IsKuraliException("Bu T.C. kimlik numarası ile kayıtlı başka bir müşteri var.");
        }

        if (musteri.Id == 0)
        {
            musteri.AdSoyad = musteri.AdSoyad.Trim();
            musteri.TcNo = tcNo;
            musteri.Telefon = musteri.Telefon.Trim();
            musteri.EhliyetNo = musteri.EhliyetNo.Trim().ToUpperInvariant();
            db.Musteriler.Add(musteri);
        }
        else
        {
            var mevcut = db.Musteriler.Find(musteri.Id)
                         ?? throw new IsKuraliException("Güncellenecek müşteri bulunamadı.");

            mevcut.AdSoyad = musteri.AdSoyad.Trim();
            mevcut.TcNo = tcNo;
            mevcut.Telefon = musteri.Telefon.Trim();
            mevcut.EhliyetNo = musteri.EhliyetNo.Trim().ToUpperInvariant();
        }

        db.SaveChanges();
    }

    public void Sil(int musteriId)
    {
        using var db = new AppDbContext();

        var musteri = db.Musteriler.Find(musteriId)
                      ?? throw new IsKuraliException("Silinecek müşteri bulunamadı.");

        if (db.Kiralamalar.Any(k => k.MusteriId == musteriId))
        {
            throw new IsKuraliException("Bu müşteriye ait kiralama kayıtları olduğu için silinemez.");
        }

        db.Musteriler.Remove(musteri);
        db.SaveChanges();
    }
}
