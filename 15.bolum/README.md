# Bölüm 15 — Generic ve Koleksiyonlar + Final Projesi

**Süre:** 6 ders saati + 8 saat final · **Ön koşul:** Bölüm 10-14

> `List<int>`, `Dictionary<string, Ogrenci>`, `Stack<T>`… Hepsinin arkasında **generic** var:
> "tip parametresi" ile aynı kodu farklı tipler için tekrar yazmadan kullanmak.
> Bu bölüm, öğrendiğiniz her şeyi birleştiren **final projesine** geçiştir.

## Öğrenme hedefleri

- Generic metot (`Swap<T>`, `EnBuyuk<T>`) ve generic sınıf (`Depo<T>`) yazar.
- Kısıtları (`where T : class`, `IComparable<T>`, `new()`) açıklar.
- `List<T>`, `Stack<T>`, `Queue<T>`, `Dictionary<TKey,TValue>`, `HashSet<T>` arasından doğru seçim yapar.
- `TryGetValue`, `ContainsKey`, `Add`/`Remove`, `foreach` ile güvenli koleksiyon kodu yazar.
- LINQ (`Where`, `OrderBy`, `Sum`, `GroupBy`) ile sorgular.
- Koleksiyon + sınıf + istisna + dosya bilgisini tek projede birleştirir (final).

## Adım adım ders akışı

| Dk | Adım | Ne yapılır? |
|---|---|---|
| 0-45 | Generic metot | **01**: `Swap<T>`, `EnBuyuk<T>`, kısıtlar |
| 45-90 | Generic sınıf | **02**: `Depo<T>`, `Cift<A,B>` |
| 90-130 | List<T> | **03**: ekle/sil/ara/sırala |
| 130-160 | Stack / Queue | **04**: geri al, yazıcı kuyruğu |
| 160-195 | Dictionary | **05**: anahtar-değer, sayım |
| 195-220 | Alıştırmalar | `02_alistirmalar` |
| 220-260 | Çözüm | `03_cozumler` |
| 260-360 | **Final projesi** | Öğrenci Yönetim Sistemi |

## Kavram özeti

```csharp
// GENERIC METOT: T, çağrı anında belirlenir
static void Degistir<T>(ref T a, ref T b) => (a, b) = (b, a);

// KISIT: T karşılaştırılabilir olmalı
static T EnBuyuk<T>(IEnumerable<T> liste) where T : IComparable<T>
{
    T en = liste.First();
    foreach (T x in liste) if (x.CompareTo(en) > 0) en = x;
    return en;
}

// GENERIC SINIF
class Depo<T>
{
    private readonly List<T> _ogeler = new();
    public void Ekle(T oge) => _ogeler.Add(oge);
    public int Adet => _ogeler.Count;
    public T this[int i] => _ogeler[i];
}

var d = new Depo<string>();
d.Ekle("kalem");
```

| Koleksiyon | Ne için? | Öne çıkan |
|---|---|---|
| `List<T>` | Sıralı, indeksli liste | `Add`, `Remove`, `[i]`, `Sort` |
| `Stack<T>` | Son giren ilk çıkar | `Push`, `Pop`, `Peek` |
| `Queue<T>` | İlk giren ilk çıkar | `Enqueue`, `Dequeue`, `Peek` |
| `Dictionary<K,V>` | Anahtar → değer | `TryGetValue`, `ContainsKey` |
| `HashSet<T>` | Tekrarsız küme | `Add` (varsa false), `Contains` |
| `T[]` | Sabit boyut | En hızlı, boyut değişmez |

**Sık hatalar**
- `Dictionary`'de `dict[key]` ile olmayan anahtarı okumak → `KeyNotFoundException`; `TryGetValue` kullanın.
- `List` içinde `foreach` gezerken `Remove` yapmak → `InvalidOperationException`; `RemoveAll` veya geriye döngü.
- `Stack`/`Queue` boşken `Pop`/`Dequeue` → `InvalidOperationException`; önce `Count` kontrolü.
- `List<T>`'yi `T[]` sanmak; `Count` (liste) ile `Length` (dizi) farkı.
- Generic kısıtı unutup `T` üzerinde olmayan metodu çağırmak → derleme hatası.

## Dosya haritası

| Yol | İçerik |
|---|---|
| `01_ornekler/Ornek01_GenericMetot.cs` | `Swap<T>`, `EnBuyuk<T>`, kısıt |
| `01_ornekler/Ornek02_GenericSinif.cs` | `Depo<T>`, indeksleyici |
| `01_ornekler/Ornek03_Listt.cs` | `List<T>` işlemleri |
| `01_ornekler/Ornek04_StackVeQueue.cs` | yığın/kuyruk |
| `01_ornekler/Ornek05_Dictionary.cs` | anahtar-değer, sayım |
| `04_mini_proje/` | **Final: Öğrenci Yönetim Sistemi** |

## Final projesi: Öğrenci Yönetim Sistemi

Öğrenci ekleme/silme/güncelleme, not girişi, ortalama, sıralama, arama, CSV kalıcılık.
Yönerge: [`04_mini_proje/README.md`](04_mini_proje/README.md)

⬅️ [Bölüm 14](../14.bolum/README.md) · 🏠 [Ana sayfa](../README.md)
