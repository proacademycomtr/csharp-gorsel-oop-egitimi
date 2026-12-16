# Mini Proje — Kafe Sipariş Fişi

**Süre:** 35-45 dk · **Kavramlar:** enum, [Flags] enum, readonly struct, switch expression, hesaplanan özellik

## Senaryo

Küçük bir kafede kasiyer sipariş alır: kahve türü, boyut ve ekstralar.
Program fiyatı hesaplar ve fiş yazar. **Boyut ve ekstra serbest metin değil**, enum'dur:
yanlış yazım imkânsızdır.

## İstenenler

1. `Boyut` enum: `Kucuk=1, Orta=2, Buyuk=3`.
2. `[Flags] Ekstra`: `Yok=0, Sut=1, Seker=2, Buz=4, Karamel=8`.
3. `readonly struct Siparis`: `Kahve` (string), `Boyut`, `Ekstra`.
   - `Fiyat` hesaplanan özellik: taban 60 TL × boyut çarpanı + ekstra ücretleri.
   - `Ozet()` fiş satırı döndürsün.
4. `Fiyatlar` static sınıfı: birim fiyatlar tek yerde (sihirli sayı yok).
5. Konsol menüsü: sipariş al, fişleri listele, toplam ciro, çık.
6. Geçersiz kahve adı / boyut `ArgumentException` ile reddedilsin.

## Fiyat tablosu

| Boyut | Çarpan | Ekstra | Ücret |
|---|---|---|---|
| Küçük | 0,8 | Süt | +8 |
| Orta | 1,0 | Şeker | +2 |
| Büyük | 1,25 | Buz | +1 |
| | | Karamel | +10 |

Örnek: Büyük + Süt + Karamel = 60 × 1,25 + 8 + 10 = **93,00 TL**

## Beklenen çıktı

```
--- Fiş #1 ---
Büyük Latte  [Süt, Karamel]
60,00 × 1,25 + 18,00 = 93,00 TL

Toplam ciro: 93,00 TL · 1 sipariş
```

## Ölçütler

| Ölçüt | Puan |
|---|---|
| enum ve Flags doğru tanımlı | 25 |
| readonly struct + hesaplanan Fiyat | 25 |
| Fiyat tablosu tek yerde | 15 |
| Fiş/toplam doğru | 20 |
| Menü + hata yönetimi | 15 |
