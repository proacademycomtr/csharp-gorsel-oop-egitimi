using Egitim.Ortak;

namespace Bolum15.Ornekler;

/// <summary>
/// GENERIC SINIF
/// =============
/// Sınıfın içindeki koleksiyonun tipini dışarıdan belirleriz:
///   new Depo<string>()  → metin deposu
///   new Depo<Ogrenci>() → öğrenci deposu
///
/// Indeksleyici (this[int i]) sayesinde dizi gibi erişim: depo[0]
/// </summary>
internal static class Ornek02_GenericSinif
{
    public static void Calistir()
    {
        Konsol.Baslik("Generic sınıf");

        var metinDeposu = new Depo<string>();
        metinDeposu.Ekle("kalem");
        metinDeposu.Ekle("defter");
        metinDeposu.Ekle("silgi");

        Console.WriteLine($"Metin deposu ({metinDeposu.Adet}):");
        for (int i = 0; i < metinDeposu.Adet; i++)
            Console.WriteLine($"  [{i}] {metinDeposu[i]}");

        var sayiDeposu = new Depo<int>();
        sayiDeposu.Ekle(10);
        sayiDeposu.Ekle(20);
        Console.WriteLine($"\nSayı deposu toplamı: {sayiDeposu.Topla(x => x)}");

        // Generic sınıf + kısıt: new() ile üretme
        var kutu = new Kutu<Urun>();
        kutu.Icerik = new Urun("Kalem", 15m);
        Console.WriteLine($"\nKutu: {kutu.Icerik.Ad} - {kutu.Icerik.Fiyat:N2} TL");
        Console.WriteLine($"Boş kutu üretildi mi? {kutu.BosMu}");

        // Generic olmayan kullanımda tip güvenliği kaybolur (kötü örnek)
        var eskiUsul = new System.Collections.ArrayList();
        eskiUsul.Add("metin");
        eskiUsul.Add(42);                       // farklı tip: hata yok!
        Console.WriteLine($"\nArrayList: {eskiUsul.Count} öğe, tipler karışık → okurken cast gerekir.");

        Console.WriteLine();
        Konsol.Bilgi("List<T> gibi generic koleksiyonlar, ArrayList'in tip güvenli sürümüdür.");
        Konsol.Uyari("Sık hata: generic sınıfı 'new Depo()' gibi tipsiz kullanmaya çalışmak → derleme hatası.");
        Konsol.Bilgi("Kısıt 'where T : new()' ile T'nin parametresiz yapıcısı olduğunu garanti edersiniz.");
    }
}

/// <summary>T tipinde öğeler tutan basit depo.</summary>
internal class Depo<T>
{
    private readonly List<T> _ogeler = new();

    public int Adet => _ogeler.Count;
    public T this[int indeks] => _ogeler[indeks];

    public void Ekle(T oge)
    {
        if (oge is null) throw new ArgumentNullException(nameof(oge));
        _ogeler.Add(oge);
    }

    public bool Cikar(T oge) => _ogeler.Remove(oge);

    public IEnumerable<T> Tumu => _ogeler;

    /// <summary>Dönüştürücü fonksiyonla toplam (generic + lambda).</summary>
    public double Topla(Func<T, double> donusturucu) => _ogeler.Sum(donusturucu);
}

internal class Kutu<T> where T : class, new()
{
    public T Icerik { get; set; } = new T();
    public bool BosMu => Icerik is null;
}

internal class Urun
{
    public Urun() { }
    public Urun(string ad, decimal fiyat) { Ad = ad; Fiyat = fiyat; }
    public string Ad { get; set; } = "boş";
    public decimal Fiyat { get; set; }
}
