using Egitim.Ortak;

namespace Bolum03.Cozumler;

internal static class Cozumler
{
    public static void Cozum1()
    {
        Konsol.Baslik("Çözüm 1");

        int yas = 12;
        double boy = 1.52;
        decimal harclik = 250.75m;     // para → decimal
        bool ogrenciMi = true;
        char sube = 'A';               // tek karakter → char
        string okul = "Atatürk Ortaokulu";

        Console.WriteLine($"yaş     = {yas} ({yas.GetType().Name})");
        Console.WriteLine($"boy     = {boy} ({boy.GetType().Name})");
        Console.WriteLine($"harçlık = {harclik} ({harclik.GetType().Name})");
        Console.WriteLine($"öğrenci = {ogrenciMi} ({ogrenciMi.GetType().Name})");
        Console.WriteLine($"şube    = {sube} ({sube.GetType().Name})");
        Console.WriteLine($"okul    = {okul} ({okul.GetType().Name})");

        // NEDEN decimal? 250.75 TL'yi double ile saklarsanız kuruşlar zamanla kayar.
        // NEDEN char? Şube tek harf; string de olurdu ama char niyeti daha net anlatır.
    }

    public static void Cozum2()
    {
        Konsol.Baslik("Çözüm 2");

        double kilo = Konsol.OndalikOku("Kilo (kg)", 57);
        double boy = Konsol.OndalikOku("Boy (metre, ör. 1,52)", 1.52);

        // Bölmeden önce sıfır kontrolü: boy 0 ise formül patlar (Bölüm 4-13).
        if (boy <= 0)
        {
            Konsol.Hata("Boy 0'dan büyük olmalı.");
            return;
        }

        double vki = kilo / (boy * boy);
        Console.WriteLine($"VKİ = {vki:0.00}");

        // NEDEN 0.00? İki ondalık basamak, ölçüm standardına uygun okunur bir çıktı verir.
    }

    public static void Cozum3()
    {
        Konsol.Baslik("Çözüm 3");

        string metin = Konsol.MetinOku("Bir sayı yazın", "21");

        // TryParse iki bilgi döner: dönüştü mü? ve dönüşen değer.
        if (int.TryParse(metin, out int sayi))
            Console.WriteLine($"2 katı: {sayi * 2}");
        else
            Konsol.Uyari("Bu bir sayı değil.");

        // NEDEN? Convert.ToInt32 veya int.Parse burada istisna fırlatır ve program çöker.
        // TryParse, hatayı "normal akış" olarak ele alır.
    }

    public static void Cozum4()
    {
        Konsol.Baslik("Çözüm 4");

        Console.WriteLine($"(int)7.9      = {(int)7.9}      // ondalık atılır, yuvarlanmaz");
        Console.WriteLine($"(double)7 / 2 = {(double)7 / 2}  // bir taraf double olunca bölme ondalıklı");
        Console.WriteLine($"7 / 2         = {7 / 2}          // iki taraf int → tam sayı bölmesi");
        Console.WriteLine($"\"7\" + 2        = {"7" + 2}      // metin + sayı → birleştirme");
        Console.WriteLine($"7 + \"2\"        = {7 + "2"}      // soldaki int olsa da sonuç metin");

        // NEDEN son ikisi aynı? C# "metin birleştirme" davranışını iki taraftan biri string ise uygular.
    }
}
