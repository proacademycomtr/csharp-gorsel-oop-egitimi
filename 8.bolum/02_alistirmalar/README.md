# Bölüm 8 — Alıştırmalar

| # | Görev | Beklenen |
|---|---|---|
| 1 | En büyük/en küçük | `3,9,1,7,5 → 9 / 1` |
| 2 | Ortalama + geçen | `70,40,90,55,30 → 57,0 / 3` |
| 3 | Elle ters çevirme | `1,2,3,4 → 4,3,2,1` |
| 4 | 3x3 matris satır toplamı | `6, 15, 24` |

## İpuçları

- Görev 1: `enBuyuk = dizi[0]` ile başlayın (0 ile değil).
- Görev 3: `for (int i = 0; i < dizi.Length / 2; i++)` + geçici değişkenle swap.
- Görev 4: `GetLength(0)` satır, `GetLength(1)` sütun sayısıdır.

```bash
dotnet run --project 8.bolum/02_alistirmalar
```
