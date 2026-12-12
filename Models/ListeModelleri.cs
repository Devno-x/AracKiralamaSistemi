using AracKiralamaSistemi.Entities;

namespace AracKiralamaSistemi.Models;

/// <summary>Ekranda gösterilecek araç satırı.</summary>
public sealed record AracListeDto(
    int Id,
    string Plaka,
    string Marka,
    string Model,
    int Yil,
    int KategoriId,
    string Kategori,
    decimal GunlukUcret,
    AracDurumu DurumKodu,
    string Durum,
    byte[]? Resim);

/// <summary>Ekranda gösterilecek müşteri satırı.</summary>
public sealed record MusteriListeDto(
    int Id,
    string AdSoyad,
    string TcNo,
    string Telefon,
    string EhliyetNo);

/// <summary>Ekranda gösterilecek kiralama satırı.</summary>
public sealed record KiralamaListeDto(
    int Id,
    string Arac,
    string Musteri,
    DateTime AlisTarihi,
    DateTime TeslimTarihi,
    int ToplamGun,
    decimal ToplamTutar,
    string Durum);

/// <summary>Panel ekranındaki sayaçlar ve son kiralamalar.</summary>
public sealed record PanelOzeti(
    int ToplamArac,
    int MusaitArac,
    int KiradaArac,
    decimal BuAyGelir,
    IReadOnlyList<KiralamaListeDto> SonKiralamalar);
