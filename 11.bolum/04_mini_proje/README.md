# Mini Proje — Şekil Stüdyosu

**Süre:** 60 dk · **Kavramlar:** soyut sınıf, kalıtım, override, polimorfizm, arayüz, koleksiyon

## Senaryo

Bir tasarım stüdyosu, müşterileri için şekiller ekliyor ve alan/çevre raporu istiyor.
Stüdyo **hangi şeklin ne olduğunu bilmek zorunda değil**: her şekil kendi alanını hesaplar.

## İstenenler

1. `Sekil` **soyut** sınıfı: `Ad`, `abstract Alan()`, `abstract Cevre()`, `virtual Tanit()`.
2. `Daire`, `Dikdortgen`, `Ucgen` alt sınıfları (üçgende Heron formülü).
3. `SekilStudyo` sınıfı: `Ekle`, `Listele`, `ToplamAlan`, `EnBuyuk`, `TurRaporu`.
4. Konsol menüsü: şekil ekle (tür seçimi), listele, rapor, temizle, çık.
5. Hatalı giriş (negatif kenar, üçgen eşitsizliği) `ArgumentException` ile reddedilsin.
6. (Windows) `Forms/SekilFormu.cs` arayüzü.

## Kural: üçgen eşitsizliği

`a + b > c`, `a + c > b`, `b + c > a` sağlanmıyorsa üçgen yoktur.
Bunu `Ucgen` yapıcısında kontrol edin — arayüzde değil.

## Beklenen rapor

```
--- Şekil Stüdyosu (4 şekil) ---
Daire        r=2          alan     12,57   çevre     12,57
Dikdörtgen   3x5          alan     15,00   çevre     16,00
Üçgen        6-8-10       alan     24,00   çevre     24,00
Daire        r=1,5        alan      7,07   çevre      9,42

Toplam alan : 58,64
En büyük    : Üçgen (24,00)
Tür dağılımı: Daire 2 · Dikdörtgen 1 · Üçgen 1
```

## Ölçütler

| Ölçüt | Puan |
|---|---|
| Soyut taban + 3 alt sınıf doğru | 25 |
| Polimorfik döngü (tür kontrolü yok) | 20 |
| Üçgen kuralı sınıfta | 15 |
| Rapor/toplam doğru | 20 |
| Menü ve hata yönetimi | 10 |
| Yorumlar ve isimlendirme | 10 |
