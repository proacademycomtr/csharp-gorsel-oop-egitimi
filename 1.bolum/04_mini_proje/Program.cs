using Egitim.Ortak;

// ============================================================
// MİNİ PROJE: KENDİNİ TANIT
// ============================================================
// Amaç: Bölüm 1'de öğrendiğiniz her şeyi tek bir programda birleştirmek.
// Aşağıdaki iskelet çalışır durumdadır; siz TODO'ları doldurarak geliştireceksiniz.
//
// Çalıştırma: dotnet run --project 1.bolum/04_mini_proje
// ============================================================

Konsol.Basla("Mini Proje – Kendini Tanıt");

// 1) Bilgileri topla
string ad = Konsol.MetinOku("Adınız", "Ayşe");
int yas = Konsol.SayiOku("Yaşınız", 12, 1, 120);
string ilgi = Konsol.MetinOku("En sevdiğiniz uğraş", "robotik");

// 2) Kartı çiz
// TODO 1: Çerçevenin genişliğini isim ve ilgi alanına göre ayarlayın.
//         İpucu: en uzun satırı bulup ona göre "-" çizin.
// TODO 2: Doğum yılını da karta ekleyin (DateTime.Now.Year - yas).
// TODO 3: Kullanıcıya "Kartı renkli yazdırmak ister misiniz?" diye sorun (Konsol.EvetMi).

Console.WriteLine();
Console.WriteLine("+--------------------------------------+");
Console.WriteLine("|           TANITIM KARTI              |");
Console.WriteLine("+--------------------------------------+");
Console.WriteLine($"| Ad      : {ad,-27}|");
Console.WriteLine($"| Yaş     : {yas,-27}|");
Console.WriteLine($"| Uğraş   : {ilgi,-27}|");
Console.WriteLine("+--------------------------------------+");

// 3) Kapanış
Console.WriteLine();
Konsol.Bilgi("Kendi bilgilerinizle deneyin: başka bir ad, başka bir uğraş...");
Konsol.Uyari("Görev: Kartı 3 satır daha zenginleştirin (okul, hayalindeki meslek, favori oyun).");
