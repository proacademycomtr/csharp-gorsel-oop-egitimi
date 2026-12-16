using Egitim.Ortak;

namespace Bolum03.Alistirmalar;

internal static class Alistirmalar
{
    /// <summary>
    /// GÖREV 1 — Aşağıdaki bilgiler için doğru tipi seçin ve yazdırın:
    ///   • öğrenci yaşı            • boy (metre)          • harçlık (TL)
    ///   • öğrenci mi?             • şube harfi           • okul adı
    /// Beklenen: her satırda "ad = değer (tip)" biçiminde çıktı.
    /// İpucu: GetType().Name ile tipi yazdırabilirsiniz.
    /// </summary>
    public static void Gorev1()
    {
        Konsol.Baslik("Görev 1 - Doğru tipi seç");
        // TODO 1: 6 değişken tanımlayın ve tipleriyle yazdırın.

        Console.WriteLine("[Görev 1 henüz tamamlanmadı]");
    }

    /// <summary>
    /// GÖREV 2 — Kullanıcıdan kilo (kg) ve boy (metre) alın.
    /// VKİ = kilo / (boy * boy) formülüyle hesaplayıp 2 ondalık basamakla yazdırın.
    /// Beklenen: "VKİ = 21,48"
    /// </summary>
    public static void Gorev2()
    {
        Konsol.Baslik("Görev 2 - Vücut kitle indeksi");
        // TODO 2: double kilo, double boy okuyun; formülü uygulayın.

        Console.WriteLine("[Görev 2 henüz tamamlanmadı]");
    }

    /// <summary>
    /// GÖREV 3 — Kullanıcıdan bir metin alın. Metin sayıysa int'e çevirip 2 katını yazdırın,
    /// değilse "Bu bir sayı değil" uyarısı verin. Program çökmemeli.
    /// İpucu: int.TryParse.
    /// </summary>
    public static void Gorev3()
    {
        Konsol.Baslik("Görev 3 - Güvenli dönüşüm");
        // TODO 3: TryParse kullanın; başarılı/başarısız iki yolu da yazdırın.

        Console.WriteLine("[Görev 3 henüz tamamlanmadı]");
    }

    /// <summary>
    /// GÖREV 4 — Şu dönüşümlerin sonucunu önce TAHMİN EDİN, sonra yazdırıp kontrol edin:
    ///   (int)7.9      → ?
    ///   (double)7 / 2 → ?
    ///   7 / 2         → ?
    ///   "7" + 2       → ?
    ///   7 + "2"       → ?
    /// Beklenen: 5 satır "ifade = sonuç"
    /// </summary>
    public static void Gorev4()
    {
        Konsol.Baslik("Görev 4 - Dönüşüm tablosu");
        // TODO 4: Beş ifadeyi yazdırın. Önce kağıda tahmin edin!

        Console.WriteLine("[Görev 4 henüz tamamlanmadı]");
    }
}
