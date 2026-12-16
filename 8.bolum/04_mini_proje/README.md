# Mini Proje — Sınıf Not Defteri

**Süre:** 45 dk · **Zorluk:** ★★☆ · **Bölüm:** 8

## Hedef

Öğrenci adlarını ve notlarını **iki paralel dizide** tutan; ortalama, en yüksek not,
kalan öğrenci listesi ve geçme durumunu raporlayan uygulama.

## Adım adım

1. **TODO 1:** `toplam` biriktirip `(double)toplam / adet` döndürün.
2. **TODO 2:** `notlar[i] > enYuksek` kontrolünde `enIyiOgrenci = adlar[i];` atamasını unutmayın.
3. **TODO 3:** Döngüde `if (notlar[i] < 50) { kalan++; Console.WriteLine(...); }`
4. **Ekstra:** Sıralama için indeksleri koruyun: `(int[])notlar.Clone()` sıralayıp
   her notun sahibini `Array.IndexOf` ile bulun (veya sıralamadan önce kopya alın).

## Değerlendirme

| Ölçüt | Puan |
|---|---|
| Ortalama doğru (ondalıklı) | 25 |
| En yüksek not + öğrenci adı | 25 |
| Kalan listesi | 20 |
| Rapor hizası bozulmuyor | 15 |
| Kod okunur (paralel dizilerin uyumu) | 15 |

## Düşünün

- İki paralel dizi yerine `Ogrenci` sınıfı kullansaydık ne kazanırdık? (Bölüm 10!)
- Öğrenci sayısı 1000 olsaydı bu program yeterli miydi? (Bölüm 15 — `List<T>`.)
