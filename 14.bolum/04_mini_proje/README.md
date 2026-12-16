# Mini Proje — Günlük Defteri

**Süre:** 45-60 dk · **Kavramlar:** dosya okuma/yazma, CSV, enum, koleksiyon, istisna, LINQ sorguları

## Senaryo

Küçük bir günlük uygulaması: her gün bir not, ruh hali ve tarih.
Program kapanıp açıldığında kayıtlar **kaybolmaz**; `gunluk.csv` dosyasından geri yüklenir.

## İstenenler

1. `RuhHali` enum: `Mutlu, Normal, Uzgun, Heyecanli`.
2. `GunlukKaydi`: `Id`, `Tarih`, `RuhHali`, `Metin`.
3. `Gunluk` sınıfı:
   - `Ekle(metin, ruhHali)` → yeni kayıt, Id otomatik artsın.
   - `Listele()`, `Ara(kelime)`, `Sil(id)`, `Istatistik()`.
   - `Kaydet()` / `Yukle()` → `gunluk.csv` (ayraç `|`, metindeki `|` temizlenir).
4. Menü: ekle, listele, ara, sil, istatistik, kaydet, çık. Hatalar `try/catch` ile.
5. Tarih `dd.MM.yyyy HH:mm` biçiminde yazılsın; okurken `DateTime.TryParseExact`.
6. Bozuk satır dosyada varsa program çökmesin, satırı atlayıp saysın.

## Dosya biçimi

```
Id|Tarih|RuhHali|Metin
1|06.12.2026 09:30|Mutlu|Bugün C# öğrendim
```

## Beklenen çıktı

```
--- Günlük (3 kayıt) ---
#1  06.12.2026 09:30  Mutlu      Bugün C# öğrendim
#2  06.12.2026 14:10  Normal     Dizi konusunu tekrar ettim

Arama "C#": 1 sonuç
İstatistik: 3 kayıt · en sık ruh hali: Mutlu · 2 farklı gün
```

## Ölçütler

| Ölçüt | Puan |
|---|---|
| Kaydet/Yukle çalışıyor (program yeniden açılınca veri var) | 30 |
| CRUD + arama doğru | 25 |
| Bozuk satır atlanıyor | 15 |
| İstatistik doğru | 15 |
| Menü + hata yönetimi + yorumlar | 15 |
