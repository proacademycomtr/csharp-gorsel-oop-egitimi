using Egitim.Ortak;

namespace Bolum10.Ornekler;

/// <summary>
/// SINIF TASARIMI: DİKDÖRTGEN
/// ==========================
/// İyi bir sınıfın özellikleri:
///   • Tek sorumluluk: sadece dikdörtgenle ilgili işler
///   • Kendi kuralını korur (negatif kenar kabul etmez)
///   • Hesaplanan değerleri property olarak sunar (Alan, Cevre)
///   • Kendini metne çevirebilir (ToString)
///   • Kendi karesini/benzerini üretebilir (Kare fabrika metodu)
/// </summary>
internal static class Ornek05_SinifTasarimiDikdortgen
{
    public static void Calistir()
    {
        Konsol.Baslik("Dikdörtgen sınıfı");

        var d = new Dikdortgen(4, 6);
        Console.WriteLine(d.ToString());
        Console.WriteLine($"Alan: {d.Alan}, Çevre: {d.Cevre}");
        Console.WriteLine($"Kare mi? {d.KareMi}");

        // Kenar büyütme sınıfın kendi metodunda kurala uyar
        d.Buyut(2);
        Console.WriteLine($"2 kat büyütüldü: {d}");

        // Geçersiz değer reddedilir
        try
        {
            d.En = -3;
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Reddedildi: {ex.Message}");
        }

        // Fabrika metodu: kare üretmek için ayrı sınıf gerekmez
        var kare = Dikdortgen.Kare(5);
        Console.WriteLine($"Kare: {kare} → alan {kare.Alan}");

        // Değer eşitliği: iki nesne aynı değerleri taşıyor mu?
        var d2 = new Dikdortgen(4, 6);
        var d3 = new Dikdortgen(4, 6);
        Console.WriteLine($"d.Equals(d2) : {d.Equals(d2)}");
        Console.WriteLine($"d2.Equals(d3): {d2.Equals(d3)}  ← Equals override edildi");

        Console.WriteLine();
        Konsol.Bilgi("ToString ve Equals'i override etmek, sınıfınızı hata ayıklamada ve karşılaştırmada kullanışlı yapar.");
        Konsol.Uyari("Sık hata: nesneleri '==' ile karşılaştırmak → varsayılan olarak ADRES karşılaştırır, değer değil.");
    }
}

internal class Dikdortgen
{
    private double _en;
    private double _boy;

    public Dikdortgen(double en, double boy)
    {
        En = en;
        Boy = boy;
    }

    public double En
    {
        get => _en;
        set
        {
            if (value <= 0) throw new ArgumentException("En 0'dan büyük olmalı.");
            _en = value;
        }
    }

    public double Boy
    {
        get => _boy;
        set
        {
            if (value <= 0) throw new ArgumentException("Boy 0'dan büyük olmalı.");
            _boy = value;
        }
    }

    public double Alan => _en * _boy;
    public double Cevre => 2 * (_en + _boy);
    public bool KareMi => Math.Abs(_en - _boy) < 0.0001;

    public void Buyut(double oran)
    {
        if (oran <= 0) throw new ArgumentException("Oran 0'dan büyük olmalı.");
        _en *= oran;
        _boy *= oran;
    }

    public static Dikdortgen Kare(double kenar) => new Dikdortgen(kenar, kenar);

    public override string ToString() => $"Dikdörtgen({_en} x {_boy})";

    public override bool Equals(object obj)
    {
        if (obj is not Dikdortgen d) return false;
        return Math.Abs(d._en - _en) < 0.0001 && Math.Abs(d._boy - _boy) < 0.0001;
    }

    public override int GetHashCode() => HashCode.Combine(_en, _boy);
}
