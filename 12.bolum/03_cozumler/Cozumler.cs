using Egitim.Ortak;

namespace Bolum12.Cozumler;

internal static class Cozumler
{
    public static void Cozum1()
    {
        Konsol.Baslik("Çözüm 1 - Nokta struct");

        var a = new Nokta(0, 0);
        var b = new Nokta(3, 4);

        Console.WriteLine($"{a} → {b} uzaklık: {a.Uzaklik(b)}");
        Console.WriteLine($"b == new Nokta(3,4) ? {b == new Nokta(3, 4)}");

        Konsol.Bilgi("readonly struct: alanlar sadece yapıcıda atanır; kopya üzerinde değişiklik yapılamaz.");
        Konsol.Uyari("== operatörünü yazmasaydık derleyici struct'ları alan alan karşılaştırmaz, hata verirdi.");
    }

    public static void Cozum2()
    {
        Konsol.Baslik("Çözüm 2 - Kopyalama");

        var s1 = new KutuStruct { Deger = 10 };
        var s2 = s1;
        s2.Deger = 99;
        Console.WriteLine($"struct: s1={s1.Deger}, s2={s2.Deger} → kopya");

        var c1 = new KutuClass { Deger = 10 };
        var c2 = c1;
        c2.Deger = 99;
        Console.WriteLine($"class : c1={c1.Deger}, c2={c2.Deger} → aynı nesne");

        Konsol.Bilgi("struct ataması veriyi kopyalar; class ataması referansı kopyalar.");
    }

    public static void Cozum3()
    {
        Konsol.Baslik("Çözüm 3 - Mevsim enum");

        foreach (Mevsim m in Enum.GetValues<Mevsim>())
            Console.WriteLine($"{m,-10} ortalama {Ortalama(m),5} °C  {Aciklama(m)}");

        Console.WriteLine();
        // TryParse: kullanıcı girdisi asla güvenilmez
        string[] girdiler = { "yaz", "KIŞ", "sonbahar", "mevsim" };
        foreach (string g in girdiler)
        {
            if (Enum.TryParse(g, ignoreCase: true, out Mevsim m) && Enum.IsDefined(m))
                Console.WriteLine($"'{g}' → {m} ({Ortalama(m)} °C)");
            else
                Console.WriteLine($"'{g}' → geçersiz mevsim");
        }

        Konsol.Uyari("TryParse sayıyı da kabul eder ('3' → Kis). Bu yüzden IsDefined ile doğrulamak gerekir.");
    }

    public static void Cozum4()
    {
        Konsol.Baslik("Çözüm 4 - Flags izinler");

        Izinler izin = Izinler.Oku | Izinler.Yaz;
        Console.WriteLine($"başlangıç: {izin} ({(int)izin})");
        Console.WriteLine($"Sil var mı? {izin.HasFlag(Izinler.Sil)}");

        izin |= Izinler.Sil;
        Console.WriteLine($"Sil eklendi: {izin}");
        izin &= ~Izinler.Yaz;
        Console.WriteLine($"Yaz çıkarıldı: {izin}");

        Console.WriteLine("\nSeçili izinler:");
        foreach (Izinler i in Enum.GetValues<Izinler>())
            if (i != Izinler.Yok && izin.HasFlag(i))
                Console.WriteLine($"  • {i}");

        Konsol.Bilgi("Flags değerleri 1,2,4,8 olmalı; toplamları her zaman tek bir kombinasyona karşılık gelir.");
    }

    private static int Ortalama(Mevsim m) => m switch
    {
        Mevsim.Ilkbahar => 15,
        Mevsim.Yaz => 28,
        Mevsim.Sonbahar => 17,
        Mevsim.Kis => 4,
        _ => throw new ArgumentOutOfRangeException(nameof(m))
    };

    private static string Aciklama(Mevsim m) => m switch
    {
        Mevsim.Ilkbahar => "çiçekler açar",
        Mevsim.Yaz => "deniz mevsimi",
        Mevsim.Sonbahar => "yapraklar dökülür",
        Mevsim.Kis => "kar yağar",
        _ => "-"
    };
}

internal readonly struct Nokta
{
    public Nokta(double x, double y) { X = x; Y = y; }
    public double X { get; }
    public double Y { get; }

    public double Uzaklik(Nokta d) => Math.Sqrt(Math.Pow(X - d.X, 2) + Math.Pow(Y - d.Y, 2));

    public override string ToString() => $"({X}, {Y})";
    public override bool Equals(object obj) => obj is Nokta n && n.X == X && n.Y == Y;
    public override int GetHashCode() => HashCode.Combine(X, Y);
    public static bool operator ==(Nokta a, Nokta b) => a.Equals(b);
    public static bool operator !=(Nokta a, Nokta b) => !a.Equals(b);
}

internal struct KutuStruct { public int Deger; }
internal class KutuClass { public int Deger; }

internal enum Mevsim { Ilkbahar, Yaz, Sonbahar, Kis }

[Flags]
internal enum Izinler { Yok = 0, Oku = 1, Yaz = 2, Sil = 4, Paylas = 8 }
