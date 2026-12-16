# Mini Proje — Hesap Makinesi Formu

**Süre:** 45 dk · **Zorluk:** ★★☆ · **Bölüm:** 2

## Hedef

Formdaki iki metin kutusuna sayı yazan, düğmeye basınca sonucu etikete yazan
bir hesap makinesi. **Hatalı girişte program çökmemeli.**

## Konsol sürümü (her platform)

`Program.cs` iskeleti hazır: menü + iki sayı okuma + `switch` var.
Sizden beklenen:

1. **TODO 1-2:** `+`, `-`, `*` işlemlerini tamamlayın.
2. **TODO 3:** Bölmede `b == 0` kontrolü yapın: "Sıfıra bölme yapılamaz" uyarısı verip
   sonucu yazdırmadan devam edin.
3. Ekstra: Sonucu 2 ondalık basamakla gösterin: `sonuc.ToString("0.00")`.

## WinForms sürümü (Windows)

`Forms/HesapMakinesiForm.cs` + `HesapMakinesiForm.Designer.cs` tam çalışan formu içerir:

1. Visual Studio → *Windows Forms App* (.NET 8) → `HesapMakinesi`.
2. İki dosyanın içeriğini kopyalayın (sınıf adlarını projeyle eşleştirin).
3. `F5` → 7 + 5 = 12; ardından `7` yerine `abc` yazıp deneyin: **çökmemeli**, uyarı vermeli.

## Değerlendirme

| Ölçüt | Puan |
|---|---|
| Dört işlem doğru sonuç veriyor | 30 |
| Sıfıra bölme kontrolü | 20 |
| Harfli girişte çökmüyor, anlaşılır uyarı | 25 |
| Kod okunur (anlamlı isimler, yorumlar) | 15 |
| Sonuç 2 ondalık gösteriliyor | 10 |

## Düşünün

- Sonucu bir **geçmiş listesinde** tutmak isterseniz hangi veri yapısı gerekir?
  (Cevap: Bölüm 15 — `List<string>`.)
- Aynı hesap makinesini `Hesap` adında bir **sınıfa** taşırsak ne kazanırız?
  (Cevap: Bölüm 10 — kapsülleme; hesap kuralı tek yerde yaşar.)
