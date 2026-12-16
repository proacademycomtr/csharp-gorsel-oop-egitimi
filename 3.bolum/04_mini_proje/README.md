# Mini Proje — Kişi Kartı Oluşturucu

**Süre:** 40 dk · **Zorluk:** ★★☆ · **Bölüm:** 3

## Hedef

Kullanıcıdan ad, yaş, boy, kilo ve öğrenci bilgisini alıp **doğru veri tipleriyle** saklayan,
vücut kitle indeksini ve doğum yılını hesaplayıp kart biçiminde yazdıran uygulama.

## Adım adım

1. `Program.cs` iskeletini çalıştırın: kartta `?` işaretleri görürsünüz (hesaplanmamış alanlar).
2. **TODO 1:** `vki = kilo / (boy * boy);` yazın. Önce `boy <= 0` kontrolü ekleyin.
3. **TODO 2:** `dogumYili = DateTime.Now.Year - yas;` yazın.
4. Kart hizasını bozmadan yeni 2 satır ekleyin (ör. okul, favori ders).
5. **Ekstra:** VKİ yorumu ekleyin (`if-else` — Bölüm 4'ün konusu, önceden deneyin).

## Değerlendirme

| Ölçüt | Puan |
|---|---|
| Tüm bilgiler doğru tipte (para `decimal`, ölçü `double`) | 30 |
| VKİ doğru hesaplanıyor ve 2 ondalık | 25 |
| Sıfır/negatif boy kontrolü | 15 |
| Kart hizası bozulmuyor | 20 |
| Kodda açıklayıcı yorumlar | 10 |

## Düşünün

- `harclik` neden `double` değil de `decimal`? Bir örnekle açıklayın.
- Yaş `byte` olsaydı hangi değerlerde sorun çıkardı? (`byte` 0-255 arasıdır.)
