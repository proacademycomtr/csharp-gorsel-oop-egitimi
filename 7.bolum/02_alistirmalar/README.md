# Bölüm 7 — Alıştırmalar

| # | Görev | Beklenen |
|---|---|---|
| 1 | Daire alanı/çevresi | `r=2 → 12,57 / 12,57` |
| 2 | Metin temizleme | `"  merhaba  " → "MERHABA (7)"` |
| 3 | Kelime sayısı + ters | `3 kelime`, `yalok koç #C` |
| 4 | Şifre gücü | Eksikleri tek tek söyler |

## İpuçları

- Görev 1: `Math.Round(..., 2)` veya `{alan:0.00}` biçimi.
- Görev 2: `Trim()` ve `ToUpper()` **sonucu atamayı** unutmayın.
- Görev 3: `Split(' ', StringSplitOptions.RemoveEmptyEntries).Length`.
- Görev 4: `char.IsLetter`, `char.IsDigit`, `foreach (char c in sifre)`.

```bash
dotnet run --project 7.bolum/02_alistirmalar
```
