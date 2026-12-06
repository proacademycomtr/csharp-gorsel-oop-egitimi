using Egitim.Ortak;

namespace Bolum01.Cozumler;

/// <summary>
/// AÇIKLAMALI ÇÖZÜMLER
/// ===================
/// Her çözümün altında "NEDEN?" notu vardır: sadece çalışan kod değil, tercihin sebebi.
/// </summary>
internal static class Cozumler
{
    public static void Cozum1()
    {
        Konsol.Baslik("Çözüm 1");

        Console.WriteLine("C# öğreniyorum");
        Console.WriteLine("Bugün ilk programımı yazdım");
        Console.WriteLine("Yarın daha iyisini yazacağım");

        // NEDEN? Her satır ayrı WriteLine: okunur ve satır sonu derdi yok.
        // Tek WriteLine + \n de çalışır ama hata yapma olasılığı daha yüksektir.
    }

    public static void Cozum2()
    {
        Konsol.Baslik("Çözüm 2");

        string ad = Konsol.MetinOku("Adınız", "Ayşe");
        int yas = Konsol.SayiOku("Yaşınız", 12, 1, 120);
        string sehir = Konsol.MetinOku("Şehriniz", "İzmir");

        // NEDEN interpolation? "+" ile birleştirmede boşlukları kaçırma hatası çok yaygın.
        Console.WriteLine($"{ad}, {yas} yaşında, {sehir}'de yaşıyor.");
    }

    public static void Cozum3()
    {
        Konsol.Baslik("Çözüm 3");

        Console.WriteLine("*");
        Console.WriteLine("**");
        Console.WriteLine("***");
        Console.WriteLine("****");
        Console.WriteLine("*****");

        // NEDEN bu kadar "aptalca"? Çünkü döngü (Bölüm 5) henüz bilinmiyor.
        // Öğrenci önce deseni görsün, sonra for döngüsüyle 3 satıra indireceğiz.
    }

    public static void Cozum4()
    {
        Konsol.Baslik("Çözüm 4");

        // Hata 1: kapanış tırnağı eksikti.
        Console.WriteLine("Merhaba dünya");

        // Hata 2: Console büyük C ile yazılır (C# büyük/küçük harfe duyarlı).
        Console.WriteLine("İkinci satır");

        // Hata 3: noktalı virgül eksikti.
        Console.WriteLine("Bitti");
    }

    public static void Cozum5()
    {
        Konsol.Baslik("Çözüm 5");

        string isim = Konsol.MetinOku("Adınız", "İsmail");
        string icerik = "|   " + isim;

        Console.WriteLine("+----------------------+");
        // PadRight: metni sağa doğru boşlukla tamamlar (Bölüm 7'de ayrıntılı).
        Console.WriteLine(icerik.PadRight(22) + "|");
        Console.WriteLine("+----------------------+");

        // NEDEN PadRight? Elle boşluk saymak yerine genişliği kod hesaplar;
        // isim uzunluğu değişse de çerçeve bozulmaz.
    }
}
