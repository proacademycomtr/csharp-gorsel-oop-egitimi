using Egitim.Ortak;

namespace Bolum08.Ornekler;

/// <summary>
/// DİZİ METOTLARI
/// ==============
/// Array sınıfı hazır işlemler sunar. Hepsi diziyi YERİNDE değiştirir (Sort, Reverse).
/// Kopya üzerinde çalışmak isterseniz önce (int[])dizi.Clone() alın.
/// </summary>
internal static class Ornek03_DiziMetotlari
{
    public static void Calistir()
    {
        Konsol.Baslik("Array metotları");

        int[] sayilar = { 42, 7, 19, 3, 88, 7 };
        Console.WriteLine($"Başlangıç : {string.Join(", ", sayilar)}");

        // Sort: küçükten büyüğe (diziyi değiştirir)
        Array.Sort(sayilar);
        Console.WriteLine($"Sort      : {string.Join(", ", sayilar)}");

        // Reverse: ters çevir (sıralamayı bozar!)
        Array.Reverse(sayilar);
        Console.WriteLine($"Reverse   : {string.Join(", ", sayilar)}");

        // IndexOf: ilk bulunduğu indeks, yoksa -1
        int indeks = Array.IndexOf(sayilar, 19);
        Console.WriteLine($"IndexOf(19): {indeks}");
        Console.WriteLine($"IndexOf(100): {Array.IndexOf(sayilar, 100)}  ← -1 = yok");

        // BinarySearch: SADECE sıralı dizide doğru çalışır
        Array.Sort(sayilar);
        int bs = Array.BinarySearch(sayilar, 42);
        Console.WriteLine($"BinarySearch(42) (sıralı): {bs}");

        // Kopya almak: Sort kopyayı etkilemez
        int[] kopya = (int[])sayilar.Clone();
        Array.Sort(kopya);
        Array.Reverse(kopya);
        Console.WriteLine($"Orijinal  : {string.Join(", ", sayilar)}");
        Console.WriteLine($"Kopya     : {string.Join(", ", kopya)}");

        // Clear: aralığı sıfırlar
        int[] temizlenecek = { 1, 2, 3, 4, 5 };
        Array.Clear(temizlenecek, 1, 2);   // 1. indeksten 2 eleman
        Console.WriteLine($"Clear(1,2): {string.Join(", ", temizlenecek)}");

        Console.WriteLine();
        Konsol.Uyari("Sık hata: sıralanmamış dizide BinarySearch kullanmak → yanlış sonuç (hata vermez!).");
        Konsol.Bilgi("Sıralama indeksleri değiştirir; sıraladıktan sonra eski indekslere güvenmeyin.");
    }
}
