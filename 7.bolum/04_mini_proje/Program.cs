using Egitim.Ortak;

// ============================================================
// MİNİ PROJE: METİN İSTATİSTİK ARACI
// ============================================================
Konsol.Basla("Mini Proje – Metin İstatistik Aracı");

string metin = Konsol.MetinOku("Bir paragraf yazın", "C# öğrenmek sabır ister ama çok eğlencelidir. Her gün pratik yap!");

// TODO 1: Toplam karakter sayısını (boşluklar dahil) yazdırın.
int karakterSayisi = 0;

// TODO 2: Boşluksuz karakter sayısını bulun (metin.Replace(" ", "").Length).
int bosluksuzKarakter = 0;

// TODO 3: Kelime sayısını Split ile bulun.
int kelimeSayisi = 0;

// TODO 4: Cümle sayısını nokta, ünlem, soru işaretine göre sayın.
int cumleSayisi = 0;

// TODO 5: En uzun kelimeyi bulun (ipucu Bölüm 7 örnek 05).
string enUzunKelime = "?";

// ---------- hazır kısım ----------
Console.WriteLine();
Console.WriteLine("+----------------------------+");
Console.WriteLine($"| Karakter (boşluklu) : {karakterSayisi,-6}|");
Console.WriteLine($"| Karakter (boşluksuz): {bosluksuzKarakter,-6}|");
Console.WriteLine($"| Kelime              : {kelimeSayisi,-6}|");
Console.WriteLine($"| Cümle               : {cumleSayisi,-6}|");
Console.WriteLine($"| En uzun kelime      : {enUzunKelime,-6}|");
Console.WriteLine("+----------------------------+");

Konsol.Uyari("TODO'ları tamamlayın: sayılar 0 yerine gerçek değerleri göstermeli.");
Konsol.Bilgi("Ekstra: en sık geçen harfi bulun (Dictionary — Bölüm 15).");
