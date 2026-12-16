# Bölüm 10 — Sınıf, Nesne ve Kapsülleme

**Süre:** 6 ders saati · **Ön koşul:** Bölüm 6-9

> Dersin adındaki **"Nesne Tabanlı"** burada başlıyor. Sınıf bir kalıptır (kurabiye kalıbı),
> nesne o kalıptan çıkan kurabiyedir. `Personel`, `BankaHesabi`, `Dikdortgen` birer sınıf;
> `ayse`, `hesabim`, `kutu1` birer nesnedir.

## Öğrenme hedefleri

- `class` tanımlayıp `new` ile nesne üretebilir.
- Alan (field), özellik (property), metot ve yapıcı (constructor) ayrımını yapabilir.
- **Kapsülleme** ile veriyi `private` tutup `get/set` içinde doğrulama yapabilir.
- `static` üyeler ile nesne üyeleri arasındaki farkı açıklar.
- `this` ile nesnenin kendisine erişebilir, yapıcı zincirleme yapabilir.
- İyi bir sınıf tasarımı (tek sorumluluk, anlamlı isim) yazabilir.

## Adım adım ders akışı

| Dk | Adım | Ne yapılır? |
|---|---|---|
| 0-40 | Sınıf/nesne | **01**: alan, metot, `new`, birden çok nesne |
| 40-85 | Kapsülleme | **02**: `private` alan + doğrulayan `set` |
| 85-115 | Yapıcı/yıkıcı | **03**: yapıcı, `this()`, `using`/`Dispose` |
| 115-145 | static / this | **04**: sayaç, yardımcı metot, zincirleme |
| 145-175 | Tasarım | **05**: `Dikdortgen` sınıfını baştan yazma |
| 175-215 | Alıştırmalar | `02_alistirmalar` (BankaHesabi) |
| 215-265 | Çözüm + proje | `03_cozumler`, `04_mini_proje` (banka + form) |
| 265-300 | Kapanış | "Bu sınıfın tek sorumluluğu ne?" tartışması |

## Kavram özeti

```csharp
public class Personel
{
    // ALAN: veri (genelde private)
    private string _ad;

    // ÖZELLİK: dışarıya kontrollü erişim
    public string Ad
    {
        get { return _ad; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Ad boş olamaz.");
            _ad = value;
        }
    }

    // SADECE OKUNABİLİR özellik (C# 6+)
    public string Etiket => $"Personel: {Ad}";

    // YAPICI: nesne oluşurken çalışır
    public Personel(string ad) { Ad = ad; }

    // METOT: davranış
    public void Selamla() => Console.WriteLine($"Merhaba, ben {Ad}");
}

// Nesne üretimi
Personel p = new Personel("Ayşe");
p.Selamla();
```

| Kavram | Günlük hayat | Kodda |
|---|---|---|
| Sınıf | Kurabiye kalıbı | `class Personel` |
| Nesne | Kurabiye | `new Personel("Ayşe")` |
| Alan | Kalıbın içindeki boşluk | `private string _ad;` |
| Özellik | Etiketli, kontrollü kapak | `public string Ad { get; set; }` |
| Yapıcı | Kalıba hamur dökme anı | `public Personel(string ad)` |
| `static` | Fabrikanın kendisi | `Personel.Sayac` |
| `this` | "Ben, bu nesne" | `this.Ad = ad;` |

**Kapsülleme neden?** Alanı `public` bırakırsanız herkes istediği değeri yazar; yaş `-5` olur,
bakiye eksiye düşer. `set` içinde kontrol ederek **kuralı tek yerde** tutarsınız.

**Sık hatalar**
- Alanı `public` bırakıp doğrulamayı çağıran tarafa bırakmak.
- Property içinde alan yerine property'nin kendisini kullanmak → sonsuz döngü (`Ad = value;`).
- Yapıcıda doğrulamayı atlamak (`_ad = ad;` yerine `Ad = ad;` kullanın).
- `static` metottan nesne alanına erişmeye çalışmak → CS0120.

## Dosya haritası

| Yol | İçerik |
|---|---|
| `01_ornekler/Ornek01_SinifNesne.cs` | İlk sınıf, nesne, metot |
| `01_ornekler/Ornek02_PropertyKapsulleme.cs` | `private` alan + doğrulama |
| `01_ornekler/Ornek03_YapiciYikici.cs` | Yapıcı zincirleme, `using` |
| `01_ornekler/Ornek04_StatikUyelerVeThis.cs` | static sayaç, `this` |
| `01_ornekler/Ornek05_SinifTasarimiDikdortgen.cs` | Tam sınıf tasarımı |
| `01_ornekler/Forms/` | Personel kayıt formu (Windows) |

## Mini proje: Banka Hesabı Simülasyonu

`BankaHesabi` sınıfı: para yatırma/çekme kuralları, bakiye koruması, işlem geçmişi.
Konsol menüsü + Windows Forms arayüzü.
Yönerge: [`04_mini_proje/README.md`](04_mini_proje/README.md)

⬅️ [Bölüm 9](../9.bolum/README.md) · ➡️ [Bölüm 11 — Kalıtım ve Polimorfizm](../11.bolum/README.md)
