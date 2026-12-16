using System.Text;
using Egitim.Ortak;

namespace Bolum14.Ornekler;

/// <summary>
/// STREAMWRITER / STREAMREADER
/// ===========================
/// File.* tüm dosyayı bir kerede okur/yazar. Stream sınıfları ise AÇIK bir akış verir:
/// döngü içinde satır satır yazabilir, çok büyük dosyayı parça parça okuyabilirsiniz.
///
/// `using` şart: blok bitince Dispose → Flush + Close. Aksi hâlde dosya kilitli kalır.
/// </summary>
internal static class Ornek02_StreamwriterStreamreader
{
    public static void Calistir()
    {
        Konsol.Baslik("StreamWriter / StreamReader");

        string yol = Yardimci.Dosya("ogrenciler.txt");

        // 1) Yazma: satır satır
        using (var yazici = new StreamWriter(yol, append: false, Encoding.UTF8))
        {
            yazici.WriteLine("Ayşe;85");
            yazici.WriteLine("Mehmet;72");
            yazici.WriteLine("Zeynep;91");
            yazici.WriteLine("Şükrü;64");     // Türkçe karakter testi
        }   // ← burada otomatik Flush + Close

        Console.WriteLine("4 satır yazıldı.");

        // 2) Okuma: satır satır
        Console.WriteLine("\n--- okunan satırlar ---");
        using var okuyucu = new StreamReader(yol, Encoding.UTF8);
        string satir;
        int no = 1;
        while ((satir = okuyucu.ReadLine()) != null)
        {
            string[] parcalar = satir.Split(';');
            Console.WriteLine($"{no++}. {parcalar[0],-10} not: {parcalar[1]}");
        }

        // 3) using olmadan yazınca ne olur? (kapatmayı unutma örneği)
        Console.WriteLine();
        var unutulan = new StreamWriter(Yardimci.Dosya("kilitli.txt"));
        unutulan.WriteLine("bu satır tamponda kalabilir");
        // unutulan.Dispose();   ← çağrılmazsa dosya kapanmaz
        unutulan.Dispose();       // doğrusu: using kullanmak
        Console.WriteLine("Elle Dispose çağrıldı (using tercih edilir).");

        Console.WriteLine();
        Konsol.Bilgi("StreamReader/Writer, büyük dosyalarda belleği şişirmez; satır satır çalışır.");
        Konsol.Uyari("Sık hata: using'i unutmak → dosya kilitli kalır, 'dosya başka bir işlem tarafından kullanılıyor' hatası.");
        Konsol.Bilgi("WriteLine sonuna ortamın yeni satır karakterini ekler (Windows \\r\\n, Linux \\n).");
    }
}
