# Mini Proje — Algoritma Laboratuvarı

**Süre:** 50 dk · **Zorluk:** ★★★ · **Bölüm:** 9

## Hedef

Menüden seçilen algoritmayı çalıştıran, sonucu ve **adım sayısını** raporlayan laboratuvar.
Amaç sadece çalışan kod değil, "hangi algoritma ne zaman daha iyi?" sorusunu görmek.

## Adım adım

1. **TODO 1:** İkili arama. Başında `Array.Sort(dizi);` çağırın, sonra `alt/ust/orta` döngüsünü yazın.
2. **TODO 2:** Bubble sort. Swap sayısını da yazdırın.
3. **TODO 3:** Eratosthenes kalburu (Bölüm 9 örnek 03).
4. **TODO 4:** `Convert.ToString(sayi, 2)` + elle yapılmış sürümü karşılaştırın.
5. **Ekstra:** Her seçenek için geçen süreyi ölçün: `Stopwatch sw = Stopwatch.StartNew();`

## Değerlendirme

| Ölçüt | Puan |
|---|---|
| İkili arama doğru + sıralama şartı uygulanmış | 30 |
| Bubble sort doğru | 25 |
| Kalbur doğru (asal sayısı) | 20 |
| Dönüşüm doğru | 15 |
| Adım sayısı raporlanıyor | 10 |

## Düşünün

- 10.000 elemanlı dizide ikili arama kaç adım sürer? (~14) Doğrusal? (ortalama 5.000)
- Bubble sort 10.000 eleman için kaç karşılaştırma yapar? (~50 milyon)
