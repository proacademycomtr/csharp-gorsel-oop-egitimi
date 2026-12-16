using Egitim.Ortak;

// ============================================================
// MİNİ PROJE: SAYI TAHMİN OYUNU
// ============================================================
// Bilgisayar 1-100 arası bir sayı tutar; oyuncu ipuçlarıyla bulur.
// ============================================================

Konsol.Basla("Mini Proje – Sayı Tahmin Oyunu");
Konsol.Bilgi("1-100 arasında bir sayı tuttum. Bakalım kaç denemede bulacaksın!");

Random rnd = new Random();
int hedef = rnd.Next(1, 101);
int deneme = 0;
int tahmin;

// TODO 1: deneme sayacını her tahminde artırın.
// TODO 2: tahmin < hedef ise "Daha büyük", tahmin > hedef ise "Daha küçük" yazdırın.
//         Doğru bilince döngü bitsin.
// TODO 3: Oyun sonunda deneme sayısına göre yorum yazdırın:
//         1-3 → "Şanslısın!", 4-7 → "İyi iş!", 8+ → "Biraz daha pratik yapmalısın."

do
{
    tahmin = Konsol.SayiOku("Tahmininiz", 50, 1, 100);
    // TODO 1 burada

    // TODO 2 burada — ipucu veya "bildin" mesajı

} while (tahmin != hedef);

// TODO 3: yorum

Konsol.Bilgi($"Doğru sayı: {hedef}");
Konsol.Uyari("TODO'ları tamamlayınca oyun gerçek bir oyun olacak.");
