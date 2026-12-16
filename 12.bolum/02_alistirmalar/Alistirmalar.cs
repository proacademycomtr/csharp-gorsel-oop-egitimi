using Egitim.Ortak;

namespace Bolum12.Alistirmalar;

internal static class Alistirmalar
{
    /// <summary>GÖREV 1 — `Nokta` readonly struct.
    /// • X, Y (double), yapıcı, ToString.
    /// • Uzaklik(Nokta diger) metodu (Pisagor).
    /// • İki nokta aynıysa true dönen Equals + == operatörü.
    /// Test: (0,0) ile (3,4) → 5.</summary>
    public static void Gorev1()
    {
        Konsol.Baslik("Görev 1 - Nokta struct");
        Console.WriteLine("[Görev 1 henüz tamamlanmadı]");
    }

    /// <summary>GÖREV 2 — Kopyalama deneyi.
    /// • Bir struct ve bir class yazın (tek alan: int Deger).
    /// • İkisinden de kopya alın, kopyanın alanını değiştirin.
    /// • Hangisi orijinali değiştirdi? Yorum satırıyla açıklayın.</summary>
    public static void Gorev2()
    {
        Konsol.Baslik("Görev 2 - Kopyalama");
        Console.WriteLine("[Görev 2 henüz tamamlanmadı]");
    }

    /// <summary>GÖREV 3 — `Mevsim` enum'u.
    /// • İlkbahar, Yaz, Sonbahar, Kis.
    /// • Mevsim → ortalama sıcaklık (switch expression).
    /// • Kullanıcıdan metin alıp Enum.TryParse ile çevirin; geçersizse uyarın.
    /// • Enum.IsDefined ile sayıdan gelen değeri doğrulayın.</summary>
    public static void Gorev3()
    {
        Konsol.Baslik("Görev 3 - Mevsim enum");
        Console.WriteLine("[Görev 3 henüz tamamlanmadı]");
    }

    /// <summary>GÖREV 4 — [Flags] izinler.
    /// • [Flags] enum Izinler { Yok=0, Oku=1, Yaz=2, Sil=4, Paylas=8 }
    /// • "Oku | Yaz" birleşimi oluşturun, HasFlag ile kontrol edin.
    /// • Sil iznini ekleyip çıkarın; sonucu yazdırın.</summary>
    public static void Gorev4()
    {
        Konsol.Baslik("Görev 4 - Flags izinler");
        Console.WriteLine("[Görev 4 henüz tamamlanmadı]");
    }
}
