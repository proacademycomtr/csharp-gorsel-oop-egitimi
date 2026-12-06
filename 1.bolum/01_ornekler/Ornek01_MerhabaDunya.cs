using Egitim.Ortak;

namespace Bolum01.Ornekler;

/// <summary>
/// EN KÜÇÜK C# PROGRAMI
/// ====================
/// Her C# konsol programında üç katman vardır:
///   1) using     : hazır kütüphaneleri çağırır (Console buradan gelir)
///   2) namespace : kodun adresidir, dosya adıyla karışmasın diye vardır
///   3) class     : kodun yaşadığı kap. Metotlar sınıfın içindedir.
///
/// Modern .NET projelerinde "top-level statements" sayesinde Main'i yazmadan da
/// çalışabiliriz (Program.cs örneği böyle). Ama öğrenirken açık hâlini görmek önemlidir.
/// </summary>
internal static class Ornek01_MerhabaDunya
{
    public static void Calistir()
    {
        Konsol.Baslik("Ekrana ilk yazımız");

        // Console.WriteLine: verilen metni yazar ve ALT SATIRA geçer.
        Console.WriteLine("Merhaba dünya!");
        Console.WriteLine("Ben C# öğreniyorum.");

        // Write ise alt satıra GEÇMEZ; sonraki yazı aynı satırdan devam eder.
        Console.Write("Bu satır bitmedi... ");
        Console.WriteLine("şimdi bitti.");

        // Konsol.Bilgi, Ortak/Konsol.cs içindeki renkli yardımcıdır.
        // Yeni başlayanlar için tek satırda göze çarpan not yazdırır.
        Konsol.Bilgi("Not: Program bittiğinde konsol penceresi kapanır; bu yüzden terminalden çalıştırıyoruz.");
    }
}
