using Egitim.Ortak;

namespace Bolum08.Ornekler;

/// <summary>
/// DİZİ TANITIMI
/// =============
/// Dizi: aynı türden, sabit sayıda elemanı tek isim altında tutar.
/// Bellekte yan yana dururlar; bu yüzden indeksle erişim çok hızlıdır.
/// </summary>
internal static class Ornek01_DiziTanitimi
{
    public static void Calistir()
    {
        Konsol.Baslik("Dizi tanıtımı");

        // 1) Boş dizi (5 eleman, hepsi 0)
        int[] notlar = new int[5];
        Console.WriteLine($"Uzunluk: {notlar.Length}, ilk değer: {notlar[0]}");

        // 2) Değerlerle birlikte
        int[] sayilar = { 3, 7, 1, 9, 5 };
        Console.WriteLine($"sayilar: {string.Join(", ", sayilar)}");

        // 3) İndeks 0'dan başlar
        Console.WriteLine($"sayilar[0] = {sayilar[0]} (ilk)");
        Console.WriteLine($"sayilar[{sayilar.Length - 1}] = {sayilar[sayilar.Length - 1]} (son)");

        // 4) Değiştirme
        sayilar[2] = 100;
        Console.WriteLine($"2. indeks değişti: {string.Join(", ", sayilar)}");

        // 5) foreach: tüm elemanları gezer (indeks gerekmiyorsa en temiz yol)
        int toplam = 0;
        foreach (int s in sayilar) toplam += s;
        Console.WriteLine($"Toplam: {toplam}");

        // 6) Sınır hatası: dizi dışına erişmek
        try
        {
            Console.WriteLine(sayilar[10]);
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("sayilar[10] → IndexOutOfRangeException (yakalandı)");
        }

        Console.WriteLine();
        Konsol.Uyari("Sık hata: son eleman sayilar[sayilar.Length] değil, sayilar[sayilar.Length - 1]'dir.");
        Konsol.Bilgi("Neden 0'dan? Adres hesabı: ilk elemanın adresi + indeks * eleman boyutu.");
    }
}
