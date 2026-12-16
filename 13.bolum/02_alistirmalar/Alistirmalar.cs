using Egitim.Ortak;

namespace Bolum13.Alistirmalar;

internal static class Alistirmalar
{
    /// <summary>GÖREV 1 — Güvenli bölme.
    /// • Kullanıcıdan iki sayı alın (int.TryParse).
    /// • Bölen 0 ise DivideByZeroException'ı catch ile yakalayıp mesaj verin.
    /// • Sonucu yazdırın. Program hiçbir girdide çökmemeli.</summary>
    public static void Gorev1()
    {
        Konsol.Baslik("Görev 1 - Güvenli bölme");
        Console.WriteLine("[Görev 1 henüz tamamlanmadı]");
    }

    /// <summary>GÖREV 2 — Yaş doğrulama.
    /// • `YasDogrula(string, out int, out string)` TryX deseni yazın.
    /// • Sayı değilse, negatifse veya 120'den büyükse false + anlamlı mesaj.
    /// • 4 farklı girdiyle test edin ("25", "-3", "abc", "150").</summary>
    public static void Gorev2()
    {
        Konsol.Baslik("Görev 2 - Yaş doğrulama");
        Console.WriteLine("[Görev 2 henüz tamamlanmadı]");
    }

    /// <summary>GÖREV 3 — Özel istisna.
    /// • `StokYokException : Exception` yazın; `UrunAdi` ve `KalanStok` özellikleri olsun.
    /// • `Magaza.Sat(urun, adet)` stoğu azaltsın; yetersizse bu istisnayı fırlatsın.
    /// • Çağıran tarafta yakalayıp ürün adı ve kalan stoğu yazdırın.</summary>
    public static void Gorev3()
    {
        Konsol.Baslik("Görev 3 - Özel istisna");
        Console.WriteLine("[Görev 3 henüz tamamlanmadı]");
    }

    /// <summary>GÖREV 4 — finally ile kaynak.
    /// • Bir `Sayac` sınıfı: `Baslat()` ve `Bitir()` metotları konsola yazsın.
    /// • try içinde bilerek istisna fırlatın, catch'te yakalayın.
    /// • finally'de `Bitir()` çağırın; çıktının sırasını yorumlayın.</summary>
    public static void Gorev4()
    {
        Konsol.Baslik("Görev 4 - finally ile kaynak");
        Console.WriteLine("[Görev 4 henüz tamamlanmadı]");
    }
}
