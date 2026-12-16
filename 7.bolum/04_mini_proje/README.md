# Mini Proje — Metin İstatistik Aracı

**Süre:** 40 dk · **Zorluk:** ★★☆ · **Bölüm:** 7

## Hedef

Kullanıcının yazdığı paragrafı analiz eden araç: karakter, kelime, cümle sayısı ve en uzun kelime.

## Adım adım

1. **TODO 1:** `metin.Length` → boşluklar dahil karakter.
2. **TODO 2:** `metin.Replace(" ", "").Length` → boşluksuz karakter.
3. **TODO 3:** `Split(' ', StringSplitOptions.RemoveEmptyEntries).Length`.
4. **TODO 4:** Cümle sonu karakterlerini sayın: `.`, `!`, `?`
   İpucu: `foreach (char c in metin)` + `if (c == '.' || c == '!' || c == '?')`.
5. **TODO 5:** En uzun kelimeyi `foreach` + `Length` karşılaştırmasıyla bulun.

## Değerlendirme

| Ölçüt | Puan |
|---|---|
| 5 sayı da doğru | 40 |
| Boş/çok kısa metinde çökmüyor | 20 |
| En uzun kelime doğru | 20 |
| Kod okunur, yorumlu | 20 |

## Düşünün

- Cümle sayımında "Dr." gibi kısaltmalar sorun çıkarır mı? Nasıl çözerdiniz?
- Aynı analizi **dosyadan okunan** bir metin için nasıl yaparsınız? (Bölüm 14.)
