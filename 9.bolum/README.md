# Bölüm 9 — Dizi Algoritmaları ve Problem Çözme

**Süre:** 5 ders saati · **Ön koşul:** Bölüm 8

> "Algoritma" korkutucu bir kelime değil: bir problemi adım adım çözme tarifidir.
> Bu bölümde arama, sıralama, asal sayılar, sayı sistemleri ve küçük bir simülasyon yazacağız.
> Buradaki kalıplar, mülakatlarda ve gerçek projelerde tekrar tekrar karşınıza çıkar.

## Öğrenme hedefleri

- Doğrusal arama ile ikili aramayı karşılaştırıp doğru olanı seçebilir.
- Kabarcık sıralamasını (bubble sort) adım adım açıklayabilir ve yazabilir.
- Eratosthenes kalburu ile asal sayıları bulabilir; fibonacciyi verimli üretebilir.
- 10'luk sayıyı 2'lik/16'lık sisteme ve geri dönüştürebilir.
- Dizi tabanlı simülasyon (zar atma) yazıp sonuçları yorumlayabilir.

## Adım adım ders akışı

| Dk | Adım | Ne yapılır? |
|---|---|---|
| 0-35 | Arama | **01**: doğrusal vs ikili arama, adım sayısı ölçümü |
| 35-70 | Sıralama | **02**: bubble sort, swap, tur sayısı |
| 70-100 | Asal/Fibonacci | **03**: kalbur, verimli fibonacci |
| 100-125 | Sayı sistemleri | **04**: decimal ↔ binary ↔ hex |
| 125-150 | Simülasyon | **05**: zar atma, olasılık gözlemi |
| 150-185 | Alıştırmalar | `02_alistirmalar` |
| 185-215 | Çözüm + proje | `03_cozumler`, `04_mini_proje` (algoritma laboratuvarı) |
| 215-240 | Kapanış | "Aynı sonucu daha az adımda nasıl buluruz?" |

## Kavram özeti

| Algoritma | Fikir | Karmaşıklık | Şart |
|---|---|---|---|
| Doğrusal arama | Baştan sona bak | O(n) | Yok |
| İkili arama | Ortadan ikiye böl | O(log n) | Dizi **sıralı** olmalı |
| Bubble sort | Komşuları yer değiştir | O(n²) | Yok |
| Kalbur | Katları ele | O(n log log n) | 2..n aralığı |

```csharp
// İkili arama (sıralı dizide)
int alt = 0, ust = dizi.Length - 1;
while (alt <= ust)
{
    int orta = (alt + ust) / 2;
    if (dizi[orta] == hedef) return orta;
    if (dizi[orta] < hedef) alt = orta + 1;
    else ust = orta - 1;
}
return -1;

// Bubble sort
for (int i = 0; i < n - 1; i++)
    for (int j = 0; j < n - 1 - i; j++)
        if (dizi[j] > dizi[j + 1])
            (dizi[j], dizi[j + 1]) = (dizi[j + 1], dizi[j]);  // tuple swap
```

**Sık hatalar**
- Sıralanmamış dizide ikili arama yapmak → sessizce yanlış sonuç.
- Bubble sort'ta `j < n - 1 - i` yerine `j < n - 1` yazmak → gereksiz turlar (hata değil, yavaşlık).
- `(alt + ust) / 2` çok büyük dizilerde taşabilir; `alt + (ust - alt) / 2` güvenlidir.
- Fibonacci'yi özyinelemeyle büyük n için hesaplamak → dakikalar sürer.

## Dosya haritası

| Yol | İçerik |
|---|---|
| `01_ornekler/Ornek01_AramaAlgoritmalari.cs` | Doğrusal/ikili arama, adım sayısı |
| `01_ornekler/Ornek02_SiralamaAlgoritmalari.cs` | Bubble sort, adım adım çıktı |
| `01_ornekler/Ornek03_AsalVeFibonacci.cs` | Kalbur, fibonacci dizisi |
| `01_ornekler/Ornek04_SayiSistemiDonusumu.cs` | 2'lik/16'lık dönüşüm |
| `01_ornekler/Ornek05_OyunVeSimulasyon.cs` | Zar atma, frekans tablosu |

## Mini proje: Algoritma Laboratuvarı

Menüden arama, sıralama, asal sayma ve sayı dönüşümünü çalıştıran; her işlemin
**kaç adım** sürdüğünü raporlayan uygulama.
Yönerge: [`04_mini_proje/README.md`](04_mini_proje/README.md)

⬅️ [Bölüm 8](../8.bolum/README.md) · ➡️ [Bölüm 10 — Sınıf ve Nesne](../10.bolum/README.md)
