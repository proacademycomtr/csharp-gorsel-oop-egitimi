# Mini Proje — Sayı Tahmin Oyunu

**Süre:** 50 dk · **Zorluk:** ★★☆ · **Bölüm:** 5

## Hedef

Bilgisayar 1-100 arası bir sayı tutar. Oyuncu tahmin eder; program "daha büyük / daha küçük"
ipucu verir, deneme sayısını sayar. Oyun sonunda performans yorumu yapar.

## Adım adım

1. **TODO 1:** `deneme++;` satırını tahmin alındıktan sonra ekleyin.
2. **TODO 2:** Üç durumlu `if / else if / else` yazın. Doğru tahminde döngü `while (tahmin != hedef)`
   sayesinde kendiliğinden biter; ayrıca `break` gerekmez.
3. **TODO 3:** Deneme sayısına göre yorum yazdırın.
4. **Ekstra:** Oyun bitince "Tekrar oynansın mı?" diye sorun (`do-while` + `Konsol.EvetMi`).
5. **Ekstra:** Zorluk seçimi ekleyin: kolay 1-50, zor 1-500.

## Beklenen çıktı (örnek)

```
Tahmininiz (boş = 50): 25
  Daha BÜYÜK bir sayı söyleyin.
Tahmininiz (boş = 50): 75
  Daha KÜÇÜK bir sayı söyleyin.
Tahmininiz (boş = 50): 63
  Bildiniz! 3 denemede.
```

## Değerlendirme

| Ölçüt | Puan |
|---|---|
| İpuçları doğru yönde | 30 |
| Doğru tahminde oyun bitiyor | 20 |
| Deneme sayısı doğru | 20 |
| Yorum mantığı (deneme aralıkları) | 15 |
| Kod okunur ve yorumlu | 15 |

## Düşünün

- Bilgisayar 1-100 arası sayıyı **en fazla kaç denemede** bulabilirsiniz? (İpucu: her tahmin
  aralığı yarıya indirir → 7 deneme.)
- `Random` nesnesini döngü içinde `new Random()` ile oluştursaydık ne olurdu?
  (İpucu: aynı saniyede üretilen nesneler aynı sayıyı verebilir.)
