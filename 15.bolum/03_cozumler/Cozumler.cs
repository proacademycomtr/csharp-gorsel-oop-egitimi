using Egitim.Ortak;

namespace Bolum15.Cozumler;

internal static class Cozumler
{
    public static void Cozum1()
    {
        Konsol.Baslik("Çözüm 1 - Generic metot");

        int a = 1, b = 2;
        Degistir(ref a, ref b);
        Console.WriteLine($"int takas: a={a}, b={b}");

        string s1 = "ilk", s2 = "son";
        Degistir(ref s1, ref s2);
        Console.WriteLine($"string takas: {s1} / {s2}");

        Console.WriteLine($"En büyük: {EnBuyuk(new[] { 4, 19, 7 })} · {EnBuyuk(new[] { "a", "z", "k" })}");

        Konsol.Bilgi("Tek metot, üç tip. Derleyici her tip için ayrı kod üretir (tip güvenli, kutulama yok).");
    }

    private static void Degistir<T>(ref T x, ref T y) => (x, y) = (y, x);

    private static T EnBuyuk<T>(IEnumerable<T> liste) where T : IComparable<T>
    {
        T en = liste.First();
        foreach (T x in liste) if (x.CompareTo(en) > 0) en = x;
        return en;
    }

    public static void Cozum2()
    {
        Konsol.Baslik("Çözüm 2 - Generic depo");

        var metinler = new Depo<string>();
        metinler.Ekle("kalem");
        metinler.Ekle("defter");
        Console.WriteLine($"Metin deposu: {metinler.Adet} öğe → {metinler[0]}, {metinler[1]}");

        var sayilar = new Depo<int>();
        sayilar.Ekle(5);
        sayilar.Ekle(10);
        Console.WriteLine($"Sayı deposu toplamı: {sayilar.Tumu.Sum()}");

        Konsol.Bilgi("Depo<T> aynı kod; T string iken metin, int iken sayı deposu. Kopyala-yapıştır yok.");
        Konsol.Uyari("T yerine object kullansaydık her okumada cast gerekir ve hatalar çalışma anına kayardı.");
    }

    public static void Cozum3()
    {
        Konsol.Baslik("Çözüm 3 - List raporu");

        var rastgele = new Random(42);     // sabit tohum: her çalıştırmada aynı sonuç
        var notlar = new List<int>();
        for (int i = 0; i < 10; i++) notlar.Add(rastgele.Next(0, 101));

        Console.WriteLine($"Notlar: {string.Join(", ", notlar)}");

        List<int> gecenler = notlar.Where(n => n >= 50).OrderByDescending(n => n).ToList();
        Console.WriteLine($"Geçenler ({gecenler.Count}): {string.Join(", ", gecenler)}");

        Console.WriteLine($"Ortalama: {notlar.Average():N1}");
        Console.WriteLine($"En yüksek: {notlar.Max()} · En düşük: {notlar.Min()}");
        Console.WriteLine($"Geçme oranı: %{gecenler.Count * 100.0 / notlar.Count:N1}");

        Konsol.Bilgi("Random(42): sabit tohum test/öğretim için tekrarlanabilir sonuç verir.");
        Konsol.Uyari("Ondalık bölmede 100.0 yazmak önemli: 100 yazsaydık int bölmesi 0 verirdi.");
    }

    public static void Cozum4()
    {
        Konsol.Baslik("Çözüm 4 - Kelime sayımı");

        string cumle = "C# öğrenmek güzel, c# pratik ister. C# kolay!";
        var sayac = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        string[] kelimeler = cumle.Split(new[] { ' ', ',', '.', '!' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string kelime in kelimeler)
            sayac[kelime] = sayac.TryGetValue(kelime, out int adet) ? adet + 1 : 1;

        foreach (var kayit in sayac.OrderByDescending(k => k.Value).ThenBy(k => k.Key))
            Console.WriteLine($"  {kayit.Key,-10} {kayit.Value}");

        Console.WriteLine($"Farklı kelime: {sayac.Count}");

        Konsol.Uyari("Noktalama işaretlerini ayraç olarak vermezsek 'güzel,' ile 'güzel' farklı anahtar olur.");
        Konsol.Bilgi("ThenBy: eşit sayılarda alfabetik sıra → çıktı kararlı olur.");
    }
}

internal class Depo<T>
{
    private readonly List<T> _ogeler = new();

    public int Adet => _ogeler.Count;
    public T this[int indeks] => _ogeler[indeks];
    public IEnumerable<T> Tumu => _ogeler;

    public void Ekle(T oge)
    {
        if (oge is null) throw new ArgumentNullException(nameof(oge));
        _ogeler.Add(oge);
    }

    public bool Cikar(T oge) => _ogeler.Remove(oge);
}
