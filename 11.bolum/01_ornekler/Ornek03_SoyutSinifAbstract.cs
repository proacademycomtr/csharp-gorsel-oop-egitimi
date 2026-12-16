using Egitim.Ortak;

namespace Bolum11.Ornekler;

/// <summary>
/// SOYUT SINIF (ABSTRACT)
/// ======================
/// abstract class  : doğrudan `new` ile oluşturulamaz; sadece miras alınır.
/// abstract üye    : gövdesi yoktur, alt sınıf yazmak ZORUNDADIR.
///
/// Neden? "Sekil" diye bir şeyin alanı yoktur; ama tüm şekillerin alanı vardır.
/// Ortak sözleşmeyi taban sınıfta tutar, hesabı alt sınıfa bırakırız.
/// </summary>
internal static class Ornek03_SoyutSinifAbstract
{
    public static void Calistir()
    {
        Konsol.Baslik("Soyut sınıf");

        // Sekil s = new Sekil("x");   // ← DERLEME HATASI: soyut sınıf new'lenemez

        Sekil[] sekiller =
        {
            new Daire(3),
            new Dikdortgen(4, 6),
            new Ucgen(3, 4, 5)
        };

        foreach (Sekil s in sekiller)
            Console.WriteLine(s.Tanit());

        Console.WriteLine($"Toplam alan: {sekiller.Sum(s => s.Alan()):N2}");

        Console.WriteLine();
        Konsol.Bilgi("abstract Alan() gövdesizdir; her alt sınıf kendi formülünü yazmak zorunda kaldı.");
        Konsol.Bilgi("Tanit() virtual: ortak metin üretir, isteyen alt sınıf ekleyebilir (Ucgen gibi).");
        Konsol.Uyari("Sık hata: abstract metoda gövde yazmak → CS0500. Gövde istiyorsanız 'virtual' kullanın.");
    }
}

internal abstract class Sekil
{
    protected Sekil(string ad) => Ad = ad;
    public string Ad { get; }

    public abstract double Alan();          // gövde yok → zorunlu

    public virtual string Tanit() => $"{Ad,-10} alan = {Alan(),8:N2}";
}

internal class Daire : Sekil
{
    private readonly double _r;
    public Daire(double r) : base("Daire") => _r = r;
    public double YariCap => _r;
    public override double Alan() => Math.PI * _r * _r;
}

internal class Dikdortgen : Sekil
{
    private readonly double _en, _boy;
    public Dikdortgen(double en, double boy) : base("Dikdörtgen")
    {
        _en = en;
        _boy = boy;
    }
    public override double Alan() => _en * _boy;
}

internal class Ucgen : Sekil
{
    private readonly double _a, _b, _c;
    public Ucgen(double a, double b, double c) : base("Üçgen")
    {
        _a = a; _b = b; _c = c;
    }

    // Heron formülü: yarı çevre üzerinden alan
    public override double Alan()
    {
        double s = (_a + _b + _c) / 2;
        return Math.Sqrt(s * (s - _a) * (s - _b) * (s - _c));
    }

    public override string Tanit() => base.Tanit() + " (Heron)";
}
