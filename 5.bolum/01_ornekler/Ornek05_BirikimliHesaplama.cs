using Egitim.Ortak;

namespace Bolum05.Ornekler;

/// <summary>
/// BİRİKİMLİ HESAPLAMA
/// ===================
/// Döngüden önce bir "biriktirici" tanımlarız (toplam = 0, carpim = 1),
/// her turda güncelleriz, döngü bitince sonucu kullanırız.
/// Bu kalıp; ortalama, faktöriyel, fibonacci, sayma işlemlerinin temelidir.
/// </summary>
internal static class Ornek05_BirikimliHesaplama
{
    public static void Calistir()
    {
        Konsol.Baslik("Birikimli hesaplama");

        // 1) n sayının ortalaması
        int adet = Konsol.SayiOku("Kaç sayı gireceksiniz", 3, 1, 100);
        double toplam = 0;

        for (int i = 1; i <= adet; i++)
        {
            toplam += Konsol.OndalikOku($"{i}. sayı", i * 10);
        }
        Console.WriteLine($"Ortalama = {toplam / adet:0.00}");

        // 2) Faktöriyel: 5! = 5*4*3*2*1 = 120
        // int 13!'te taşar; bu yüzden long kullanıyoruz.
        int n = Konsol.SayiOku("Faktöriyel için n (0-20)", 5, 0, 20);
        long faktoriyel = 1;
        for (int i = 2; i <= n; i++)
        {
            faktoriyel *= i;
        }
        Console.WriteLine($"{n}! = {faktoriyel}");

        // 3) Fibonacci: ilk n terim (0, 1, 1, 2, 3, 5, 8...)
        int terim = Konsol.SayiOku("Kaç fibonacci terimi", 8, 1, 40);
        long a = 0, b = 1;
        Console.Write("Fibonacci: ");
        for (int i = 0; i < terim; i++)
        {
            Console.Write(a + " ");
            long gecici = a + b;
            a = b;
            b = gecici;
        }
        Console.WriteLine();

        Console.WriteLine();
        Konsol.Bilgi("Kalıp: biriktiriciyi döngüden ÖNCE tanımla, döngü içinde güncelle, sonra kullan.");
        Konsol.Uyari("Sık hata: faktöriyelde int kullanmak. 13! ~ 6.2 milyar > int.MaxValue (2.1 milyar).");
    }
}
