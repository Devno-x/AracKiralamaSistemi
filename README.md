# AutoRent • Araç Kiralama Sistemi

Bilgisayar Programcılığı — **Nesneye Dayalı Programlama ve Görsel Programlama** dersleri final projesi.
**C# WinForms + Entity Framework Core + LINQ + SQL Server** tabanlı masaüstü araç kiralama otomasyonu.

## Proje Ekibi

| Ad Soyad | Numara |
| --- | --- |
| Abdulsamet Atılgan | ............ |
| Mehmet Akif İbrahim Kalafat | ............ |

> Numaralar `OGRENCI_BILGILERI.txt` dosyasında da yer alır. Teslimden önce iki dosyada da numaraları doldurun.

## İstenen Şartların Karşılığı

| Şart | Projedeki karşılığı |
| --- | --- |
| C# + SQL Server + EF Core + WinForms | Tüm katmanlar bu teknolojilerle yazıldı |
| En az 4 tablo | `Kategoriler`, `Araclar`, `Musteriler`, `Kiralamalar` (4 tablo, ilişkili) |
| Tabloda resim kullanımı | `Araclar.Resim` alanı `varbinary(max)`; formdan fotoğraf seçilir, listede küçük resim ve formda önizleme gösterilir |
| SoC (sorumluluk ayrımı) | `Entities` (veri modeli), `Data` (EF Core), `Services` (iş kuralları), `Models` (ekran DTO'ları), `Forms` (arayüz), `Helpers` (tema, resim, doğrulama yardımcıları) |
| Temiz kod | Tek sorumluluklu küçük metotlar, anlamlı isimlendirme, `record` DTO'lar, sabitler, XML özet yorumları, sihirli sayı yok |
| OOP ilkeleri | Kalıtım (`BaseEntity`), kapsülleme (servisler), soyutlama (`IYenilenebilir`), enum'lar, ilişkili nesne modeli |
| Ön yüz tasarımı | Sabit renk paleti, yuvarlak kartlar, gölgesiz sade grid, tutarlı boşluklar, tek `Tema` sınıfı |

## Özellikler

- **Genel Bakış (Panel):** Toplam / müsait / kirada araç sayıları, bu ayın geliri ve son kiralamalar.
- **Araçlar:** Araç ekleme, güncelleme, silme; plaka/marka/model üzerinden arama; kategori ve durum seçimi; **fotoğraf yükleme, önizleme ve listede küçük resim**.
- **Müşteriler:** Müşteri ekleme, güncelleme, silme; ad, T.C. kimlik veya telefon ile arama; doğrulama (11 haneli T.C., telefon, ehliyet).
- **Kiralamalar:** Müşteri + müsait araç seçimi, tarih aralığı, canlı gün/tutar özeti, kiralama başlatma ve teslim alma. Kiralama başlayınca araç otomatik **Kirada**, teslim alınınca tekrar **Müsait** olur. Aynı araç birden fazla aktif kiralamada kullanılamaz.
- **Kategoriler:** Kategori ekleme, güncelleme, silme (araç bağlıysa silme engellenir).

## Kullanılan Teknolojiler

| Katman | Teknoloji |
| --- | --- |
| Arayüz | WinForms (.NET 8, `net8.0-windows`) |
| Veri erişimi | Entity Framework Core 8 (Code-First) |
| Sorgular | LINQ (`Where`, `OrderBy`, `Select`, `Any`, `Count`, `Sum`, projeksiyon) |
| Veritabanı | SQL Server Express (`.\SQLEXPRESS`) |
| Mimari | Entities / Data / Services / Models / Forms katmanları, katman başına sorumluluk ayrımı |

## Veritabanı Tabloları

| Tablo | Alanlar (özet) | İlişki |
| --- | --- | --- |
| `Kategoriler` | Ad (tekil), Açıklama | 1 → N `Araclar` |
| `Araclar` | Plaka (tekil), Marka, Model, Yıl, Günlük Ücret, Durum, **Resim (varbinary)** | N → 1 `Kategoriler`, 1 → N `Kiralamalar` |
| `Musteriler` | Ad Soyad, T.C. (tekil), Telefon, Ehliyet No | 1 → N `Kiralamalar` |
| `Kiralamalar` | Alış / Teslim Tarihi, Gün, Tutar, Durum | N → 1 `Araclar`, N → 1 `Musteriler` |

Tüm tablolarda `Id` ve `OlusturmaTarihi` ortak alanları `BaseEntity` sınıfından gelir.

## Gereksinimler

- Visual Studio 2022 (17.8+) veya Visual Studio 2026 — **.NET masaüstü geliştirme** iş yükü
- .NET 8 SDK
- SQL Server Express (`.\SQLEXPRESS`) — LocalDB değil, Express örneği beklenir

## Çalıştırma

1. `AracKiralamaSistemi.sln` dosyasını Visual Studio ile açın.
2. **F5**'e basın.

İlk çalıştırmada uygulama:

1. `AracKiralamaSistemiDb` veritabanını oluşturur (EF Core migration otomatik uygulanır).
2. Kategoriler, 6 araç (fotoğraflarıyla), 3 müşteri ve örnek kiralamaları ekler.
3. Ana ekranı açar.

> Veritabanı sunucu adı farklıysa yalnızca `Data/Baglanti.cs` içindeki `Metin` sabitini değiştirmeniz yeterlidir.

## Proje Yapısı

```
AracKiralamaSistemi/
├─ Entities/            # BaseEntity, Arac, Musteri, Kategori, Kiralama + enum'lar
├─ Data/
│  ├─ AppDbContext.cs   # DbSet'ler, ilişkiler, kısıtlar, SaveChanges
│  ├─ Baglanti.cs       # SQL Server bağlantı metni
│  └─ DbSeeder.cs       # Örnek veri ve örnek araç fotoğrafları
├─ Models/              # Listeleme/projeksiyon DTO'ları (record)
├─ Services/            # AracService, MusteriService, KategoriService,
│                       # KiralamaService, PanelService, Dogrulama
├─ Helpers/             # Tema, ResimYardimcisi, OrnekGorsel, IYenilenebilir
├─ Forms/
│  ├─ AnaForm           # Sidebar + üst başlık + sayfa yönlendirme
│  └─ Sayfalar/         # Panel, Araçlar, Müşteriler, Kiralamalar, Kategoriler
├─ Migrations/          # EF Core Code-First migration
└─ Program.cs           # Migration + seed + ana form
```

## Fotoğraf Kullanımı

- **Araçlar** ekranında **Fotoğraf Seç** ile JPG, JPEG, PNG veya BMP dosyası seçilir.
- Dosya en fazla **6 MB** olabilir; uygulama fotoğrafı en uzun kenarı 900 piksel olacak şekilde küçültüp JPEG olarak `Araclar.Resim` alanına yazar.
- Fotoğraf; formda önizlemede ve araç listesinin ilk sütununda küçük resim olarak görünür.
- **Fotoğrafı Kaldır** düğmesi kaydı fotoğrafsız bırakır.

## İş Kuralları (öne çıkanlar)

- Kiralama tarihleri geçmişte olamaz, teslim tarihi alıştan önce olamaz.
- Sadece **Müsait** araçlar kiralanabilir; kiralama sırasında araç durumu değişir.
- Teslim alınan kiralama **Tamamlandı** olur ve araç yeniden **Müsait** duruma döner.
- Aktif kiralaması olan araç elle **Müsait** yapılamaz.
- T.C. kimlik 11 hane ve rakamlardan oluşmalı; aynı T.C. ile ikinci kayıt açılamaz.
- Kategorisi araçlarda kullanılan bir kategori silinemez.
- Plaka tekil olmalı, model yılı 1980 ile gelecek yıl arasında olmalıdır.

## Notlar

- Migration'lar hazır olduğu için `dotnet ef` kurulumu gerekmez. Yeni migration üretmek isterseniz proje klasöründe `dotnet tool restore` yeterlidir (yerel araç bildirimi `dotnet-tools.json` içinde).
- Arayüz tasarımı Designer dosyalarında sade tutulur, renk/yuvarlatma stilleri çalışma anında `Helpers/Tema.cs` üzerinden uygulanır. Böylece Visual Studio tasarım görünümü bozulmadan açılır.
- Teslim zip'i `bin`, `obj`, `.vs` gibi üretilen klasörler olmadan hazırlanır; bu yüzden boyutu 20 MB sınırının çok altındadır.
