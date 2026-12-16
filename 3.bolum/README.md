# Bölüm 3 — Değişkenler, Veri Tipleri ve Dönüşümler

**Süre:** 3 ders saati · **Ön koşul:** Bölüm 1-2

> Programın hafızası vardır. Bir sayıyı, bir metni, bir "evet/hayır" cevabını saklamak için
> **doğru tipte** kutu seçmek, ilerideki hataların çoğunu baştan önler.
> Bu bölümde "hangi bilgiyi hangi kutuya koyacağız?" sorusunu öğreniyoruz.

## Öğrenme hedefleri

- `int`, `double`, `decimal`, `bool`, `char`, `string`, `var` tiplerini amacına göre seçebilir.
- Değişken kapsamlarını (lokal / blok / sınıf düzeyi) ayırt edebilir.
- Bilinçli (implicit), zorunlu (explicit/cast) ve `Convert`/`Parse` dönüşümlerini kullanabilir.
- `int.Parse` ile `int.TryParse` arasındaki farkı ve neden `TryParse` gerektiğini açıklayabilir.
- `const` ile değişken arasındaki farkı bilir.
- `object` kutusuna değer koymanın (boxing) ne olduğunu kavramsal olarak bilir.

## Adım adım ders akışı

| Dk | Adım | Ne yapılır? |
|---|---|---|
| 0-25 | Tipler | **01** örneği: her tipin sınırı, `int.MaxValue`, taşma |
| 25-45 | Kapsam | **02** örneği: lokal, blok, sınıf düzeyi; gölgeleme hatası |
| 45-75 | Dönüşümler | **03** örneği: implicit, cast, `Convert`, `TryParse` |
| 75-90 | Boxing | **04** örneği: `object` kutusu, unboxing, maliyeti |
| 90-105 | Sabitler | **05** örneği: `const`, `@"..."`, `$@""` |
| 105-135 | Alıştırmalar | `02_alistirmalar` |
| 135-165 | Çözüm + proje | `03_cozumler`, `04_mini_proje` (Kişi Kartı) |
| 165-180 | Kapanış | "Yanlış tip seçimi hangi hataya yol açar?" tartışması |

## Kavram özeti

| Tip | Ne saklar? | Örnek | Bellek |
|---|---|---|---|
| `int` | tam sayı (±2,1 milyar) | `int yas = 12;` | 4 bayt |
| `long` | çok büyük tam sayı | `long nufus = 85_000_000;` | 8 bayt |
| `double` | ondalıklı (hızlı, yaklaşık) | `double boy = 1.52;` | 8 bayt |
| `decimal` | para (kesin) | `decimal fiyat = 19.90m;` | 16 bayt |
| `bool` | doğru/yanlış | `bool gecti = true;` | 1 bayt |
| `char` | tek karakter | `char harf = 'A';` | 2 bayt |
| `string` | metin | `string ad = "Ayşe";` | değişken |

**Altın kural:** Para için `decimal`, ölçü için `double`, sayım için `int`, metin için `string`.

```csharp
int sayi = 10;            // tam sayı
double oran = 0.15;       // ondalıklı
decimal para = 100.50m;   // para → "m" son eki zorunlu
string ad = "Ali";        // metin → çift tırnak
char harf = 'A';          // tek karakter → tek tırnak
bool hazir = true;
var sehir = "Ankara";     // tipi derleyici bulur → string
```

## Dosya haritası

| Yol | İçerik |
|---|---|
| `01_ornekler/Ornek01_VeriTipleri.cs` | Tip sınırları, taşma, `var` |
| `01_ornekler/Ornek02_Kapsam.cs` | Lokal/blok/sınıf düzeyi değişken |
| `01_ornekler/Ornek03_TurDonusumu.cs` | Implicit, cast, `Convert`, `TryParse` |
| `01_ornekler/Ornek04_BoxingUnboxing.cs` | `object` kutusu ve maliyeti |
| `01_ornekler/Ornek05_Sabitler.cs` | `const`, kaçış karakterleri, `$@""` |

## Sık yapılan hatalar

1. **`decimal` için `m` unutmak:** `decimal f = 19.90;` derlenmez → `19.90m` yazın.
2. **Tam sayı bölmesi:** `5 / 2` sonucu `2`'dir. Ondalık için `5.0 / 2` veya `(double)5 / 2`.
3. **`Convert.ToInt32("abc")`:** istisna fırlatır, program çöker → `TryParse` kullanın.
4. **Kültür farkı:** `double.Parse("3.5")` bazı makinelerde hata verir; `CultureInfo.InvariantCulture` güvenlidir.
5. **Kapsam dışına çıkmak:** Blok içinde tanımlanan değişken, blok dışında görünmez (`CS0103`).
6. **`var`'ı "tip yok" sanmak:** `var` tipi **derleme anında** bellidir; `var x;` yazılamaz.

## Mini proje: Kişi Kartı Oluşturucu

Ad, yaş, boy, kilo ve öğrenci olup olmadığını **doğru tiplerle** saklayıp
kart biçiminde yazdıran, vücut kitle indeksini hesaplayan küçük uygulama.
Yönerge: [`04_mini_proje/README.md`](04_mini_proje/README.md)

⬅️ [Bölüm 2](../2.bolum/README.md) · ➡️ [Bölüm 4 — Operatörler ve Karar Yapıları](../4.bolum/README.md)
