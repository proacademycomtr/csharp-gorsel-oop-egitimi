# Bölüm 12 — struct, enum ve Değer Tipleri

**Süre:** 3 ders saati · **Ön koşul:** Bölüm 10-11

> `int`, `double`, `bool`, `char` birer **struct**'tır. `DateTime` de öyle.
> Kendi küçük veri paketlerinizi (nokta, para, renk, aralık) struct ile yazabilirsiniz.
> `enum` ise "sadece izin verilen değerler" listesidir: `Gun.Pazartesi` yazarsınız, `7` yazamazsınız.

## Öğrenme hedefleri

- `struct` tanımlar; **değer tipi** olduğu için kopyalandığını gösterir.
- `class` (referans) ile `struct` (değer) arasındaki farkı örnekle açıklar.
- `readonly struct` ve `record struct` ile değişmez veri yazar.
- `enum` tanımlar, sayısal değer atar, `switch` ile kullanır.
- `[Flags]` ile bit maskesi (birden çok seçenek) yazar.
- `Enum.Parse`/`TryParse` ve `(int)` dönüşümlerini güvenli kullanır.

## Adım adım ders akışı

| Dk | Adım | Ne yapılır? |
|---|---|---|
| 0-35 | struct | **01**: `Nokta`, yapıcı, `ToString` |
| 35-70 | Değer vs referans | **02**: kopyalama tuzağı, kutu içi |
| 70-100 | enum | **03**: tanım, sayı, parse |
| 100-125 | switch | **04**: enum → davranış |
| 125-150 | Flags | **05**: birden çok izin |
| 150-165 | Alıştırma | `02_alistirmalar` |
| 165-180 | Çözüm + mini proje | Kafe sipariş fişi |

## Kavram özeti

```csharp
public readonly struct Nokta          // değer tipi, değişmez
{
    public Nokta(double x, double y) { X = x; Y = y; }
    public double X { get; }
    public double Y { get; }
    public double Uzaklik(Nokta d) => Math.Sqrt(Math.Pow(X - d.X, 2) + Math.Pow(Y - d.Y, 2));
    public override string ToString() => $"({X}, {Y})";
}

Nokta a = new Nokta(0, 0);
Nokta b = a;            // KOPYA: a değişse b etkilenmez
b = new Nokta(3, 4);
Console.WriteLine(a.Uzaklik(b));   // 5

public enum Boyut { Kucuk = 1, Orta = 2, Buyuk = 3 }

[Flags]
public enum Ekstra { Yok = 0, Sut = 1, Seker = 2, Buz = 4, Karamel = 8 }

Ekstra istek = Ekstra.Sut | Ekstra.Seker;
bool sutVar = istek.HasFlag(Ekstra.Sut);   // true
```

| | `struct` | `class` |
|---|---|---|
| Tür | Değer tipi | Referans tipi |
| Bellek | Yığın (genelde) | Yığın (heap) |
| Atama | **Kopyalar** | Adresi paylaşır |
| `null` | Olamaz (`Nullable<T>` hariç) | Olabilir |
| Kalıtım | Yok (arayüz uygulayabilir) | Var |
| Ne zaman? | Küçük, kısa ömürlü veri (≤ 16-24 bayt) | Kimlikli, değişen, büyük nesneler |

**Sık hatalar**
- `struct` içinde parametresiz yapıcı tanımlamaya çalışmak (C# 10+ mümkün ama başlangıçta karıştırır).
- `struct`'ı metoda geçirip değiştirmeyi beklemek → kopya gider, dışarısı değişmez (`ref` gerekir).
- Değiştirilebilir (mutable) struct yazmak; `readonly struct` tercih edin.
- `enum` yerine `int`/`string` kullanmak → yazım hatası derlemede yakalanmaz.
- `[Flags]` değerlerini 1,2,3 diye vermek → 3 = 1|2 çakışır; 1,2,4,8... kullanın.

## Dosya haritası

| Yol | İçerik |
|---|---|
| `01_ornekler/Ornek01_StructNokta.cs` | struct tanımı, kullanım |
| `01_ornekler/Ornek02_StructVeClassFarki.cs` | kopya vs referans |
| `01_ornekler/Ornek03_EnumTemelleri.cs` | enum, sayı, parse |
| `01_ornekler/Ornek04_EnumIleSwitch.cs` | switch expression |
| `01_ornekler/Ornek05_FlagsEnum.cs` | bit maskesi |

## Mini proje: Kafe Sipariş Fişi

`Boyut` (enum), `Ekstra` ([Flags] enum), `Siparis` (readonly struct) ve fiyat hesabı.
Konsol menüsü ile sipariş alıp fiş yazdırma.
Yönerge: [`04_mini_proje/README.md`](04_mini_proje/README.md)

⬅️ [Bölüm 11](../11.bolum/README.md) · ➡️ [Bölüm 13 — Hata Yönetimi](../13.bolum/README.md)
