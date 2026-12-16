using System.Text;
using Egitim.Ortak;

namespace Bolum14.Ornekler;

/// <summary>
/// FILE — HIZLI METİN İŞLEMLERİ
/// ===========================
/// File.WriteAllText   : dosyayı oluşturur/üzerine yazar.
/// File.AppendAllText  : varsa sonuna ekler, yoksa oluşturur.
/// File.ReadAllText    : tüm metni tek string olarak okur (küçük dosyalar).
/// File.Exists         : var mı? (yol doğru mu kontrolü)
///
/// Tüm örnekler geçici klasörde çalışır: Path.GetTempPath()
/// </summary>
internal static class Ornek01_FileIleOkumaYazma
{
    public static void Calistir()
    {
        Konsol.Baslik("File ile okuma/yazma");

        string klasor = Yardimci.Klasor();
        string yol = Path.Combine(klasor, "notlar.txt");

        Console.WriteLine($"Klasör: {klasor}");
        Console.WriteLine($"Dosya : {yol}");

        // 1) Yaz (varsa üzerine)
        File.WriteAllText(yol, "Birinci satır\nİkinci satır\n", Encoding.UTF8);
        Console.WriteLine($"\nYazıldı. Boyut: {new FileInfo(yol).Length} bayt");

        // 2) Ekle
        File.AppendAllText(yol, "Üçüncü satır\n", Encoding.UTF8);

        // 3) Oku
        Console.WriteLine("\n--- dosya içeriği ---");
        Console.Write(File.ReadAllText(yol, Encoding.UTF8));

        // 4) Var mı?
        Console.WriteLine($"\nFile.Exists: {File.Exists(yol)}");
        Console.WriteLine($"Olmayan dosya: {File.Exists(Path.Combine(klasor, "yok.txt"))}");

        // 5) Satır sayısı
        int satirSayisi = File.ReadAllLines(yol).Length;
        Console.WriteLine($"Satır sayısı: {satirSayisi}");

        // 6) Kopyala / taşı / sil
        string kopya = Path.Combine(klasor, "notlar-kopya.txt");
        File.Copy(yol, kopya, overwrite: true);
        Console.WriteLine($"Kopyalandı: {Path.GetFileName(kopya)}");

        File.Delete(kopya);
        Console.WriteLine($"Kopya silindi, ana dosya duruyor: {File.Exists(yol)}");

        Console.WriteLine();
        Konsol.Bilgi("Küçük dosyalarda File.* en kısa yoldur; arka planda dosyayı açıp kapatır.");
        Konsol.Uyari("Sık hata: File.Exists'e güvenip try/catch'i tamamen bırakmak. Dosya arada silinebilir.");
        Konsol.Bilgi("Encoding.UTF8: Türkçe karakterlerin bozulmaması için kodlamayı belirtin.");
    }
}

/// <summary>Tüm örneklerin ortak geçici klasörü.</summary>
internal static class Yardimci
{
    public static string Klasor()
    {
        string klasor = Path.Combine(Path.GetTempPath(), "csharp-egitim");
        Directory.CreateDirectory(klasor);
        return klasor;
    }

    public static string Dosya(string ad) => Path.Combine(Klasor(), ad);
}
