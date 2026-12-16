# Bölüm 7 — Math ve String Sınıfları

**Süre:** 3 ders saati · **Ön koşul:** Bölüm 6

> C# ile birlikte gelen hazır sınıflar, tekerleği yeniden icat etmemizi engeller.
> `Math` hesaplama, `String` metin işleri için hazır metotlar sunar.
> Bu bölüm aynı zamanda "hazır sınıf kullanmak" fikrinin (Bölüm 10'un habercisi) ilk adımıdır.

## Öğrenme hedefleri

- `Math.Abs/Round/Floor/Ceiling/Pow/Sqrt/Min/Max` metotlarını amaca göre kullanabilir.
- String'in **değiştirilemez (immutable)** olduğunu ve bunun sonuçlarını açıklayabilir.
- `Length`, `Trim`, `ToUpper`, `Contains`, `Replace`, `Substring`, `Split`, `Join` kullanabilir.
- Sayı ve tarih biçimlendirmesini (`N2`, `C2`, `P1`, `0.00`, `dd.MM.yyyy`) yapabilir.
- Basit metin analizi (kelime sayısı, en uzun kelime, tersten yazma) yazabilir.

## Adım adım ders akışı

| Dk | Adım | Ne yapılır? |
|---|---|---|
| 0-25 | Math | **01**: yuvarlama tuzakları, `Pow`, `Sqrt` |
| 25-45 | String temelleri | **02**: immutable, indeks, `==` vs `Equals` |
| 45-70 | Metin metotları | **03**: `Trim/Split/Replace/Substring` |
| 70-85 | Biçimlendirme | **04**: para, yüzde, hizalama |
| 85-105 | Kelime analizi | **05**: sayma, en uzun, tersten |
| 105-135 | Alıştırmalar | `02_alistirmalar` |
| 135-160 | Çözüm + proje | `03_cozumler`, `04_mini_proje` (metin istatistiği) |
| 160-180 | Kapanış | "Hazır metot var mı?" alışkanlığı |

## Kavram özeti

```csharp
Math.Abs(-5)          // 5
Math.Round(2.5)       // 2  (banker's rounding! 3 değil)
Math.Round(2.5, MidpointRounding.AwayFromZero)  // 3
Math.Floor(2.9)       // 2
Math.Ceiling(2.1)     // 3
Math.Pow(2, 10)       // 1024
Math.Sqrt(81)         // 9
Math.Min(3, 7)        // 3

string s = "  Merhaba Dünya  ";
s.Trim()              // "Merhaba Dünya"
s.Trim().Length       // 13
s.ToUpper()           // "  MERHABA DÜNYA  "
s.Contains("Dünya")   // true
s.Replace("Dünya","C#")// "  Merhaba C#  "
s.Substring(2, 7)     // "Merhaba"
s.Split(' ')          // ["", "", "Merhaba", "Dünya", "", ""]
string.Join("-", new[]{"a","b"})  // "a-b"

$"{1234.5:N2}"        // "1.234,50"  (kültüre göre)
$"{0.85:P0}"          // "%85"
$"{1234.5,10:0.00}"   // sağa hizalı
```

> **Immutable:** `s.Trim();` tek başına hiçbir şey yapmaz! Sonucu **atamak** gerekir:
> `s = s.Trim();` Bu, yeni başlayanların 1 numaralı string hatasıdır.

**Sık hatalar**
- `Math.Round(2.5)` → `2` (banker's rounding). Para hesabında `MidpointRounding.AwayFromZero` kullanın.
- `Substring(2, 100)` → `ArgumentOutOfRangeException`; önce `Length` kontrol edin.
- `Split(' ')` boşlukları da eleman yapar; `StringSplitOptions.RemoveEmptyEntries` kullanın.
- Kültür: `ToString("C2")` farklı ülkelerde farklı para simgesi verir.

## Dosya haritası

| Yol | İçerik |
|---|---|
| `01_ornekler/Ornek01_MathSinifi.cs` | Yuvarlama, kuvvet, karekök |
| `01_ornekler/Ornek02_StringTemelleri.cs` | Immutable, indeks, karşılaştırma |
| `01_ornekler/Ornek03_MetinMetotlari.cs` | `Trim/Split/Replace/Substring` |
| `01_ornekler/Ornek04_BicimlendirmeVeInterpolation.cs` | Para/yüzde/tarih biçimi |
| `01_ornekler/Ornek05_KelimeAnalizi.cs` | Kelime sayısı, en uzun kelime |

## Mini proje: Metin İstatistik Aracı

Bir metindeki karakter, kelime, cümle sayısını; en uzun kelimeyi ve ters çevrilmiş hâlini
raporlayan uygulama. Yönerge: [`04_mini_proje/README.md`](04_mini_proje/README.md)

⬅️ [Bölüm 6](../6.bolum/README.md) · ➡️ [Bölüm 8 — Diziler](../8.bolum/README.md)
