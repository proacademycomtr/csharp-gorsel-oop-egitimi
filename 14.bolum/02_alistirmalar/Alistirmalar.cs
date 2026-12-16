using Egitim.Ortak;

namespace Bolum14.Alistirmalar;

internal static class Alistirmalar
{
    /// <summary>GÖREV 1 — Not dosyası.
    /// • `Yardimci.Dosya("gorev1.txt")` yolunu kullanın.
    /// • 3 satır yazın, sonra dosyanın tüm içeriğini okuyup yazdırın.
    /// • File.AppendAllText ile bir satır daha ekleyin ve satır sayısını yazdırın.</summary>
    public static void Gorev1()
    {
        Konsol.Baslik("Görev 1 - Not dosyası");
        Console.WriteLine("[Görev 1 henüz tamamlanmadı]");
    }

    /// <summary>GÖREV 2 — Öğrenci listesi (StreamWriter/Reader).
    /// • "ad;not" biçiminde 4 satır yazın.
    /// • StreamReader ile satır satır okuyup notu 50'den büyük olanları işaretleyin.
    /// • using kullanmayı unutmayın.</summary>
    public static void Gorev2()
    {
        Konsol.Baslik("Görev 2 - Öğrenci listesi");
        Console.WriteLine("[Görev 2 henüz tamamlanmadı]");
    }

    /// <summary>GÖREV 3 — Klasör raporu.
    /// • Geçici klasörde "rapor" alt klasörü oluşturun, içine 3 dosya koyun.
    /// • Directory.GetFiles ile listeleyin; her dosyanın adı + boyutu yazılsın.
    /// • Sonunda klasörü içeriğiyle silin.</summary>
    public static void Gorev3()
    {
        Konsol.Baslik("Görev 3 - Klasör raporu");
        Console.WriteLine("[Görev 3 henüz tamamlanmadı]");
    }

    /// <summary>GÖREV 4 — Güvenli okuma.
    /// • Olmayan bir dosyayı okumayı deneyin; FileNotFoundException'ı catch edin.
    /// • Kullanıcıya "dosya bulunamadı" mesajı verin, program çökmesin.
    /// • File.Exists kontrolü ile catch'i birlikte kullanmanın neden gerektiğini yorumlayın.</summary>
    public static void Gorev4()
    {
        Konsol.Baslik("Görev 4 - Güvenli okuma");
        Console.WriteLine("[Görev 4 henüz tamamlanmadı]");
    }
}
