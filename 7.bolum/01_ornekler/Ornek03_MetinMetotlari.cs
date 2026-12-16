using Egitim.Ortak;

namespace Bolum07.Ornekler;

/// <summary>
/// METİN METOTLARI
/// ===============
/// Hepsi YENİ bir string döndürür (orijinali değiştirmez).
/// Arama metotları (Contains, IndexOf, StartsWith) ise bool/int döndürür.
/// </summary>
internal static class Ornek03_MetinMetotlari
{
    public static void Calistir()
    {
        Konsol.Baslik("Metin metotları");

        string ham = "   Merhaba Dünya, C# dünyasına hoş geldin!   ";

        string temiz = ham.Trim();
        Console.WriteLine($"Trim     : '{temiz}'");
        Console.WriteLine($"ToUpper  : {temiz.ToUpper()}");
        Console.WriteLine($"ToLower  : {temiz.ToLower()}");
        Console.WriteLine($"Length   : {temiz.Length}");

        // Arama
        Console.WriteLine($"Contains(\"C#\")     : {temiz.Contains("C#")}");
        Console.WriteLine($"StartsWith(\"Mer\")  : {temiz.StartsWith("Mer")}");
        Console.WriteLine($"IndexOf(\"Dünya\")   : {temiz.IndexOf("Dünya")}");

        // Değiştirme
        Console.WriteLine($"Replace            : {temiz.Replace("Dünya", "C#")}");

        // Parçalama
        Console.WriteLine($"Substring(0,7)     : '{temiz.Substring(0, 7)}'");
        Console.WriteLine($"Substring(8)       : '{temiz.Substring(8)}'");

        // Güvenli parçalama: sınır kontrolü
        string kisa = "C#";
        string parca = kisa.Length > 1 ? kisa.Substring(0, 2) : kisa;
        Console.WriteLine($"Güvenli substring  : '{parca}'");

        // Split / Join
        string[] kelimeler = temiz.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        Console.WriteLine($"Kelime sayısı      : {kelimeler.Length}");
        Console.WriteLine($"İlk kelime         : {kelimeler[0]}");
        Console.WriteLine($"Join ile geri      : {string.Join(" | ", kelimeler)}");

        // Karakter işlemleri
        Console.WriteLine($"char.IsDigit('7')  : {char.IsDigit('7')}");
        Console.WriteLine($"char.IsLetter('A') : {char.IsLetter('A')}");

        Konsol.Bilgi("Split(' ') tek başına boş elemanlar üretir; RemoveEmptyEntries ile temizleyin.");
        Konsol.Uyari("Sık hata: Substring(5, 100) → ArgumentOutOfRangeException. Önce Length kontrol edin.");
    }
}
