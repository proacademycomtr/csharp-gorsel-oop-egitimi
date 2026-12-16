# Bölüm 8 — Diziler

**Süre:** 4 ders saati · **Ön koşul:** Bölüm 5-7

> 30 öğrencinin notunu 30 ayrı değişkende tutamayız. Dizi, **aynı türden** değerleri
> tek isim altında, numaralı kutularda saklar. Listeler, tablolar, oyun skorları hep diziyle başlar.

## Öğrenme hedefleri

- Dizi tanımlama, ilk değer verme, elemana erişme (0'dan başlar) yapabilir.
- `Length` ile sınırları yönetir, `IndexOutOfRangeException` hatasını önler.
- `for` / `foreach` ile diziyi gezebilir; toplam, ortalama, en büyük hesaplayabilir.
- `Array.Sort/Reverse/IndexOf/BinarySearch` metotlarını kullanabilir.
- `string[]` ve `char[]` ile metin parçalama/birleştirme yapabilir.
- İki boyutlu dizilerle (tablo/matris) çalışabilir.

## Adım adım ders akışı

| Dk | Adım | Ne yapılır? |
|---|---|---|
| 0-30 | Dizi temelleri | **01**: tanımlama, indeks, `Length`, sınır hatası |
| 30-60 | Doldurma/yazdırma | **02**: döngüyle giriş, toplam/ortalama/en büyük |
| 60-85 | Hazır metotlar | **03**: `Sort`, `Reverse`, `IndexOf`, `BinarySearch` |
| 85-105 | Metin dizileri | **04**: `Split`, `string[]`, `char[]` |
| 105-125 | 2 boyutlu dizi | **05**: matris, satır/sütun toplamı |
| 125-160 | Alıştırmalar | `02_alistirmalar` |
| 160-190 | Çözüm + proje | `03_cozumler`, `04_mini_proje` (not defteri) |
| 190-210 | Kapanış | "Dizi mi, değişken mi?" karar tartışması |

## Kavram özeti

```csharp
// Tanımlama
int[] notlar = new int[5];              // 5 eleman, hepsi 0
int[] sayilar = { 3, 7, 1, 9 };         // doğrudan değerler
string[] adlar = new string[3];         // hepsi null

// Erişim (0'dan başlar!)
notlar[0] = 70;
int ilk = sayilar[0];                   // 3
int son = sayilar[sayilar.Length - 1];  // 9
// sayilar[4] → IndexOutOfRangeException

// Gezinme
for (int i = 0; i < sayilar.Length; i++) Console.WriteLine(sayilar[i]);
foreach (int s in sayilar) Console.WriteLine(s);   // indeks gerekmiyorsa

// Hazır metotlar
Array.Sort(sayilar);        // küçükten büyüğe (diziyi DEĞİŞTİRİR)
Array.Reverse(sayilar);     // ters çevirir
Array.IndexOf(sayilar, 7);  // bulunduğu indeks, yoksa -1
Array.BinarySearch(sayilar, 7); // SIRALI dizide hızlı arama

// İki boyutlu
int[,] matris = new int[2, 3];          // 2 satır, 3 sütun
matris[0, 1] = 5;
Console.WriteLine(matris.GetLength(0)); // satır sayısı
```

| Kural | Açıklama |
|---|---|
| İndeks 0'dan başlar | Son eleman `dizi.Length - 1` |
| Uzunluk sabittir | `new int[5]` her zaman 5 eleman; ekleme yapılamaz |
| Varsayılan değerler | `int` → 0, `string` → `null`, `bool` → false |
| `Array.Sort` yerinde değiştirir | Orijinal dizi değişir, kopya gerekirse `Clone()` |

**Sık hatalar**
- `for (int i = 1; i <= dizi.Length; i++)` → ilk elemanı atlar, sonda taşar.
- `dizi.Length` yerine sabit `5` yazmak → dizi büyüyünce kod bozulur.
- `Sort` sonrası eski indekslere güvenmek → sıralama indeksleri değiştirir.
- `foreach` içinde elemanı değiştirmeye çalışmak → derleme hatası.

## Dosya haritası

| Yol | İçerik |
|---|---|
| `01_ornekler/Ornek01_DiziTanitimi.cs` | Tanımlama, indeks, sınırlar |
| `01_ornekler/Ornek02_DiziDoldurmaVeYazdirma.cs` | Döngüyle giriş, istatistik |
| `01_ornekler/Ornek03_DiziMetotlari.cs` | `Sort/Reverse/IndexOf/BinarySearch` |
| `01_ornekler/Ornek04_KarakterVeMetinDizileri.cs` | `Split`, `char[]`, `Join` |
| `01_ornekler/Ornek05_IkiBoyutluDiziler.cs` | Matris işlemleri |

## Mini proje: Sınıf Not Defteri

30 öğrenciye kadar not tutan; ortalama, en yüksek/en düşük not ve geçen sayısını raporlayan uygulama.
Yönerge: [`04_mini_proje/README.md`](04_mini_proje/README.md)

⬅️ [Bölüm 7](../7.bolum/README.md) · ➡️ [Bölüm 9 — Dizi Algoritmaları](../9.bolum/README.md)
