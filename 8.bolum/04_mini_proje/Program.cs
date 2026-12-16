using Egitim.Ortak;

// ============================================================
// MİNİ PROJE: SINIF NOT DEFTERİ
// ============================================================
Konsol.Basla("Mini Proje – Sınıf Not Defteri");

int adet = Konsol.SayiOku("Kaç öğrenci var", 5, 1, 30);

string[] adlar = new string[adet];
int[] notlar = new int[adet];

for (int i = 0; i < adet; i++)
{
    adlar[i] = Konsol.MetinOku($"{i + 1}. öğrencinin adı", $"Öğrenci {i + 1}");
    notlar[i] = Konsol.SayiOku($"{adlar[i]} notu", 50 + i * 5, 0, 100);
}

// TODO 1: Sınıf ortalamasını hesaplayın (int/double tuzağına dikkat).
double ortalama = 0;

// TODO 2: En yüksek notu ve o nota sahip öğrencinin adını bulun.
int enYuksek = 0; string enIyiOgrenci = "?";

// TODO 3: 50'nin altında kalan öğrencileri listeleyin.
int kalan = 0;

// ---------- rapor ----------
Console.WriteLine();
Console.WriteLine("No  Ad                  Not   Durum");
Console.WriteLine("-------------------------------------");
for (int i = 0; i < adet; i++)
{
    string durum = notlar[i] >= 50 ? "Geçti" : "Kaldı";
    Console.WriteLine($"{i + 1,-3} {adlar[i],-20} {notlar[i],4}   {durum}");
}
Console.WriteLine("-------------------------------------");
Console.WriteLine($"Ortalama    : {ortalama:0.00}");
Console.WriteLine($"En yüksek   : {enYuksek} ({enIyiOgrenci})");
Console.WriteLine($"Kalan sayısı: {kalan}");

Konsol.Uyari("TODO'ları tamamlayınca rapor tamamlanacak.");
Konsol.Bilgi("Ekstra: notları büyükten küçüğe sıralayıp ilk 3'ü yazdırın (Array.Sort + Reverse).");
