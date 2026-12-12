using AracKiralamaSistemi.Data;
using AracKiralamaSistemi.Entities;
using AracKiralamaSistemi.Models;
using Microsoft.EntityFrameworkCore;

namespace AracKiralamaSistemi.Services;

/// <summary>
/// Kiralama başlatma, teslim alma ve listeleme iş kuralları.
/// </summary>
public class KiralamaService
{
    public List<KiralamaListeDto> Listele(KiralamaDurumu? durum = null)
    {
        using var db = new AppDbContext();

        var sorgu = db.Kiralamalar.AsNoTracking().AsQueryable();

        if (durum is not null)
        {
            sorgu = sorgu.Where(k => k.Durum == durum);
        }

        var satirlar = sorgu
            .OrderByDescending(k => k.AlisTarihi)
            .Select(k => new
            {
                k.Id,
                Arac = k.Arac.Plaka + " • " + k.Arac.Model,
                Musteri = k.Musteri.AdSoyad,
                k.AlisTarihi,
                k.TeslimTarihi,
                k.ToplamGun,
                k.ToplamTutar,
                k.Durum
            })
            .ToList();

        return satirlar
            .Select(k => new KiralamaListeDto(
                k.Id, k.Arac, k.Musteri, k.AlisTarihi, k.TeslimTarihi,
                k.ToplamGun, k.ToplamTutar, k.Durum.Metin()))
            .ToList();
    }

    public void Kirala(int aracId, int musteriId, DateTime alisTarihi, DateTime teslimTarihi)
    {
        if (aracId <= 0)
        {
            throw new IsKuraliException("Lütfen bir araç seçin.");
        }

        if (musteriId <= 0)
        {
            throw new IsKuraliException("Lütfen bir müşteri seçin.");
        }

        if (teslimTarihi.Date < alisTarihi.Date)
        {
            throw new IsKuraliException("Teslim tarihi, alış tarihinden önce olamaz.");
        }

        using var db = new AppDbContext();
        using var islem = db.Database.BeginTransaction();

        var arac = db.Araclar.FirstOrDefault(a => a.Id == aracId)
                   ?? throw new IsKuraliException("Seçilen araç bulunamadı.");

        if (arac.Durum != AracDurumu.Musait)
        {
            throw new IsKuraliException("Seçilen araç şu anda müsait değil.");
        }

        if (!db.Musteriler.Any(m => m.Id == musteriId))
        {
            throw new IsKuraliException("Seçilen müşteri bulunamadı.");
        }

        var gun = Kiralama.GunHesapla(alisTarihi, teslimTarihi);

        db.Kiralamalar.Add(new Kiralama
        {
            AracId = aracId,
            MusteriId = musteriId,
            AlisTarihi = alisTarihi.Date,
            TeslimTarihi = teslimTarihi.Date,
            ToplamGun = gun,
            ToplamTutar = gun * arac.GunlukUcret,
            Durum = KiralamaDurumu.Aktif
        });

        arac.Durum = AracDurumu.Kirada;
        db.SaveChanges();
        islem.Commit();
    }

    public void TeslimAl(int kiralamaId)
    {
        using var db = new AppDbContext();

        var kiralama = db.Kiralamalar
            .Include(k => k.Arac)
            .FirstOrDefault(k => k.Id == kiralamaId)
            ?? throw new IsKuraliException("Kiralama kaydı bulunamadı.");

        if (kiralama.Durum != KiralamaDurumu.Aktif)
        {
            throw new IsKuraliException("Bu kiralama zaten kapatılmış.");
        }

        kiralama.Durum = KiralamaDurumu.Tamamlandi;
        kiralama.Arac.Durum = AracDurumu.Musait;
        db.SaveChanges();
    }
}
