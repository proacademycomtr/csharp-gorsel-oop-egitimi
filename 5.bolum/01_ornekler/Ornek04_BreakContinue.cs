using Egitim.Ortak;

namespace Bolum05.Ornekler;

/// <summary>
/// BREAK ve CONTINUE
/// =================
/// break    : döngüden tamamen çıkar.
/// continue : o turu atlar, sonraki tura geçer (döngü devam eder).
///
/// İkisi de "kodun okunurluğunu" artırmak için kullanılır; aşırı kullanım karmaşa yaratır.
/// </summary>
internal static class Ornek04_BreakContinue
{
    public static void Calistir()
    {
        Konsol.Baslik("break ve continue");

        // 1) Asal sayı kontrolü: bölen bulunursa döngüden çık (break)
        int sayi = Konsol.SayiOku("Asal mı kontrol edilsin", 29, 2, 100000);

        bool asal = true;
        for (int i = 2; i <= Math.Sqrt(sayi); i++)
        {
            if (sayi % i == 0)
            {
                asal = false;
                Console.WriteLine($"  {i} ile bölünüyor → asal değil");
                break;                 // başka bölen aramaya gerek yok
            }
        }
        Console.WriteLine($"{sayi} asal mı? {asal}");

        // 2) continue: 3'ün katlarını atla
        Console.Write("3'ün katları hariç 1-15: ");
        for (int i = 1; i <= 15; i++)
        {
            if (i % 3 == 0) continue;   // bu turu atla
            Console.Write(i + " ");
        }
        Console.WriteLine();

        // 3) İlk 5 çift sayıyı bul (sayaç + break)
        Console.Write("İlk 5 çift sayı: ");
        int bulunan = 0;
        for (int i = 1; ; i++)          // koşul yok → break ile çıkacağız
        {
            if (i % 2 != 0) continue;
            Console.Write(i + " ");
            bulunan++;
            if (bulunan == 5) break;
        }
        Console.WriteLine();

        Console.WriteLine();
        Konsol.Bilgi("Asal kontrolünde Math.Sqrt: 36'yı 6'dan büyük bölen aranmaz → gereksiz tur yok.");
        Konsol.Uyari("Sık hata: break'i iç döngüde kullanıp dış döngünün de biteceğini sanmak. break yalnızca en içteki döngüyü bitirir.");
    }
}
