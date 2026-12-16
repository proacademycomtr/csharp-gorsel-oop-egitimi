using System.Text;
using Egitim.Ortak;

namespace Bolum14.Ornekler;

/// <summary>
/// FILESTREAM — BAYT DÜZEYİ
/// ========================
/// FileStream ham baytlar (byte[]) üzerinde çalışır. Metin değil, resim/ses/sıkıştırılmış
/// veri gibi ikili (binary) içerik için uygundur.
///
/// Metin için StreamWriter/Reader daha kolaydır; FileStream'i tanımak yine de önemli:
/// altında her şey bayttır.
/// </summary>
internal static class Ornek03_Filestream
{
    public static void Calistir()
    {
        Konsol.Baslik("FileStream (baytlar)");

        string yol = Yardimci.Dosya("veri.bin");

        // 1) Bayt yaz
        byte[] veri = { 0x43, 0x23, 0x20, 0xE2, 0x9C, 0x93 };   // "C# ✓"
        using (var fs = new FileStream(yol, FileMode.Create, FileAccess.Write))
        {
            fs.Write(veri, 0, veri.Length);
            Console.WriteLine($"Yazıldı: {veri.Length} bayt");
        }

        // 2) Bayt oku
        using (var fs = new FileStream(yol, FileMode.Open, FileAccess.Read))
        {
            var tampon = new byte[fs.Length];
            int okunan = fs.Read(tampon, 0, tampon.Length);
            Console.WriteLine($"Okundu: {okunan} bayt");
            Console.WriteLine("Baytlar: " + string.Join(" ", tampon.Select(b => $"0x{b:X2}")));
            Console.WriteLine("UTF-8 olarak: " + Encoding.UTF8.GetString(tampon));
        }

        // 3) Metin + FileStream: StreamWriter ile sarmalayarak
        string metinYolu = Yardimci.Dosya("filestream-metin.txt");
        using (var fs = new FileStream(metinYolu, FileMode.Create))
        using (var yazici = new StreamWriter(fs, Encoding.UTF8))
        {
            yazici.WriteLine("FileStream + StreamWriter birlikte.");
        }
        Console.WriteLine($"\nMetin dosyası boyutu: {new FileInfo(metinYolu).Length} bayt");

        // 4) FileMode seçenekleri
        Console.WriteLine();
        Console.WriteLine("FileMode.Create   → varsa sil, yeniden oluştur");
        Console.WriteLine("FileMode.Append   → sonuna ekle, yoksa oluştur");
        Console.WriteLine("FileMode.Open     → var olanı aç (yoksa FileNotFoundException)");
        Console.WriteLine("FileMode.OpenOrCreate → varsa aç, yoksa oluştur");

        Console.WriteLine();
        Konsol.Bilgi("Her metin aslında bayttır; kodlama (UTF-8) baytları karaktere çevirir.");
        Konsol.Uyari("Sık hata: FileMode.Open ile olmayan dosyayı açmak → FileNotFoundException. Önce Exists veya OpenOrCreate.");
    }
}
