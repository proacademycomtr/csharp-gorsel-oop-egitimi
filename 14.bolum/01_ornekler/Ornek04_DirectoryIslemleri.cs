using Egitim.Ortak;

namespace Bolum14.Ornekler;

/// <summary>
/// DIRECTORY VE PATH
/// =================
/// Directory.CreateDirectory : yoksa oluşturur (varsa hata vermez).
/// Directory.Exists         : klasör var mı?
/// Directory.GetFiles       : dosyaları listeler ("*.txt" deseni destekler).
/// Directory.GetDirectories : alt klasörler.
/// Directory.Move / Delete  : taşı / sil (Delete(true) alt içerikle siler).
/// Path.Combine             : yolu platforma uygun birleştirir.
/// </summary>
internal static class Ornek04_DirectoryIslemleri
{
    public static void Calistir()
    {
        Konsol.Baslik("Directory işlemleri");

        string kok = Path.Combine(Path.GetTempPath(), "csharp-egitim", "klasor-ornegi");
        string alt = Path.Combine(kok, "arsiv");

        // 1) Oluştur
        Directory.CreateDirectory(kok);
        Directory.CreateDirectory(alt);
        Console.WriteLine($"Klasör hazır: {kok}");
        Console.WriteLine($"Var mı? {Directory.Exists(kok)}");

        // 2) Dosyalar oluştur
        File.WriteAllText(Path.Combine(kok, "a.txt"), "A");
        File.WriteAllText(Path.Combine(kok, "b.txt"), "B");
        File.WriteAllText(Path.Combine(kok, "c.log"), "C");
        File.WriteAllText(Path.Combine(alt, "eski.txt"), "eski");

        // 3) Listele
        Console.WriteLine("\nTüm dosyalar:");
        foreach (string dosya in Directory.GetFiles(kok))
            Console.WriteLine($"  {Path.GetFileName(dosya)}");

        Console.WriteLine("\nSadece *.txt:");
        foreach (string dosya in Directory.GetFiles(kok, "*.txt"))
            Console.WriteLine($"  {Path.GetFileName(dosya)}");

        Console.WriteLine("\nAlt klasörler:");
        foreach (string d in Directory.GetDirectories(kok))
            Console.WriteLine($"  {Path.GetFileName(d)}");

        // 4) Bilgi
        var bilgi = new DirectoryInfo(kok);
        Console.WriteLine($"\nOluşturma: {bilgi.CreationTime:dd.MM.yyyy HH:mm}");
        Console.WriteLine($"Dosya sayısı: {bilgi.GetFiles().Length}");

        // 5) Taşı ve sil
        string hedef = Path.Combine(alt, "b.txt");
        File.Move(Path.Combine(kok, "b.txt"), hedef, overwrite: true);
        Console.WriteLine($"\nb.txt arşive taşındı: {File.Exists(hedef)}");

        // 6) Temizlik: alt klasörü içeriğiyle sil
        Directory.Delete(alt, recursive: true);
        Console.WriteLine($"arsiv silindi: {!Directory.Exists(alt)}");

        Console.WriteLine();
        Konsol.Bilgi("Path.Combine kullanın: 'C:\\a\\' + 'b' elle birleştirmek platforma göre bozulur.");
        Konsol.Uyari("Directory.Delete(yol) içi doluysa hata verir; recursive: true bilinçli kullanılmalı.");
        Konsol.Bilgi("GetFiles sadece o klasörü tarar; alt klasörler için SearchOption.AllDirectories.");
    }
}
