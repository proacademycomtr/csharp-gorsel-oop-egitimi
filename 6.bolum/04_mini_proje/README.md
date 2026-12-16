# Mini Proje — Metot Kütüphanesi

**Süre:** 45 dk · **Zorluk:** ★★☆ · **Bölüm:** 6

## Hedef

Altı işlemi **ayrı metotlar** olarak yazan, menüden çağıran bir araç kutusu.
Menüde hiç hesap kodu olmamalı; sadece metot çağrıları olmalı.

## Adım adım

1. `KareAlani`, `DikdortgenAlani`, `Faktoriyel` hazır — inceleyin.
2. **TODO 1:** `double DaireAlani(double yariCap)` yazın. `Math.PI` kullanın.
3. **TODO 2:** `bool AsalMi(int sayi)` yazın. 2'den `Math.Sqrt(sayi)`'ya kadar bölünmeyi kontrol edin.
4. **TODO 3:** `double Ortalama(params double[] notlar)` yazın; menüde 3 not isteyip çağırın.
5. **Ekstra:** `switch` yerine metot dizisi kullanın:
   `Action[] islemler = { () => ..., () => ... };` (Bölüm 2'deki olay mantığı!)

## Değerlendirme

| Ölçüt | Puan |
|---|---|
| 6 metot da ayrı ve doğru çalışıyor | 40 |
| Menüde hesap kodu yok (sadece çağrı) | 20 |
| Asal kontrolünde `Math.Sqrt` optimizasyonu | 15 |
| Geçersiz girdi (negatif kenar, boş dizi) koruması | 15 |
| Anlamlı metot isimleri + yorum | 10 |

## Düşünme

- Bu metotları başka bir projede kullanmak isterseniz ne yaparsınız?
  (Cevap: ayrı bir `class`/kütüphane — Bölüm 10 ve `Ortak` klasörü.)
