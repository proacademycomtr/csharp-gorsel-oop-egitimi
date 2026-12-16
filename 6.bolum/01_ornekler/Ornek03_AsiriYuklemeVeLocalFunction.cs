using Egitim.Ortak;

namespace Bolum06.Ornekler;

/// <summary>
/// AŞIRI YÜKLEME (OVERLOAD) VE LOCAL FUNCTION
/// ==========================================
/// Aşırı yükleme: aynı isim, FARKLI parametre listesi. Derleyici hangisini çağıracağını
/// parametrelere bakarak seçer. Aynı işi farklı tiplerle yapmak istediğinizde kullanışlıdır.
///
/// Local function: bir metodun içinde tanımlanan küçük yardımcı metot.
/// Dışarıdan görünmez; sadece o metoda hizmet eder.
/// </summary>
internal static class Ornek03_AsiriYuklemeVeLocalFunction
{
    public static void Calistir()
    {
        Konsol.Baslik("Aşırı yükleme");

        Console.WriteLine($"Alan(5)        = {Alan(5)}        ← kare (int)");
        Console.WriteLine($"Alan(5, 3)     = {Alan(5, 3)}     ← dikdörtgen (int,int)");
        Console.WriteLine($"Alan(2.5)      = {Alan(2.5):0.00}   ← daire (double)");

        // Local function örneği: sadece bu metot içinde kullanılan yardımcı
        int Ortalama(int[] sayilar)
        {
            if (sayilar.Length == 0) return 0;

            int toplam = 0;
            foreach (int s in sayilar) toplam += s;
            return toplam / sayilar.Length;
        }

        int[] notlar = { 70, 80, 90, 60 };
        Console.WriteLine($"Not ortalaması: {Ortalama(notlar)}");

        Console.WriteLine();
        Konsol.Bilgi("Overload seçimi derleme anında yapılır; çalışma anında 'hangi metot?' maliyeti yoktur.");
        Konsol.Uyari("Sık hata: Alan(int) ve Alan(int,int) yerine iki kez Alan(int,int) yazmak → CS0111.");
    }

    // Aynı isim, üç farklı imza:
    private static int Alan(int kenar) => kenar * kenar;                 // kare
    private static int Alan(int en, int boy) => en * boy;                 // dikdörtgen
    private static double Alan(double yariCap) => 3.14 * yariCap * yariCap; // daire
}
