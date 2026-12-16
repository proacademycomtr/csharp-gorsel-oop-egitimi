using Egitim.Ortak;

namespace Bolum03.Ornekler;

/// <summary>
/// KAPSAM (SCOPE)
/// ==============
/// Bir değişken, tanımlandığı süslü parantez bloğunun içinde yaşar.
/// Blok bitince değişken "ölür". Bu, aynı ismi farklı yerlerde kullanmayı mümkün kılar.
///
///   1) Lokal değişken  → metot içinde, her çağrıda yeniden doğar
///   2) Blok değişkeni  → if/for bloğu içinde
///   3) Sınıf düzeyi    → metotların dışında, tüm metotlardan erişilir (static alan)
/// </summary>
internal static class Ornek02_Kapsam
{
    // 3) Sınıf düzeyi (global sayılabilecek) alan: tüm metotlardan görünür.
    private static int toplamCalismaSayisi = 0;

    public static void Calistir()
    {
        Konsol.Baslik("Kapsam örnekleri");

        // 1) Lokal değişken
        int lokalSayac = 5;
        Console.WriteLine($"lokalSayac (metot içi): {lokalSayac}");

        // 2) Blok değişkeni
        if (lokalSayac > 0)
        {
            int blokIci = 42;
            Console.WriteLine($"blokIci (if içinde): {blokIci}");
            toplamCalismaSayisi++;       // sınıf düzeyi alana erişim
        }
        // Console.WriteLine(blokIci);  // ← HATA (CS0103): blok dışında görünmez

        Console.WriteLine($"toplamCalismaSayisi (sınıf düzeyi): {toplamCalismaSayisi}");

        // Aynı isim, farklı blok: çakışmaz.
        for (int i = 0; i < 2; i++)
        {
            int gecici = i * 10;
            Console.WriteLine($"  for bloğu: i={i}, gecici={gecici}");
        }

        // for döngüsündeki "i" ve bloktaki "gecici" burada YOK.
        // Aşağıdaki satırı açarsanız derleme hatası alırsınız:
        // Console.WriteLine(i);

        Console.WriteLine();
        Konsol.Uyari("Sık hata: blok içinde tanımlanan değişkeni dışarıda kullanmaya çalışmak.");
        Konsol.Bilgi("İpucu: Değişkeni mümkün olduğunca ihtiyaç duyulan en iç blokta tanımlayın.");
    }
}
