using Egitim.Ortak;

namespace Bolum11.Alistirmalar;

/// <summary>
/// BÖLÜM 11 ALIŞTIRMALARI
/// Her görev bir öncekinin üzerine eklenir. Çözümler 03_cozumler'de.
/// </summary>
internal static class Alistirmalar
{
    /// <summary>GÖREV 1 — Hayvan hiyerarşisi.
    /// • Hayvan: Ad, virtual Ses(), virtual Tur.
    /// • Kedi, Kopek, Kus : Hayvan. Her biri Ses() ve Tur'u override etsin.
    /// • Kuş, base.Ses() sonucunu da eklesin.
    /// • Hayvan[] dizisinde dolaşıp her birinin sesini yazdırın.</summary>
    public static void Gorev1()
    {
        Konsol.Baslik("Görev 1 - Hayvan hiyerarşisi");
        Console.WriteLine("[Görev 1 henüz tamamlanmadı]");
        Console.WriteLine("Beklenen: Pamuk → Miyav / Karabaş → Hav hav / Maviş → ... cik cik");
    }

    /// <summary>GÖREV 2 — Maaş ve prim.
    /// • Calisan(ad, maas): PrimHesapla() = maas * 0.10
    /// • Yonetici(ad, maas, ekip): prim = base prim + ekip * 1500
    /// • Muhendis(ad, maas, projeSayisi): prim = maas * 0.20 + proje * 500
    /// • Calisan[] listesinde toplam primi yazdırın.</summary>
    public static void Gorev2()
    {
        Konsol.Baslik("Görev 2 - Maaş ve prim");
        Console.WriteLine("[Görev 2 henüz tamamlanmadı]");
    }

    /// <summary>GÖREV 3 — Soyut şekil.
    /// • abstract Sekil: Ad, abstract Alan(), abstract Cevre().
    /// • Daire(r), Dikdortgen(en,boy) uygulasın.
    /// • `new Sekil("x")` yazmayı deneyin: derleyici hangi hatayı veriyor? Not edin (CS0144).</summary>
    public static void Gorev3()
    {
        Konsol.Baslik("Görev 3 - Soyut şekil");
        Console.WriteLine("[Görev 3 henüz tamamlanmadı]");
    }

    /// <summary>GÖREV 4 — Arayüz ile bildirim.
    /// • IBildirim { void Gonder(string mesaj); } arayüzü tanımlayın.
    /// • EpostaBildirimi, SmsBildirimi, PushBildirimi uygulasın (her biri farklı yazsın).
    /// • List<IBildirim> üzerinde dönüp aynı mesajı gönderin.
    /// • Bir sınıf hem IBildirim hem ILoglanabilir uygulasın.</summary>
    public static void Gorev4()
    {
        Konsol.Baslik("Görev 4 - Arayüz ile bildirim");
        Console.WriteLine("[Görev 4 henüz tamamlanmadı]");
    }
}
