using Egitim.Ortak;

namespace Bolum11.Ornekler;

/// <summary>
/// VIRTUAL / OVERRIDE
/// ==================
/// virtual  : "bu metodun varsayılan hâli var, alt sınıf değiştirebilir"
/// override : "üst sınıftaki sanal metodu ben değiştiriyorum"
/// base.X()  : değiştirirken üst sınıfın hâlini de çağırabilirsiniz.
///
/// Anahtar nokta: DEĞİŞKEN TÜRÜ değil, NESNENİN GERÇEK TÜRÜ belirler.
/// Hayvan h = new Kedi(); h.Ses();  → "Miyav" (Kedi'nin override'ı çalışır)
/// </summary>
internal static class Ornek02_VirtualOverride
{
    public static void Calistir()
    {
        Konsol.Baslik("virtual / override");

        Hayvan[] hayvanlar =
        {
            new Kedi("Pamuk"),
            new Kopek("Karabaş"),
            new Kus("Maviş"),
            new Hayvan("Bilinmeyen")
        };

        foreach (Hayvan h in hayvanlar)
        {
            // Polimorfizm: her nesne kendi Ses() sürümünü çalıştırır
            Console.WriteLine($"{h.Ad,-12} → {h.Ses()}");
        }

        Console.WriteLine();
        var kedi = new Kedi("Pamuk");
        Console.WriteLine($"kedi.Ses()        : {kedi.Ses()}");
        Console.WriteLine($"((Hayvan)kedi).Ses(): {((Hayvan)kedi).Ses()}  ← aynı sonuç: gerçek tür önemli");

        Console.WriteLine($"Kedi.Tur: {kedi.Tur}");
        Console.WriteLine($"Hayvan.Tur: {new Hayvan("x").Tur}");

        Console.WriteLine();
        Konsol.Bilgi("override = 'aynı isim, farklı davranış'. Taban referansıyla çağırınca alt sürüm çalışır.");
        Konsol.Uyari("Sık hata: override yerine 'new' yazmak → gizler, polimorfizm çalışmaz ve CS0114 uyarısı verir.");
        Konsol.Bilgi("base.Ses() ile hem üst hem alt davranışı birleştirebilirsiniz (bkz. Kus).");
    }
}

internal class Hayvan
{
    public Hayvan(string ad) => Ad = ad;
    public string Ad { get; }

    public virtual string Tur => "Hayvan";
    public virtual string Ses() => "...";
}

internal class Kedi : Hayvan
{
    public Kedi(string ad) : base(ad) { }
    public override string Tur => "Kedi";
    public override string Ses() => "Miyav";
}

internal class Kopek : Hayvan
{
    public Kopek(string ad) : base(ad) { }
    public override string Tur => "Köpek";
    public override string Ses() => "Hav hav";
}

internal class Kus : Hayvan
{
    public Kus(string ad) : base(ad) { }
    public override string Tur => "Kuş";

    public override string Ses() => base.Ses() + " cik cik";   // üst davranışı da kullan
}
