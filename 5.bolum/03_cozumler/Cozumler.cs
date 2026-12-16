using Egitim.Ortak;

namespace Bolum05.Cozumler;

internal static class Cozumler
{
    public static void Cozum1()
    {
        Konsol.Baslik("Çözüm 1");

        // (a) if ile kontrol
        int toplam1 = 0;
        for (int i = 1; i <= 100; i++)
        {
            if (i % 2 == 0) toplam1 += i;
        }

        // (b) adım kullanarak: daha az tur, daha az kontrol
        int toplam2 = 0;
        for (int i = 2; i <= 100; i += 2)
        {
            toplam2 += i;
        }

        Console.WriteLine($"(a) if ile: {toplam1}");
        Console.WriteLine($"(b) adımla: {toplam2}");
        Console.WriteLine("Matematik kontrolü: 2+4+...+100 = 2*(1+...+50) = 2*1275 = 2550");

        // NEDEN (b) daha iyi? 100 tur yerine 50 tur döner; gereksiz kontrol yok.
    }

    public static void Cozum2()
    {
        Konsol.Baslik("Çözüm 2");

        int n = Konsol.SayiOku("n", 5, 0, 20);

        long faktoriyel = 1;           // ÇARPMA biriktiricisi 1 ile başlar (0 olsa hep 0 kalırdı!)
        for (int i = 2; i <= n; i++)
        {
            faktoriyel *= i;
        }

        Console.WriteLine($"{n}! = {faktoriyel}");

        // NEDEN long? 13! = 6.227.020.800 > int.MaxValue (2.147.483.647).
        // 21! ise long'u da taşır → o noktada BigInteger gerekir.
    }

    public static void Cozum3()
    {
        Konsol.Baslik("Çözüm 3");

        int n = Konsol.SayiOku("Satır sayısı", 4, 1, 15);

        for (int i = 1; i <= n; i++)
        {
            // 1) boşluklar: satır arttıkça azalır
            for (int b = 1; b <= n - i; b++)
                Console.Write(" ");

            // 2) yıldızlar: 1, 3, 5, 7... → 2*i - 1
            for (int y = 1; y <= 2 * i - 1; y++)
                Console.Write("*");

            // 3) satır sonu: dış döngüde
            Console.WriteLine();
        }

        // NEDEN 2*i - 1? Her satırda 2 yıldız artıyor; tek sayılar dizisi: 1,3,5...
    }

    public static void Cozum4()
    {
        Konsol.Baslik("Çözüm 4");

        // Sabit tohum (seed) verirsek oyun her çalıştırmada aynı sayıyı tutar.
        // Öğrenirken test etmek için harika; gerçek oyunda seed vermeyin.
        Random rnd = new Random(42);
        int hedef = rnd.Next(1, 101);      // 1-100 (üst sınır hariç!)

        int deneme = 0;
        int tahmin;

        do
        {
            tahmin = Konsol.SayiOku("Tahmininiz (1-100)", 50, 1, 100);
            deneme++;

            if (tahmin < hedef)
                Console.WriteLine("  Daha BÜYÜK bir sayı söyleyin.");
            else if (tahmin > hedef)
                Console.WriteLine("  Daha KÜÇÜK bir sayı söyleyin.");
            else
                Console.WriteLine($"  Bildiniz! {deneme} denemede.");

        } while (tahmin != hedef);

        // NEDEN do-while? Kullanıcı en az bir kez tahmin etmeli.
        // NEDEN rnd.Next(1, 101)? Üst sınır hariçtir; 101 yazmazsak 100 hiç gelmez.
    }
}
