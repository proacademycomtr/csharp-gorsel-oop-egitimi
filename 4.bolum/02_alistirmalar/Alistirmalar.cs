using Egitim.Ortak;

namespace Bolum04.Alistirmalar;

internal static class Alistirmalar
{
    /// <summary>
    /// GÖREV 1 — Bir sayı alın. Çiftse "çift", tekse "tek" yazdırın.
    /// Ekstra: 0 için "sıfır" yazdırın (önce bu kontrol edilmeli).
    /// Beklenen: 7 → "tek", 10 → "çift", 0 → "sıfır"
    /// </summary>
    public static void Gorev1()
    {
        Konsol.Baslik("Görev 1 - Tek mi, çift mi?");
        // TODO 1: % operatörünü kullanın.

        Console.WriteLine("[Görev 1 henüz tamamlanmadı]");
    }

    /// <summary>
    /// GÖREV 2 — Vize (%40) ve final (%60) notlarını alın.
    /// Ortalama 50 ve üzeri VE final 50 ve üzeri ise "Geçti", değilse "Kaldı" yazdırın.
    /// Ayrıca harf notunu yazdırın: 90+ A, 80+ B, 70+ C, 60+ D, 50+ E, altı F.
    /// </summary>
    public static void Gorev2()
    {
        Konsol.Baslik("Görev 2 - Not harfi ve geçme durumu");
        // TODO 2: iki not okuyun, ortalamayı hesaplayın, if-else zinciri yazın.

        Console.WriteLine("[Görev 2 henüz tamamlanmadı]");
    }

    /// <summary>
    /// GÖREV 3 — Kullanıcı adı ve şifre doğrulayın.
    /// Kurallar: kullanıcı adı "admin" veya "ogretmen"; şifre en az 6 karakter.
    /// Hata varsa hangi kuralın bozulduğunu tek tek yazdırın.
    /// </summary>
    public static void Gorev3()
    {
        Konsol.Baslik("Görev 3 - Kullanıcı doğrulama");
        // TODO 3: && / || ve if-else kullanın.

        Console.WriteLine("[Görev 3 henüz tamamlanmadı]");
    }

    /// <summary>
    /// GÖREV 4 — Üç kenar alın. Geçerli üçgen mi?
    /// Ayrıca üçgenin türünü yazdırın: eşkenar / ikizkenar / çeşitkenar.
    /// Sıra önemli: önce geçerlilik, sonra tür.
    /// </summary>
    public static void Gorev4()
    {
        Konsol.Baslik("Görev 4 - Üçgen kontrolü");
        // TODO 4: üçgen eşitsizliği + kenar karşılaştırmaları.

        Console.WriteLine("[Görev 4 henüz tamamlanmadı]");
    }
}
