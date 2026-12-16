# Bölüm 6 — Metotlar

**Süre:** 4 ders saati · **Ön koşul:** Bölüm 4-5

> Metot, bir işi **isimlendirip** tek yere yazdığımız kod bloğudur.
> "AlanHesapla", "GecerliMi", "Ortalama" gibi isimler kodun ne yaptığını anlatır.
> Bu bölüm, küçük programlardan büyük projelere geçişin kapısıdır.

## Öğrenme hedefleri

- Parametresiz, parametreli ve geri değer döndüren metotlar yazabilir.
- `return` ile değer döndürme ve erken çıkış yapabilir.
- Varsayılan parametre ve isimli argüman kullanabilir.
- Metot aşırı yükleme (overload) ile aynı isme farklı imzalar verebilir.
- `ref`, `out`, `params` anahtar kelimelerinin ne zaman gerektiğini bilir.
- Basit özyinelemeli (recursive) çözüm yazabilir ve durma koşulunun önemini açıklar.

## Adım adım ders akışı

| Dk | Adım | Ne yapılır? |
|---|---|---|
| 0-30 | Metot temelleri | **01**: `void`, parametre, `return`, `static` |
| 30-55 | Parametreler | **02**: varsayılan değer, isimli argüman, değer kopyası |
| 55-80 | Aşırı yükleme | **03**: aynı isim farklı imza, local function |
| 80-105 | ref/out/params | **04**: değiştirme, dışarı değer verme, esnek argüman |
| 105-125 | Özyineleme | **05**: faktöriyel, fibonacci, durma koşulu |
| 125-160 | Alıştırmalar | `02_alistirmalar` |
| 160-190 | Çözüm + proje | `03_cozumler`, `04_mini_proje` (metot kütüphanesi) |
| 190-210 | Kapanış | "Aynı kodu 2 kez yazdıysan metot yap" kuralı |

## Kavram özeti

```csharp
// 1) Değer döndürmeyen (void) metot
static void Selamla(string ad)
{
    Console.WriteLine($"Merhaba {ad}!");
}

// 2) Değer döndüren metot
static int Kare(int sayi)
{
    return sayi * sayi;
}

// 3) Varsayılan parametre + isimli argüman
static double Alan(double en, double boy = 1)
{
    return en * boy;
}
Alan(5);              // boy = 1
Alan(boy: 3, en: 4);  // isimli → sıra önemli değil

// 4) Aşırı yükleme: aynı isim, farklı parametreler
static double Alan(double yariCap) => 3.14 * yariCap * yariCap;  // daire
// static double Alan(double en, double boy)  → dikdörtgen (yukarıda)

// 5) out: metot dışarı ek bilgi verir
static bool SayiMi(string metin, out int sayi)
{
    return int.TryParse(metin, out sayi);
}
```

| Anahtar | Ne yapar? | Ne zaman? |
|---|---|---|
| `ref` | Değişkeni **okur ve değiştirir** | Çağıranın değeri gerçekten değişmeli |
| `out` | Dışarı **değer verir** (önce atanmalı) | `TryParse` gibi "başarılı mı + sonuç" |
| `params` | Değişken sayıda argüman | `Topla(1,2,3,4)` gibi |

**Sık hatalar**
- Metodu çağırmayı unutmak: yazdın ama `()` yok → hiçbir şey olmaz.
- `void` metotta `return deger;` kullanmak → derleme hatası.
- Aşırı yüklemede aynı imzayı iki kez yazmak (`Alan(int)` ve `Alan(int)`).
- Özyinelemede durma koşulunu unutmak → `StackOverflowException`.
- Metot içinde `Console.ReadLine` ile kullanıcıya sormak → metodu test edilemez yapar.

## Dosya haritası

| Yol | İçerik |
|---|---|
| `01_ornekler/Ornek01_MetotTemelleri.cs` | `void`, parametre, `return` |
| `01_ornekler/Ornek02_ParametrelerVeVarsayilanDegerler.cs` | Varsayılan ve isimli argüman |
| `01_ornekler/Ornek03_AsiriYuklemeVeLocalFunction.cs` | Overload + local function |
| `01_ornekler/Ornek04_RefOutParams.cs` | `ref`, `out`, `params` |
| `01_ornekler/Ornek05_OzyinelemeRecursion.cs` | Faktöriyel, fibonacci |

## Mini proje: Metot Kütüphanesi

Menüden seçilen işlemleri (alan, faktöriyel, asal, ortalama) **her biri ayrı metot**
olarak yazan küçük bir "araç kutusu" uygulaması.
Yönerge: [`04_mini_proje/README.md`](04_mini_proje/README.md)

⬅️ [Bölüm 5](../5.bolum/README.md) · ➡️ [Bölüm 7 — Math ve String](../7.bolum/README.md)
