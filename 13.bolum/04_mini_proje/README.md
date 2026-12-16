# Mini Proje — Kütüphane Ödünç Sistemi

**Süre:** 45 dk · **Kavramlar:** try/catch/finally, özel istisna, guard clause, koleksiyon, iş kuralı

## Senaryo

Bir okul kütüphanesi: kitapların stoğu ve üyelerin ceza borcu vardır.
Ödünç verme üç kurala bağlıdır ve her kural **kendi istisna türüyle** bildirilir.

## İş kuralları

| Durum | İstisna | Mesaj |
|---|---|---|
| Kitap adı bulunamadı | `KitapYokException` | "Kitap bulunamadı: X" |
| Stok 0 | `StokYokException` | "X şu anda ödünçte." |
| Üyenin cezası var | `CezaVarException` | "Önce X TL cezayı ödeyin." |
| Üye zaten 3 kitap aldı | `LimitAsildiException` | "En fazla 3 kitap." |

## İstenenler

1. `Kitap` (Ad, Stok), `Uye` (Ad, CezaBorcu, AldigiKitaplar).
2. `Kutuphane`: kitap/üye kaydı, `OduncVer(uyeNo, kitapAdi)`, `IadeEt(...)`.
3. `OduncVer` sırayla tüm kuralları kontrol etsin (guard clause).
4. Menü hata alsa da **çökmesin**: `try/catch` ile mesaj gösterip menüye dönsün.
5. `finally` ile her işlem sonunda "işlem kaydedildi" logu yazılsın.
6. Başarılı ödünçte stok 1 azalsın, üyenin listesine eklensin.

## Beklenen çıktı

```
1) Ödünç ver  2) İade et  3) Liste  0) Çık
Seçim: 1
Üye no: 1
Kitap: Sefiller
✔ Sefiller → Ayşe'ye verildi (kalan stok 2)

Seçim: 1
Üye no: 2
Kitap: Sefiller
✖ Önce 25,00 TL cezayı ödeyin.
```

## Ölçütler

| Ölçüt | Puan |
|---|---|
| 4 kural + 4 istisna türü | 30 |
| Guard clause sırası doğru | 15 |
| Stok/üye listesi tutarlı | 20 |
| Menü çökmüyor, mesajlar anlaşılır | 20 |
| finally logu + yorumlar | 15 |
