# Mini Proje — Not Değerlendirme Sistemi

**Süre:** 40 dk · **Zorluk:** ★★☆ · **Bölüm:** 4

## Hedef

Vize (%40) ve final (%60) notundan ortalama, harf notu ve geçme durumu üreten;
final 50 altındaysa ortalamaya bakmadan "kaldı" diyen uygulama.

## Kurallar

| Ortalama | Harf |
|---|---|
| 90-100 | A |
| 80-89 | B |
| 70-79 | C |
| 60-69 | D |
| 50-59 | E |
| 0-49 | F |

**Geçme:** ortalama ≥ 50 **ve** final ≥ 50.

## Adım adım

1. **TODO 1:** Harf notu için `if / else if` zinciri yazın (en yüksekten aşağı).
2. **TODO 2:** `gecti` değişkenini iki koşulla hesaplayın.
3. **TODO 3:** Öncelik sırası önemli: final < 50 kontrolü en üstte olmalı.
4. Kartın altına "Yorum: ..." satırı ekleyin.

## Değerlendirme

| Ölçüt | Puan |
|---|---|
| Harf notu doğru (sınır değerler: 89, 90) | 30 |
| Geçme kuralı iki koşullu | 25 |
| Yorum sırası doğru (final < 50 önce) | 20 |
| Kart düzeni bozulmuyor | 15 |
| Kodda açıklayıcı yorum | 10 |

## Sınır testi

Şu üçlüleri mutlaka deneyin: `(50, 50)`, `(100, 49)`, `(89, 90)`.
Beklenen: sırasıyla **E/Geçti**, **A/Kaldı**, **B/Geçti**.
