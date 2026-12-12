using AracKiralamaSistemi.Data;
using AracKiralamaSistemi.Entities;
using AracKiralamaSistemi.Models;
using Microsoft.EntityFrameworkCore;

namespace AracKiralamaSistemi.Services;

/// <summary>
/// Panel ekranındaki sayaçları ve son kiralamaları hazırlar.
/// </summary>
public class PanelService
{
    public PanelOzeti Ozet()
    {
        using var db = new AppDbContext();

        var bugun = DateTime.Today;
        var ayBasi = new DateTime(bugun.Year, bugun.Month, 1);

        var toplamArac = db.Araclar.Count();
        var musaitArac = db.Araclar.Count(a => a.Durum == AracDurumu.Musait);
        var kiradaArac = db.Araclar.Count(a => a.Durum == AracDurumu.Kirada);

        var buAyGelir = db.Kiralamalar
            .Where(k => k.AlisTarihi >= ayBasi && k.Durum != KiralamaDurumu.Iptal)
            .Sum(k => (decimal?)k.ToplamTutar) ?? 0m;

        var sonSatirlar = db.Kiralamalar.AsNoTracking()
            .OrderByDescending(k => k.AlisTarihi)
            .Take(6)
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

        var sonKiralamalar = sonSatirlar
            .Select(k => new KiralamaListeDto(
                k.Id, k.Arac, k.Musteri, k.AlisTarihi, k.TeslimTarihi,
                k.ToplamGun, k.ToplamTutar, k.Durum.Metin()))
            .ToList();

        return new PanelOzeti(toplamArac, musaitArac, kiradaArac, buAyGelir, sonKiralamalar);
    }
}
