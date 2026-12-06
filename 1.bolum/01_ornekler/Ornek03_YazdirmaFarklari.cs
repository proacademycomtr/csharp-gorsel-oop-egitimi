using Egitim.Ortak;

namespace Bolum01.Ornekler;

/// <summary>
/// YAZDIRMA DETAYLARI
/// ==================
/// Kaçış karakterleri, metnin içine "görünmez" komutlar koymamızı sağlar:
///   \n → yeni satır        \t → sekme (tab)
///   \" → çift tırnak       \\ → ters bölü
/// @"..." ise "verbatim" metindir: kaçış karakterleri çalışmaz, yol yazmak için idealdir.
/// </summary>
internal static class Ornek03_YazdirmaFarklari
{
    public static void Calistir()
    {
        Konsol.Baslik("Kaçış karakterleri");

        Console.WriteLine("Birinci satır\nİkinci satır");
        Console.WriteLine("Ad:\tAyşe\t\tYaş:\t12");
        Console.WriteLine("Öğretmen \"çok iyi\" dedi.");
        Console.WriteLine("Dosya yolu: C:\\dersler\\csharp");

        // Verbatim string: ters bölüyü iki kez yazmaya gerek yok.
        string yol = @"C:\dersler\csharp\ornek.txt";
        Console.WriteLine("Verbatim: " + yol);

        // Küçük bir "çerçeve" çizimi: Write ve WriteLine birlikte kullanımı.
        Console.WriteLine();
        Console.WriteLine("  +--------------------------+");
        Console.Write("  | ");
        Console.Write("C# öğreniyorum");
        Console.WriteLine("            |");
        Console.WriteLine("  +--------------------------+");

        // Ekranı temizlemek (bazı terminallerde desteklenmez, hata verirse yok sayılır).
        Konsol.Bilgi("İpucu: \\n yerine Console.WriteLine() çağırmak daha okunur olur. İkisi de doğru.");
    }
}
