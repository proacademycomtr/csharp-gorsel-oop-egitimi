# Bölüm 6 — Alıştırmalar

| # | Metot imzası | Beklenen |
|---|---|---|
| 1 | `double Alan(double en, double boy)` | `Alan(4,5)=20`, `Alan(-2,3)=0` |
| 2 | `bool CiftMi(int sayi)` | `CiftMi(10)=True` |
| 3 | `int EnBuyuk(int a, int b, int c)` | `EnBuyuk(3,9,5)=9` |
| 4 | `double Ortalama(params int[] notlar)` | `Ortalama(70,80,90)=80` |

## Kural

Metodu `Alistirmalar` sınıfının içine, `GorevN` metodunun **dışına** yazın.
Böylece aynı metodu birden çok yerde kullanabilirsiniz.

## Düşünme soruları

1. Görev 1'de negatif değeri `0` döndürmek yerine istisna fırlatmak daha mı doğru?
   (Cevap: Bölüm 13.)
2. Görev 4'te `params int[]` yerine `List<int>` kullansaydık çağrı nasıl değişirdi?
3. Aynı metodu hem `int` hem `double` için yazmak isterseniz hangi teknik?
   (Cevap: aşırı yükleme veya generic — Bölüm 15.)

```bash
dotnet run --project 6.bolum/02_alistirmalar
```
