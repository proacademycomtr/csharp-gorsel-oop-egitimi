using Egitim.Ortak;

namespace Bolum06.Ornekler;

/// <summary>
/// REF / OUT / PARAMS
/// ==================
/// ref   : çağıranın değişkenini metot içinde değiştirmek için (önce atanmış olmalı).
/// out   : metottan dışarı değer çıkarmak için (metot içinde MUTLAKA atanmalı).
/// params: değişken sayıda argüman almak için (dizi gibi davranır).
///
/// Günlük hayatta en çok göreceğiniz: int.TryParse(metin, out sayi)
/// </summary>
internal static class Ornek04_RefOutParams
{
    public static void Calistir()
    {
        Konsol.Baslik("ref / out / params");

        // 1) ref: değeri gerçekten değiştir
        int sayi = 10;
        Artir(ref sayi);
        Console.WriteLine($"ref sonrası sayi = {sayi}  ← değişti");

        // 2) out: metot hem başarı bilgisi hem sonuç verir
        if (SayiMi("42", out int bulunan))
            Console.WriteLine($"Sayıya çevrildi: {bulunan}");
        else
            Console.WriteLine("Sayı değil");

        // 3) params: istediğiniz kadar argüman
        Console.WriteLine($"Topla(1, 2)          = {Topla(1, 2)}");
        Console.WriteLine($"Topla(1, 2, 3, 4, 5) = {Topla(1, 2, 3, 4, 5)}");
        Console.WriteLine($"Topla()              = {Topla()}   (boş → 0)");

        Console.WriteLine();
        Konsol.Bilgi("Modern C#: metot birden çok değer döndürecekse tuple kullanın: (bool basarili, int sonuc)");
        Konsol.Uyari("Sık hata: out parametresini metot içinde atamayı unutmak → CS0177.");
        Konsol.Uyari("Sık hata: ref/out'u gereksiz kullanmak; çoğu zaman dönüş değeri daha temizdir.");
    }

    private static void Artir(ref int deger) => deger++;

    /// <summary>Metin sayıya çevrilebiliyorsa true döner ve sonucu out ile verir.</summary>
    private static bool SayiMi(string metin, out int sayi) => int.TryParse(metin, out sayi);

    /// <summary>Sıfır veya daha fazla sayının toplamı.</summary>
    private static int Topla(params int[] sayilar)
    {
        int toplam = 0;
        foreach (int s in sayilar) toplam += s;
        return toplam;
    }
}
