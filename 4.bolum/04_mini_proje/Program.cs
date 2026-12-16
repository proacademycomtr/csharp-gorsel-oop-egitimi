using Egitim.Ortak;

// ============================================================
// MİNİ PROJE: NOT DEĞERLENDİRME SİSTEMİ
// ============================================================
// Vize %40, final %60. Ortalama + final kuralı + harf notu + yorum.
// ============================================================

Konsol.Basla("Mini Proje – Not Değerlendirme");

string ogrenci = Konsol.MetinOku("Öğrenci adı", "Ayşe Yılmaz");
int vize = Konsol.SayiOku("Vize notu (0-100)", 70, 0, 100);
int final = Konsol.SayiOku("Final notu (0-100)", 80, 0, 100);

double ortalama = vize * 0.40 + final * 0.60;

// TODO 1: Harf notunu if-else zinciriyle belirleyin (90 A, 80 B, 70 C, 60 D, 50 E, altı F).
string harf = "?";

// TODO 2: Geçme kuralı: ortalama >= 50 VE final >= 50.
bool gecti = false;

// TODO 3: Yorum ekleyin:
//   final < 50          → "Finalden 50 altı aldığı için kaldı."
//   ortalama >= 90      → "Muhteşem!"
//   ortalama >= 70      → "İyi iş."
//   gecti               → "Geçti."
//   diğer               → "Daha fazla çalışmalı."

Console.WriteLine();
Console.WriteLine("+-------------------------------------------+");
Console.WriteLine($"| Öğrenci : {ogrenci,-30}|");
Console.WriteLine($"| Vize    : {vize,-30}|");
Console.WriteLine($"| Final   : {final,-30}|");
Console.WriteLine($"| Ortalama: {ortalama,-30:0.0}|");
Console.WriteLine($"| Harf    : {harf,-30}|");
Console.WriteLine($"| Durum   : {(gecti ? "GEÇTİ" : "KALDI"),-30}|");
Console.WriteLine("+-------------------------------------------+");

Console.WriteLine();
Konsol.Uyari("TODO 1-3'ü tamamlayın: '?' ve yanlış durum bilgisi kaybolmalı.");
