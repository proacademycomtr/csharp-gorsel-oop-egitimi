using System.Text;
using Egitim.Ortak;

namespace Bolum14.Cozumler;

internal static class Cozumler
{
    private static string Dosya(string ad) =>
        Path.Combine(Path.GetTempPath(), "csharp-egitim", ad);

    private static void KlasoruHazirla()
    {
        string klasor = Path.GetDirectoryName(Dosya("x"));
        if (klasor != null) Directory.CreateDirectory(klasor);
    }

    public static void Cozum1()
    {
        Konsol.Baslik("Çözüm 1 - Not dosyası");
        KlasoruHazirla();

        string yol = Dosya("gorev1.txt");
        File.WriteAllText(yol, "Birinci\nİkinci\nÜçüncü\n", Encoding.UTF8);
        Console.WriteLine(File.ReadAllText(yol));

        File.AppendAllText(yol, "Dördüncü\n", Encoding.UTF8);
        Console.WriteLine($"Satır sayısı: {File.ReadAllLines(yol).Length}");

        Konsol.Bilgi("WriteAllText üzerine yazar, AppendAllText ekler. İkisini karıştırmamak önemli.");
    }

    public static void Cozum2()
    {
        Konsol.Baslik("Çözüm 2 - Öğrenci listesi");
        KlasoruHazirla();

        string yol = Dosya("gorev2.txt");

        using (var yazici = new StreamWriter(yol, false, Encoding.UTF8))
        {
            yazici.WriteLine("Ayşe;85");
            yazici.WriteLine("Mehmet;42");
            yazici.WriteLine("Zeynep;91");
            yazici.WriteLine("Ali;50");
        }

        using var okuyucu = new StreamReader(yol, Encoding.UTF8);
        string satir;
        while ((satir = okuyucu.ReadLine()) != null)
        {
            string[] p = satir.Split(';');
            int not = int.Parse(p[1]);
            string isaret = not > 50 ? "geçti" : "kaldı";
            Console.WriteLine($"  {p[0],-8} {not,3} → {isaret}");
        }

        Konsol.Bilgi("StreamReader, dosya bitince ReadLine null döner; while döngüsünün koşulu budur.");
        Konsol.Uyari("Not '50' olduğunda 'geçti' olması için > yerine >= kullanılmalıydı; sınır değerlerini test edin.");
    }

    public static void Cozum3()
    {
        Konsol.Baslik("Çözüm 3 - Klasör raporu");

        string klasor = Path.Combine(Path.GetTempPath(), "csharp-egitim", "rapor");
        Directory.CreateDirectory(klasor);

        File.WriteAllText(Path.Combine(klasor, "a.txt"), "merhaba");
        File.WriteAllText(Path.Combine(klasor, "b.txt"), "dünya!");
        File.WriteAllText(Path.Combine(klasor, "c.log"), new string('x', 100));

        foreach (string dosya in Directory.GetFiles(klasor))
        {
            var bilgi = new FileInfo(dosya);
            Console.WriteLine($"  {bilgi.Name,-10} {bilgi.Length,5} bayt");
        }

        Directory.Delete(klasor, recursive: true);
        Console.WriteLine($"Klasör silindi: {!Directory.Exists(klasor)}");

        Konsol.Bilgi("FileInfo.Length bayt cinsindendir; metin uzunluğu (karakter) değildir.");
    }

    public static void Cozum4()
    {
        Konsol.Baslik("Çözüm 4 - Güvenli okuma");

        string yol = Dosya("olmayan-dosya.txt");

        if (!File.Exists(yol))
            Console.WriteLine("File.Exists: dosya yok, okumaya hiç girmiyoruz.");

        try
        {
            Console.WriteLine(File.ReadAllText(yol));
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("catch: dosya bulunamadı (FileNotFoundException)");
        }
        catch (DirectoryNotFoundException)
        {
            Console.WriteLine("catch: klasör bulunamadı");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"catch: dosya kilitli veya erişilemez → {ex.Message}");
        }

        Console.WriteLine("Program çökmedi.");

        Konsol.Bilgi("Exists hızlı bir ön kontrol; ama asıl güvence catch. İkisi birlikte kullanılır.");
        Konsol.Uyari("Sık hata: sadece Exists'e güvenmek. Arada dosya silinebilir veya kilitlenebilir.");
    }
}
