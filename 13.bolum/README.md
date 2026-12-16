# Bölüm 13 — Hata Yönetimi (İstisnalar)

**Süre:** 4 ders saati · **Ön koşul:** Bölüm 10-12

> Program her zaman mutlu yolda çalışmaz: kullanıcı harf yazar, dosya yoktur, internet kopar.
> **İstisna (exception)** bir sorunun "yukarıya bildirilmesi"dir. `try/catch` bu bildirimi yakalar.
> Kural: hatayı **gördüğün yerde ve anlamlı şekilde** ele al; sessizce yutma.

## Öğrenme hedefleri

- `try / catch / finally` akışını ve çalışma sırasını açıklar.
- Doğru istisna türünü seçer (`FormatException`, `ArgumentNullException`, `InvalidOperationException`...).
- `when` filtresi ve çoklu `catch` sırasını kullanır.
- Kendi istisna sınıfını (`Exception` türevi) yazar; ek bilgi taşır.
- `throw;` ile yığın izini (stack trace) korur; `throw ex;`'in neden kötü olduğunu bilir.
- "İstisna mı, dönüş değeri mi?" kararını verir (`TryParse`, `TryX` deseni).
- `using` / `finally` ile kaynağı her koşulda serbest bırakır.

## Adım adım ders akışı

| Dk | Adım | Ne yapılır? |
|---|---|---|
| 0-45 | try/catch | **01**: sayı çevirme, bölme, taşma |
| 45-85 | Çoklu catch + filtre | **02**: `when`, sıra, `throw;` |
| 85-115 | finally / using | **03**: kaynak temizliği, `return` + `finally` |
| 115-155 | Özel istisna | **04**: `Exception` türevi, `InnerException` |
| 155-185 | Doğrulama | **05**: guard clause, `TryX` deseni |
| 185-215 | Alıştırmalar | `02_alistirmalar` |
| 215-240 | Çözüm + mini proje | Kütüphane ödünç sistemi |

## Kavram özeti

```csharp
try
{
    int yas = int.Parse(Console.ReadLine());   // hatalı giriş → FormatException
    Console.WriteLine(100 / yas);              // yas = 0 → DivideByZeroException
}
catch (FormatException ex)
{
    Console.WriteLine($"Sayı değil: {ex.Message}");
}
catch (DivideByZeroException)
{
    Console.WriteLine("Sıfıra bölünmez.");
}
catch (Exception ex) when (ex is not OutOfMemoryException)
{
    Console.WriteLine($"Beklenmeyen: {ex.Message}");
    throw;          // ← yığın izini koruyarak yukarıya ilet
}
finally
{
    Console.WriteLine("Her durumda çalışır (kaynak temizliği).");
}
```

| İstisna | Ne zaman? |
|---|---|
| `FormatException` | Metin sayıya çevrilemedi |
| `OverflowException` | Sayı tipin sınırını aştı |
| `DivideByZeroException` | Tam sayı bölmede bölen 0 |
| `NullReferenceException` | `null` nesnenin üyesine erişim (genelde programcı hatası) |
| `ArgumentNullException` | Metoda `null` geçildi |
| `ArgumentException` | Parametre kurala uymuyor |
| `InvalidOperationException` | Nesnenin mevcut durumu işleme izin vermiyor |
| `IndexOutOfRangeException` | Dizi sınırı dışı |
| `KeyNotFoundException` | Sözlükte anahtar yok |
| `FileNotFoundException` | Dosya bulunamadı |

**Ne zaman istisna, ne zaman dönüş değeri?**
- Kullanıcı girdisi **beklenen** bir hata kaynağıdır → `TryParse` / `TryX` (ucuz, akış kontrolü).
- Programcı hatası veya iş kuralı ihlali → istisna (`ArgumentException`, `InvalidOperationException`).
- Performans için istisnayı döngü içinde akış kontrolü olarak kullanmayın.

**Sık hatalar**
- Boş `catch { }` → hatayı yutar, hata ayıklamayı imkânsızlaştırır.
- `catch (Exception)` bloğunu her şeyin üstüne koymak → özel catch'ler hiç çalışmaz.
- `throw ex;` → yığın izi sıfırlanır; `throw;` kullanın.
- `finally` içinde `return` yazmak → önceki `return` değerini ezer.
- İstisnayı mesaj metnine bakarak ayırmak → tür + `when` filtresi kullanın.

## Dosya haritası

| Yol | İçerik |
|---|---|
| `01_ornekler/Ornek01_TryCatch.cs` | temel akış, üç istisna türü |
| `01_ornekler/Ornek02_CokluCatchVeFiltre.cs` | sıra, `when`, `throw;` |
| `01_ornekler/Ornek03_FinallyVeUsing.cs` | kaynak temizliği |
| `01_ornekler/Ornek04_ThrowVeOzelIstisna.cs` | özel istisna, inner exception |
| `01_ornekler/Ornek05_IsKuraliDogrulama.cs` | guard clause, Try deseni |

## Mini proje: Kütüphane Ödünç Sistemi

`Kitap`, `Uye`, `Kutuphane`; üç özel istisna (`KitapYok`, `StokYok`, `CezaVar`).
Menü hata alsa da çökmez, kullanıcıya anlamlı mesaj verir.
Yönerge: [`04_mini_proje/README.md`](04_mini_proje/README.md)

⬅️ [Bölüm 12](../12.bolum/README.md) · ➡️ [Bölüm 14 — Dosya ve Klasör İşlemleri](../14.bolum/README.md)
