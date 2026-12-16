# Mini Proje — Banka Hesabı Simülasyonu

**Süre:** 45-60 dk · **Kullanılan kavramlar:** sınıf, nesne, kapsülleme, yapıcı, salt okunur özellik, metot, `List<string>`, istisna

## Senaryo

Bir mahalle bankasının tek hesabını yöneten küçük bir program yazıyoruz.
Kasiyer (kullanıcı) para yatırır, para çeker, geçmişi görür. **Kurallar hesabın içinde**
olduğu için kasiyer yanlış bir şey yapamaz.

## Kurallar (sınıfın içinde olacak)

1. Bakiye asla negatif olamaz.
2. Yatırma/çekme tutarı 0'dan büyük olmalı.
3. Bakiye yetersizse çekme reddedilir (`InvalidOperationException`).
4. Her işlem geçmişe `saat  ±tutar  → yeni bakiye` olarak yazılır.
5. Bakiye dışarıdan **değiştirilemez** (`private set`).
6. Hesap sahibi boş olamaz.

## Adım adım

1. `BankaHesabi` sınıfını yazın: `_sahip`, `_bakiye`, `_gecmis`.
2. `ParaYatir`, `ParaCek`, `GecmisiYazdir`, `Ozet` metotlarını ekleyin.
3. `Program.cs` menüsünü tamamlayın: 1 yatır, 2 çek, 3 geçmiş, 4 özet, 0 çık.
4. Hatalı girişte program çökmesin: `try/catch` ile mesajı gösterip menüye dönün.
5. (Windows) `Forms/BankaFormu.cs` ile aynı sınıfı butonlu arayüze bağlayın.

## Beklenen çıktı (örnek)

```
=== Banka Hesabı — Ayşe ===
1) Para yatır   2) Para çek   3) Geçmiş   4) Özet   0) Çık
Seçim: 1
Tutar: 250
✔ 250,00 TL yatırıldı. Bakiye: 1.250,00 TL

Seçim: 2
Tutar: 5000
✖ Yetersiz bakiye. Bakiye: 1.250,00 TL
```

## Değerlendirme ölçütleri

| Ölçüt | Puan |
|---|---|
| Bakiye dışarıdan değiştirilemiyor | 20 |
| Negatif tutar ve yetersiz bakiye reddediliyor | 20 |
| İşlem geçmişi doğru kaydediliyor | 20 |
| Menü hatalı girişte çökmüyor | 20 |
| İsimlendirme ve yorumlar anlaşılır | 10 |
| Form arayüzü (Windows, isteğe bağlı) | 10 |

## Teslim

`BankaHesabi.cs` + `Program.cs` (ve varsa form dosyaları). Çözümü `03_cozumler` ile
karşılaştırmadan önce kendi testlerinizi yazın: 0 TL, negatif tutar, tam bakiye, boş sahip.
