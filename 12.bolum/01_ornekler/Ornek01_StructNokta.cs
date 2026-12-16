using Egitim.Ortak;

namespace Bolum12.Ornekler;

/// <summary>
/// STRUCT (YAPI)
/// =============
/// struct bir DEĞER tipidir: atandığında kopyalanır, null olamaz.
/// Küçük ve kısa ömürlü veriler için idealdir: Nokta, Renk, Para, Aralik...
///
/// readonly struct: oluşturulduktan sonra alanları değişmez (immutable).
/// Değişmezlik, kopyalama tuzağını ve yan etkileri azaltır.
/// </summary>
internal static class Ornek01_StructNokta
{
    public static void Calistir()
    {
        Konsol.Baslik("struct: Nokta");

        var a = new Nokta(0, 0);
        var b = new Nokta(3, 4);

        Console.WriteLine($"a = {a}, b = {b}");
        Console.WriteLine($"a-b uzaklığı: {a.Uzaklik(b):N2}");

        // Kopyalama: b2, b'nin kopyası
        Nokta b2 = b;
        Console.WriteLine($"b2 = {b2} (b'den kopyalandı)");

        // Nokta struct olduğu için == varsayılan olarak yoktur; kendi yazdık.
        Console.WriteLine($"b == b2 ? {b == b2}");
        Console.WriteLine($"a == b  ? {a == b}");

        // Varsayılan değer: tüm alanlar 0 (class'ta null olurdu)
        Nokta sifir = default;
        Console.WriteLine($"default(Nokta) = {sifir}");

        // Kopya üzerinde değişiklik orijinali etkilemez
        Nokta c = a;
        c = c.Tasi(10, 10);
        Console.WriteLine($"a = {a}, c = {c}  ← a değişmedi");

        Console.WriteLine();
        Konsol.Bilgi("struct kopyalanır: c'yi değiştirmek a'yı değiştirmez. class olsaydı ikisi aynı nesne olurdu.");
        Konsol.Uyari("Sık hata: struct'ı metoda gönderip 'değişti' sanmak. Metot kopyayla çalışır; ref gerekir.");
    }
}

/// <summary>2B düzlemde bir nokta. Değişmez (immutable) ve küçük.</summary>
internal readonly struct Nokta
{
    public Nokta(double x, double y)
    {
        X = x;
        Y = y;
    }

    public double X { get; }
    public double Y { get; }

    public double Uzaklik(Nokta diger) =>
        Math.Sqrt(Math.Pow(X - diger.X, 2) + Math.Pow(Y - diger.Y, 2));

    /// <summary>Yeni bir nokta döndürür (kendini değiştirmez).</summary>
    public Nokta Tasi(double dx, double dy) => new Nokta(X + dx, Y + dy);

    public override string ToString() => $"({X}, {Y})";

    // Değer eşitliği: iki nokta aynı koordinattaysa eşittir.
    public override bool Equals(object obj) => obj is Nokta n && n.X == X && n.Y == Y;
    public override int GetHashCode() => HashCode.Combine(X, Y);

    public static bool operator ==(Nokta a, Nokta b) => a.Equals(b);
    public static bool operator !=(Nokta a, Nokta b) => !a.Equals(b);
}
