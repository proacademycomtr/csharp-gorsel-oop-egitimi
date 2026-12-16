using Egitim.Ortak;

// ============================================================
// MİNİ PROJE: KİŞİ KARTI OLUŞTURUCU
// ============================================================
// Amaç: her bilgi için doğru veri tipini seçmek ve dönüşümleri güvenli yapmak.
// ============================================================

Konsol.Basla("Mini Proje – Kişi Kartı");

// 1) Bilgileri doğru tiplerle topla
string ad      = Konsol.MetinOku("Ad Soyad", "Ayşe Yılmaz");
int yas        = Konsol.SayiOku("Yaş", 12, 1, 120);
double boy     = Konsol.OndalikOku("Boy (metre)", 1.52);
double kilo    = Konsol.OndalikOku("Kilo (kg)", 45);
bool ogrenciMi = Konsol.EvetMi("Öğrenci misiniz?");
decimal harclik = 250.75m;   // para → decimal (sabit örnek)

// 2) Hesaplamalar
// TODO 1: VKİ = kilo / (boy * boy) hesaplayın.
double vki = 0;

// TODO 2: Doğum yılını hesaplayın (DateTime.Now.Year - yas).
int dogumYili = 0;

// 3) Kartı yazdır (hizalama için {-20} genişlik biçimi kullanıldı)
Console.WriteLine();
Console.WriteLine("+------------------------------------------+");
Console.WriteLine("|             KİŞİ KARTI                   |");
Console.WriteLine("+------------------------------------------+");
Console.WriteLine($"| {"Ad",-18}: {ad,-18}|");
Console.WriteLine($"| {"Yaş",-18}: {yas,-18}|");
Console.WriteLine($"| {"Doğum yılı",-18}: {(dogumYili == 0 ? "?" : dogumYili.ToString()),-18}|");
Console.WriteLine($"| {"Boy (m)",-18}: {boy,-18:0.00}|");
Console.WriteLine($"| {"Kilo (kg)",-18}: {kilo,-18:0.0}|");
Console.WriteLine($"| {"VKİ",-18}: {(vki == 0 ? "?" : vki.ToString("0.00")),-18}|");
Console.WriteLine($"| {"Öğrenci",-18}: {(ogrenciMi ? "Evet" : "Hayır"),-18}|");
Console.WriteLine($"| {"Harçlık",-18}: {harclik,-18:0.00} TL|");
Console.WriteLine("+------------------------------------------+");

Console.WriteLine();
Konsol.Uyari("TODO 1 ve TODO 2'yi tamamlayın; '?' işaretleri kaybolmalı.");
Konsol.Bilgi("Ekstra: VKİ < 18.5 ise 'zayıf', 18.5-25 'normal', üstü 'fazla kilolu' yazdırın (Bölüm 4).");
