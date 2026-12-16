using System.Text;
using Egitim.Ortak;

namespace Bolum14.Ornekler;

/// <summary>
/// CSV (VIRGÜLLE AYRILMIŞ DEĞERLER)
/// ================================
/// En basit veri formatı: her satır bir kayıt, alanlar virgülle ayrılır.
/// Excel/Sheets doğrudan açar. Küçük projeler için yeterlidir.
///
/// DİKKAT: Alanın içinde virgül varsa tırnak içine alınmalı ("Ankara, Çankaya").
/// Bu örnekte ayraç olarak ';' kullanıyoruz (Türkçe Excel varsayılanı).
/// </summary>
internal static class Ornek05_CsvKayit
{
    public static void Calistir()
    {
        Konsol.Baslik("CSV kayıt");

        string yol = Yardimci.Dosya("kisiler.csv");

        var kisiler = new[]
        {
            new Kisi("Ayşe", "Yılmaz", 28, "Ankara"),
            new Kisi("Mehmet", "Demir", 35, "İzmir"),
            new Kisi("Zeynep", "Kaya", 22, "İstanbul")
        };

        // 1) Yaz: başlık + satırlar
        var sb = new StringBuilder();
        sb.AppendLine("Ad;Soyad;Yas;Sehir");
        foreach (Kisi k in kisiler)
            sb.AppendLine($"{k.Ad};{k.Soyad};{k.Yas};{k.Sehir}");

        File.WriteAllText(yol, sb.ToString(), Encoding.UTF8);
        Console.WriteLine($"CSV yazıldı: {yol}\n");
        Console.Write(File.ReadAllText(yol));

        // 2) Oku ve nesneye çevir
        Console.WriteLine("--- okunan kayıtlar ---");
        string[] satirlar = File.ReadAllLines(yol);
        for (int i = 1; i < satirlar.Length; i++)   // 0 = başlık
        {
            if (string.IsNullOrWhiteSpace(satirlar[i])) continue;

            string[] alan = satirlar[i].Split(';');
            if (alan.Length != 4)
            {
                Console.WriteLine($"  {i}. satır bozuk, atlandı.");
                continue;
            }

            var k = new Kisi(alan[0], alan[1], int.Parse(alan[2]), alan[3]);
            Console.WriteLine($"  {k.Ad,-8} {k.Soyad,-10} {k.Yas,3} {k.Sehir}");
        }

        // 3) Özet: ortalama yaş
        double ortalama = kisiler.Average(k => k.Yas);
        Console.WriteLine($"\nOrtalama yaş: {ortalama:N1}");

        Console.WriteLine();
        Konsol.Bilgi("Başlık satırı (header) şart: hangi sütun ne? İnsan ve program için okunur.");
        Konsol.Uyari("Sık hata: alan içindeki ';' karakteri sütunları kaydırır. Tırnaklama veya farklı ayraç gerekir.");
        Konsol.Bilgi("Karmaşık veri için JSON daha güvenlidir; CSV'yi basit tablolarda tercih edin.");
    }
}

internal class Kisi
{
    public Kisi(string ad, string soyad, int yas, string sehir)
    {
        Ad = ad;
        Soyad = soyad;
        Yas = yas;
        Sehir = sehir;
    }

    public string Ad { get; }
    public string Soyad { get; }
    public int Yas { get; }
    public string Sehir { get; }

    public override string ToString() => $"{Ad} {Soyad} ({Yas}) - {Sehir}";
}
