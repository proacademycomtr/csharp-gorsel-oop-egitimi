# Mini Proje — Kendini Tanıt

**Süre:** 30-45 dk · **Zorluk:** ★☆☆ · **Bölüm:** 1

## Ne yapıyoruz?

Konsolda çalışan, kullanıcıdan bilgi alıp düzenli bir **tanıtım kartı** yazdıran program.

```
+--------------------------------------+
|           TANITIM KARTI              |
+--------------------------------------+
| Ad      : Ayşe                       |
| Yaş     : 12                         |
| Uğraş   : robotik                    |
+--------------------------------------+
```

## Adım adım

1. `Program.cs` dosyasını açın, mevcut iskeleti çalıştırın.
2. **TODO 1:** Çerçevenin genişliğini hesaplayın. İpucu: `ad.Length`,
   `ilgi.Length` ve `Math.Max` (Bölüm 7) veya basit `if` (Bölüm 4).
   Şimdilik sabit 38 karakter genişlik kabul edilebilir.
3. **TODO 2:** Doğum yılını ekleyin: `int dogumYili = DateTime.Now.Year - yas;`
4. **TODO 3:** Renk seçimi sorun: `Konsol.EvetMi("Renkli yazdırayım mı?")`
   Cevap `true` ise `Konsol.Bilgi`, değilse `Console.WriteLine` kullanın.
5. Kartı en az **6 satır** bilgi içerecek şekilde genişletin.

## Değerlendirme ölçütleri

| Ölçüt | Puan |
|---|---|
| Program hatasız derleniyor ve çalışıyor | 30 |
| Kart hizası bozulmuyor (tüm satırlar aynı genişlikte) | 25 |
| En az 6 bilgi satırı var | 20 |
| Kodda en az 3 açıklayıcı yorum var | 15 |
| Renk seçimi çalışıyor | 10 |

## Kendinize sorun

- Kullanıcı adını **çok uzun** yazarsa kart bozulur mu? Nasıl önlerdiniz?
- Aynı kartı 5 arkadaşınız için arka arkaya yazdırmak isterseniz ne gerekir?
  (Cevap: Bölüm 5 — döngüler.)
