# Bölüm 9 — Alıştırmalar

| # | Görev | Beklenen |
|---|---|---|
| 1 | Doğrusal arama | İndeks + adım sayısı |
| 2 | Büyükten küçüğe sıralama | `88, 42, 19, 7, 3` |
| 3 | Asal kontrolü | `29 → asal`, `1 → asal değil` |
| 4 | Rastgele istatistik | ~%50 civarı 50'den büyük |

## İpuçları

- Görev 1: `for` içinde `adim++`, bulunca `break`.
- Görev 2: `if (dizi[j] < dizi[j + 1])` → yönü ters çevirmek yeter.
- Görev 3: `for (int i = 2; i <= Math.Sqrt(sayi); i++)`.
- Görev 4: `Random rnd = new Random(); rnd.Next(1, 101)`.

```bash
dotnet run --project 9.bolum/02_alistirmalar
```
