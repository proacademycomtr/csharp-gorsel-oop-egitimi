using System.Text;

namespace Egitim.Ortak;

/// <summary>
/// Bütün bölümlerde kullanılan konsol yardımcıları.
///
/// NEDEN BÖYLE BİR SINIF VAR?
/// - Yeni başlayanlar en çok "Console.ReadLine() null döndü", "int.Parse hata verdi",
///   "Türkçe karakterler bozuk göründü" gibi sorunlarla uğraşır.
/// - Bu yardımcılar bu üç sorunu da tek yerde çözer; öğrenci konuya odaklanır.
///
/// ÖNEMLİ: Bu sınıf bir "yardımcı araç"tır, dersin konusu değildir.
/// İlerleyen bölümlerde kendi sınıflarınızı yazarken buradaki fikirleri örnek alabilirsiniz.
/// </summary>
public static class Konsol
{
    /// <summary>Kullanıcı girişi bittiyse (dosyadan beslenen çalıştırmalarda) true olur.</summary>
    public static bool GirisKapandi { get; private set; }

    /// <summary>Başlık ve hoş geldin mesajı yazar, konsolu UTF-8'e ayarlar.</summary>
    public static void Basla(string baslik)
    {
        try
        {
            // Windows'ta varsayılan kod sayfası Türkçe karakterleri bozabilir.
            Console.OutputEncoding = Encoding.UTF8;
        }
        catch
        {
            // Bazı ortamlarda (ör. çıktı yönlendirilmişse) izin verilmez; sorun değil.
        }

        Console.WriteLine();
        Console.WriteLine("============================================================");
        Console.WriteLine("  " + baslik);
        Console.WriteLine("  C# ile Görsel ve Nesne Tabanlı Programlama");
        Console.WriteLine("============================================================");
    }

    public static void Baslik(string metin)
    {
        Console.WriteLine();
        Console.WriteLine("### " + metin);
    }

    public static void Bilgi(string metin) => Yaz(metin, ConsoleColor.Cyan);

    public static void Uyari(string metin) => Yaz(metin, ConsoleColor.Yellow);

    public static void Hata(string metin) => Yaz(metin, ConsoleColor.Red);

    public static void Basarili(string metin) => Yaz(metin, ConsoleColor.Green);

    /// <summary>Satırı belirtilen renkte yazar, rengi geri alır.</summary>
    public static void Yaz(string metin, ConsoleColor renk = ConsoleColor.Gray)
    {
        ConsoleColor eski = Console.ForegroundColor;
        Console.ForegroundColor = renk;
        Console.WriteLine(metin);
        Console.ForegroundColor = eski;
    }

    public static void Cizgi() => Console.WriteLine(new string('-', 60));

    /// <summary>
    /// Ekrandan tam sayı okur. Boş bırakılırsa varsayılan değer döner.
    /// Hatalı girişte program çökmez, tekrar sorar. (Bölüm 3 ve 13'ün konusu!)
    /// </summary>
    public static int SayiOku(string soru, int varsayilan = 0, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write($"{soru} (boş = {varsayilan}): ");
            string cevap = Console.ReadLine();

            if (cevap == null)          // Giriş akışı kapandı (terminal değil).
            {
                GirisKapandi = true;
                return varsayilan;
            }

            if (cevap.Trim().Length == 0) return varsayilan;

            // TryParse: "abc" gibi bir metin gelirse program çökmez, false döner.
            if (!int.TryParse(cevap.Trim(), out int sayi))
            {
                Uyari("  ! Lütfen sadece rakam girin (örnek: 12).");
                continue;
            }

            if (sayi < min || sayi > max)
            {
                Uyari($"  ! Değer {min} ile {max} arasında olmalı.");
                continue;
            }

            return sayi;
        }
    }

    /// <summary>Ondalıklı sayı okur. Hem 3.5 hem 3,5 yazılabilsin diye virgülü de kabul eder.</summary>
    public static double OndalikOku(string soru, double varsayilan = 0)
    {
        while (true)
        {
            Console.Write($"{soru} (boş = {varsayilan}): ");
            string cevap = Console.ReadLine();

            if (cevap == null) { GirisKapandi = true; return varsayilan; }
            if (cevap.Trim().Length == 0) return varsayilan;

            string temiz = cevap.Trim().Replace(',', '.');

            // Kültür ayarından bağımsız okumak için InvariantCulture kullanıyoruz.
            if (!double.TryParse(temiz, System.Globalization.NumberStyles.Float,
                                 System.Globalization.CultureInfo.InvariantCulture, out double sayi))
            {
                Uyari("  ! Lütfen sayı girin (örnek: 3,5 veya 3.5).");
                continue;
            }

            return sayi;
        }
    }

    /// <summary>Metin okur. Boş bırakılırsa varsayılan metin döner.</summary>
    public static string MetinOku(string soru, string varsayilan = "")
    {
        Console.Write($"{soru} (boş = \"{varsayilan}\"): ");
        string cevap = Console.ReadLine();

        if (cevap == null) { GirisKapandi = true; return varsayilan; }

        cevap = cevap.Trim();
        return cevap.Length == 0 ? varsayilan : cevap;
    }

    /// <summary>e/h sorusu sorar. Boş bırakılırsa "hayır" kabul eder.</summary>
    public static bool EvetMi(string soru)
    {
        Console.Write($"{soru} (e/h): ");
        string cevap = Console.ReadLine();

        if (cevap == null) { GirisKapandi = true; return false; }

        string temiz = cevap.Trim().ToLowerInvariant();
        return temiz == "e" || temiz == "evet" || temiz == "y" || temiz == "yes";
    }

    /// <summary>Örnek bitince kullanıcının okuması için bekler (giriş kapalıysa beklemez).</summary>
    public static void Bekle()
    {
        if (GirisKapandi) return;
        Console.Write("Devam etmek için Enter'a basın...");
        Console.ReadLine();
    }
}
