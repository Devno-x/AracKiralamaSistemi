using AracKiralamaSistemi.Entities;
using AracKiralamaSistemi.Helpers;

namespace AracKiralamaSistemi.Data;

/// <summary>
/// Veritabanı ilk kez oluştuğunda ekranların boş kalmaması için örnek veri ekler.
/// </summary>
public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Araclar.Any())
        {
            return;
        }

        var kategoriler = new List<Kategori>
        {
            new() { Ad = "Ekonomi", Aciklama = "Günlük şehir içi kullanım için uygun araçlar" },
            new() { Ad = "SUV", Aciklama = "Geniş hacimli, yüksek sürüş pozisyonlu araçlar" },
            new() { Ad = "Lüks", Aciklama = "Konfor ve performans odaklı araçlar" },
            new() { Ad = "Ticari", Aciklama = "Yük ve kalabalık yolcu taşıma araçları" }
        };
        db.Kategoriler.AddRange(kategoriler);

        var araclar = new List<Arac>
        {
            new() { Kategori = kategoriler[0], Plaka = "34 ABC 123", Marka = "Renault", Model = "Clio", Yil = 2023, GunlukUcret = 1200m, Durum = AracDurumu.Kirada },
            new() { Kategori = kategoriler[0], Plaka = "06 DEF 456", Marka = "Fiat", Model = "Egea", Yil = 2024, GunlukUcret = 1350m, Durum = AracDurumu.Musait },
            new() { Kategori = kategoriler[0], Plaka = "35 GHI 789", Marka = "Toyota", Model = "Corolla", Yil = 2024, GunlukUcret = 1700m, Durum = AracDurumu.Musait },
            new() { Kategori = kategoriler[1], Plaka = "16 JKL 012", Marka = "Hyundai", Model = "Tucson", Yil = 2023, GunlukUcret = 2200m, Durum = AracDurumu.Kirada },
            new() { Kategori = kategoriler[2], Plaka = "34 MNO 345", Marka = "BMW", Model = "320i", Yil = 2022, GunlukUcret = 3500m, Durum = AracDurumu.Musait },
            new() { Kategori = kategoriler[3], Plaka = "41 PRS 678", Marka = "Ford", Model = "Tourneo Custom", Yil = 2023, GunlukUcret = 2500m, Durum = AracDurumu.Bakimda }
        };
        FotograflariEkle(araclar);
        db.Araclar.AddRange(araclar);

        var musteriler = new List<Musteri>
        {
            new() { AdSoyad = "Ayşe Yılmaz", TcNo = "12345678901", Telefon = "0532 111 22 33", EhliyetNo = "B123456" },
            new() { AdSoyad = "Mehmet Demir", TcNo = "23456789012", Telefon = "0542 222 33 44", EhliyetNo = "B234567" },
            new() { AdSoyad = "Zeynep Kaya", TcNo = "34567890123", Telefon = "0555 333 44 55", EhliyetNo = "B345678" }
        };
        db.Musteriler.AddRange(musteriler);

        var bugun = DateTime.Today;

        db.Kiralamalar.AddRange(
            new Kiralama
            {
                Arac = araclar[0], Musteri = musteriler[0],
                AlisTarihi = bugun.AddDays(-2), TeslimTarihi = bugun.AddDays(3),
                ToplamGun = 5, ToplamTutar = 5 * araclar[0].GunlukUcret,
                Durum = KiralamaDurumu.Aktif
            },
            new Kiralama
            {
                Arac = araclar[3], Musteri = musteriler[1],
                AlisTarihi = bugun.AddDays(-1), TeslimTarihi = bugun.AddDays(1),
                ToplamGun = 2, ToplamTutar = 2 * araclar[3].GunlukUcret,
                Durum = KiralamaDurumu.Aktif
            },
            new Kiralama
            {
                Arac = araclar[1], Musteri = musteriler[2],
                AlisTarihi = bugun.AddDays(-10), TeslimTarihi = bugun.AddDays(-7),
                ToplamGun = 3, ToplamTutar = 3 * araclar[1].GunlukUcret,
                Durum = KiralamaDurumu.Tamamlandi
            });

        db.SaveChanges();
    }

    /// <summary>Örnek araçlara, listede ve formda görünen tanıtım fotoğrafı ekler.</summary>
    private static void FotograflariEkle(IReadOnlyList<Arac> araclar)
    {
        Color[] renkler =
        {
            Color.FromArgb(37, 99, 235),
            Color.FromArgb(13, 148, 136),
            Color.FromArgb(79, 70, 229),
            Color.FromArgb(180, 83, 9)
        };

        for (var i = 0; i < araclar.Count; i++)
        {
            var arac = araclar[i];
            arac.Resim = OrnekGorsel.Uret(arac.Marka, arac.Model, arac.Plaka, renkler[i % renkler.Length]);
        }
    }
}
