namespace Bolum11.MiniProje;

/// <summary>
/// Tüm şekillerin ortak atası. "Sekil" diye bir nesne yoktur; sadece türleri vardır.
/// </summary>
internal abstract class Sekil
{
    protected Sekil(string ad) => Ad = ad;

    public string Ad { get; }

    public abstract double Alan();
    public abstract double Cevre();

    /// <summary>Alt sınıf isterse kendi metnini yazar; varsayılan ortak biçim.</summary>
    public virtual string Tanit() =>
        $"{Ad,-12} {Detay(),-12} alan {Alan(),8:N2}   çevre {Cevre(),8:N2}";

    /// <summary>Alt sınıf kendi ölçülerini kısa metin olarak verir.</summary>
    protected abstract string Detay();
}

internal class Daire : Sekil
{
    private readonly double _r;

    public Daire(double yaricap) : base("Daire")
    {
        if (yaricap <= 0) throw new ArgumentException("Yarıçap 0'dan büyük olmalı.");
        _r = yaricap;
    }

    public double Yaricap => _r;

    public override double Alan() => Math.PI * _r * _r;
    public override double Cevre() => 2 * Math.PI * _r;
    protected override string Detay() => $"r={_r}";
}

internal class Dikdortgen : Sekil
{
    private readonly double _en, _boy;

    public Dikdortgen(double en, double boy) : base("Dikdörtgen")
    {
        if (en <= 0 || boy <= 0) throw new ArgumentException("Kenarlar 0'dan büyük olmalı.");
        _en = en;
        _boy = boy;
    }

    public override double Alan() => _en * _boy;
    public override double Cevre() => 2 * (_en + _boy);
    protected override string Detay() => $"{_en}x{_boy}";
}

internal class Ucgen : Sekil
{
    private readonly double _a, _b, _c;

    public Ucgen(double a, double b, double c) : base("Üçgen")
    {
        if (a <= 0 || b <= 0 || c <= 0) throw new ArgumentException("Kenarlar 0'dan büyük olmalı.");
        if (a + b <= c || a + c <= b || b + c <= a)
            throw new ArgumentException("Bu kenarlarla üçgen oluşmaz (üçgen eşitsizliği).");
        _a = a; _b = b; _c = c;
    }

    // Heron formülü
    public override double Alan()
    {
        double s = Cevre() / 2;
        return Math.Sqrt(s * (s - _a) * (s - _b) * (s - _c));
    }

    public override double Cevre() => _a + _b + _c;
    protected override string Detay() => $"{_a}-{_b}-{_c}";
}
