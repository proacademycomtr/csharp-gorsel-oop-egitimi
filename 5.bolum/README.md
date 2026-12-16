# Bölüm 5 — Döngüler

**Süre:** 4 ders saati · **Ön koşul:** Bölüm 4

> Aynı işi 100 kez yapmak için 100 satır yazmayız. Döngü, "bu işi şu kadar tekrarla"
> demenin yoludur. Oyunlar, listeler, hesaplamalar, menüler… hepsi döngüyle ayakta durur.

## Öğrenme hedefleri

- `for`, `while`, `do-while` arasındaki farkı ve hangi durumda hangisini seçeceğini bilir.
- Sayaç, koşul ve artış adımını doğru kurar; **sonsuz döngü** hatasını tanır.
- İç içe döngülerle tablo/desen üretebilir (çarpım tablosu, yıldız üçgeni).
- `break` ve `continue` ile döngü akışını kontrol edebilir.
- Döngü içinde biriktirme (toplam, ortalama, faktöriyel, fibonacci) yapabilir.

## Adım adım ders akışı

| Dk | Adım | Ne yapılır? |
|---|---|---|
| 0-30 | for | **01**: 1'den n'e toplam, geri sayım, adım |
| 30-55 | while / do-while | **02**: sayaç, en az bir kez çalışma farkı |
| 55-80 | İç içe döngü | **03**: çarpım tablosu, yıldız üçgeni |
| 80-100 | break / continue | **04**: asal kontrolü, erken çıkış |
| 100-125 | Birikimli hesap | **05**: ortalama, faktöriyel, fibonacci |
| 125-160 | Alıştırmalar | `02_alistirmalar` |
| 160-190 | Çözüm + proje | `03_cozumler`, `04_mini_proje` (tahmin oyunu) |
| 190-210 | Kapanış | "Sonsuz döngüye nasıl düşülür?" canlı deneme |

## Kavram özeti

```csharp
// for: kaç kez döneceği BELLİYSE
for (int i = 1; i <= 5; i++)
    Console.WriteLine(i);

// while: koşul doğru olduğu sürece (kaç kez bilinmiyorsa)
int sayi = 100;
while (sayi > 1)
{
    sayi = sayi / 2;      // koşulu değiştirmeyi unutma!
}

// do-while: en az BİR kez çalışır (menü, "tekrar oyna?")
string cevap;
do
{
    Console.WriteLine("Bir tur oynandı.");
    cevap = Console.ReadLine();
} while (cevap == "e");

// break: döngüden tamamen çık
// continue: bu turu atla, sonraki tura geç
```

| Döngü | Ne zaman? | Risk |
|---|---|---|
| `for` | Tekrar sayısı belli | Sınırları (`<` / `<=`) karıştırmak |
| `while` | Koşula bağlı | Koşulu güncellemeyi unutmak → sonsuz döngü |
| `do-while` | En az bir kez çalışmalı | Koşulu yanlış yazmak |

**Sık hatalar**
- `i <= 5` yerine `i < 5` yazıp bir eksik/ bir fazla dönmek.
- `while` içinde sayacı artırmayı unutmak → program donar (Ctrl+C ile durdurun).
- `for (int i = 0; i < 10; i--)` → sonsuz döngü.
- Dizi indeksini 1'den başlatmak (C#'ta diziler 0'dan başlar — Bölüm 8).

## Dosya haritası

| Yol | İçerik |
|---|---|
| `01_ornekler/Ornek01_ForDongusu.cs` | Sayma, toplam, geri sayım, adım |
| `01_ornekler/Ornek02_WhileDoWhile.cs` | `while` + `do-while` farkı |
| `01_ornekler/Ornek03_IcIceDonguler.cs` | Çarpım tablosu, yıldız üçgeni |
| `01_ornekler/Ornek04_BreakContinue.cs` | Asal kontrolü, erken çıkış |
| `01_ornekler/Ornek05_BirikimliHesaplama.cs` | Ortalama, faktöriyel, fibonacci |

## Mini proje: Sayı Tahmin Oyunu

Bilgisayarın 1-100 arasında tuttuğu sayıyı, "yukarı/aşağı" ipuçlarıyla bulan;
deneme sayısını sayan ve tekrar oynama seçeneği sunan oyun.
Yönerge: [`04_mini_proje/README.md`](04_mini_proje/README.md)

⬅️ [Bölüm 4](../4.bolum/README.md) · ➡️ [Bölüm 6 — Metotlar](../6.bolum/README.md)
