using Egitim.Ortak;

namespace Bolum04.Ornekler;

/// <summary>
/// ARİTMETİK OPERATÖRLER
/// =====================
/// + - * /  → bildiğiniz işlemler
/// %        → KALAN (mod). Tek/çift, bölünebilme, döngü sınırı için çok kullanılır.
/// ++ / --  → 1 artır / 1 azalt
/// Öncelik  → çarpma/bölme, toplama/çıkarmadan ÖNCE gelir; şüphe varsa parantez kullanın.
/// </summary>
internal static class Ornek01_AritmetikOperatorler
{
    public static void Calistir()
    {
        Konsol.Baslik("Aritmetik operatörler");

        int a = 17, b = 5;

        Console.WriteLine($"a + b = {a + b}");
        Console.WriteLine($"a - b = {a - b}");
        Console.WriteLine($"a * b = {a * b}");
        Console.WriteLine($"a / b = {a / b}   ← tam sayı bölmesi: ondalık atıldı");
        Console.WriteLine($"a % b = {a % b}   ← kalan");

        // Ondalıklı bölme için en az bir taraf double olmalı.
        Console.WriteLine($"(double)a / b = {(double)a / b}");

        // TEK/ÇİFT kontrolü: kalan 0 ise çift.
        Console.WriteLine($"a çift mi? {a % 2 == 0}");
        Console.WriteLine($"b çift mi? {b % 2 == 0}");

        // Artırma / azaltma
        int sayac = 10;
        sayac++;                       // sonra kullan
        ++sayac;                       // önce artır (burada fark yok)
        Console.WriteLine($"sayac = {sayac}");

        int x = 5;
        Console.WriteLine($"x++ → {x++} sonraki x: {x}");   // önce eski değeri yazdırır
        Console.WriteLine($"++x → {++x}");                  // önce artırır

        // Öncelik
        int sonuc = 2 + 3 * 4;         // 14 (çarpma önce)
        int parantezli = (2 + 3) * 4;  // 20
        Console.WriteLine($"2 + 3 * 4 = {sonuc}, (2 + 3) * 4 = {parantezli}");

        Konsol.Bilgi("Kural: % operatörü tek/çift, bölünebilme ve sıra (round-robin) için kullanılır.");
        Konsol.Uyari("Sık hata: 5 / 2'nin 2.5 olduğunu sanmak. int/int = int.");
    }
}
