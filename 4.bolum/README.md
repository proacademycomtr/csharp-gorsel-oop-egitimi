# Bölüm 4 — Operatörler ve Karar Yapıları

**Süre:** 4 ders saati · **Ön koşul:** Bölüm 3

> Programın "karar verme" yeteneği burada başlar. `if` olmadan hiçbir program
> gerçek bir iş yapamaz: "yaş 18'den küçükse…", "şifre yanlışsa…", "not 90'ın üstündeyse…".

## Öğrenme hedefleri

- Aritmetik (`+ - * / %`), karşılaştırma (`== != > < >= <=`) ve mantık (`&& || !`) operatörlerini kullanabilir.
- İşlem önceliğini ve tam sayı bölmesini doğru yorumlayabilir.
- `if / else if / else` zinciriyle çok koşullu kararlar yazabilir.
- `switch` ile çok seçenekli durumları düzenli biçimde ele alabilir.
- `?:` (ternary) operatörünü tek satırlık kararlarda kullanabilir.
- Kullanıcı girişini doğrulayarak "mutlu yol" dışındaki durumları yönetebilir.

## Adım adım ders akışı

| Dk | Adım | Ne yapılır? |
|---|---|---|
| 0-25 | Aritmetik | **01** örneği: `%`, `++`, öncelik, tam sayı bölmesi |
| 25-50 | Karşılaştırma | **02** örneği: `&&`, `\|\|`, `!`, kısa devre |
| 50-80 | if / else if | **03** örneği: yaş ve not değerlendirme |
| 80-105 | switch | **04** örneği: hafta günü, switch expression |
| 105-120 | Ternary | **05** örneği: tek satırlık karar ve doğrulama |
| 120-155 | Alıştırmalar | `02_alistirmalar` |
| 155-185 | Çözüm + proje | `03_cozumler`, `04_mini_proje` (Not Değerlendirme) |
| 185-200 | Kapanış | "Hangi durumda switch, hangi durumda if?" tartışması |

## Kavram özeti

```csharp
// Aritmetik
7 / 2        // 3  (tam sayı bölmesi!)
7 % 2        // 1  (kalan → tek/çift kontrolü)
7.0 / 2      // 3.5

// Karşılaştırma → her zaman bool döner
yas >= 18    // true/false
ad == "Ali"  // metin karşılaştırmada büyük/küçük harf DUYARLIDIR

// Mantık
yas >= 13 && yas <= 19     // arasında mı? (iki koşul da doğru olmalı)
ad == "Ali" || ad == "Ayşe" // biri doğruysa yeter
!ogrenciMi                  // değil mi?

// Karar
if (kosul) { ... }
else if (baskaKosul) { ... }
else { ... }

switch (gun) { case 1: ...; break; default: ...; }

// Ternary
string durum = yas >= 18 ? "Yetişkin" : "Çocuk";
```

**Kritik noktalar**
- `=` atama, `==` karşılaştırmadır. En sık yapılan hata bu.
- `&&` ve `||` **kısa devre** yapar: soldaki sonuç yeterliyse sağ taraf hiç çalışmaz.
- `switch` içinde `break` unutulursa "fall through" hatası oluşur (C# derleyici çoğunu yakalar).
- `string` karşılaştırmada `ToUpper()/ToLower()` veya `StringComparison` kullanın.

## Dosya haritası

| Yol | İçerik |
|---|---|
| `01_ornekler/Ornek01_AritmetikOperatorler.cs` | `%`, `++/--`, öncelik, bölme tuzağı |
| `01_ornekler/Ornek02_KarsilastirmaVeMantik.cs` | Mantık operatörleri, kısa devre |
| `01_ornekler/Ornek03_IfElse.cs` | Yaş kontrolü, not harfi |
| `01_ornekler/Ornek04_Switch.cs` | Gün adı, switch expression |
| `01_ornekler/Ornek05_TernaryVeDogrulama.cs` | Giriş doğrulama, `?:` |

## Sık yapılan hatalar

1. **`if (yas = 18)`** → atama yapar, her zaman `true` döner. `==` kullanın.
2. **`if (a > b > c)`** → C#'ta geçersizdir; `a > b && b > c` yazın.
3. **Noktalı virgülden sonra blok:** `if (x > 0);` → blok boştur, sonraki satır her zaman çalışır.
4. **`&&` yerine `&`:** `&` kısa devre yapmaz, iki tarafı da çalıştırır (nullable/bit işlemlerinde karışır).
5. **Metin karşılaştırmada büyük/küçük harf:** `"Ali" == "ali"` → `false`.

## Mini proje: Not Değerlendirme Sistemi

Vize/final notlarını alıp ortalama, harf notu ve geçme durumunu hesaplayan,
hatalı girişte kullanıcıyı uyaran uygulama.
Yönerge: [`04_mini_proje/README.md`](04_mini_proje/README.md)

⬅️ [Bölüm 3](../3.bolum/README.md) · ➡️ [Bölüm 5 — Döngüler](../5.bolum/README.md)
