using System.Collections;
using Egitim.Ortak;

namespace Bolum03.Ornekler;

/// <summary>
/// BOXING / UNBOXING
/// =================
/// C# iki tür tip ailesi vardır:
///   Değer tipleri   (int, double, bool, char, struct)  → değerin kendisini taşır
///   Referans tipleri(string, class, dizi, List)        → bellekteki adresi taşır
///
/// Bir değer tipini object (referans) kutusuna koyarsanız değer "kutulanır" (boxing).
/// Geri alırken türüne geri çevirmek gerekir (unboxing) ve yanlış tür → InvalidCastException.
///
/// NEDEN ÖNEMLİ? Eski koleksiyonlar (ArrayList) her şeyi object tutar; bugün List<int> kullanırız.
/// </summary>
internal static class Ornek04_BoxingUnboxing
{
    public static void Calistir()
    {
        Konsol.Baslik("Kutuya koyma (boxing)");

        int sayi = 42;

        object kutu = sayi;          // BOXING: int değeri object kutusuna kondu
        int geri = (int)kutu;        // UNBOXING: türünü söyleyerek geri aldık
        Console.WriteLine($"kutu={kutu}, geri={geri}");

        try
        {
            // Yanlış türle unboxing → istisna
            double hatali = (double)kutu;
            Console.WriteLine(hatali);
        }
        catch (InvalidCastException)
        {
            Console.WriteLine("Yanlış türle unboxing → InvalidCastException (yakalandı)");
        }

        // Eski usul koleksiyon: her şey object → her okumada cast gerekir.
        ArrayList eskiListe = new ArrayList();
        eskiListe.Add(1);
        eskiListe.Add("iki");       // tür kontrolü YOK, hata çalışma anında çıkar

        Console.WriteLine($"Eski liste elemanı: {eskiListe[1]} (türü: {eskiListe[1].GetType().Name})");

        Console.WriteLine();
        Konsol.Bilgi("Modern çözüm: List<int> (Bölüm 15). Tür kontrolünü derleyici yapar.");
        Konsol.Uyari("Günlük işlerde boxing'den kaçının: gereksiz kopya ve yavaşlık demektir.");
    }
}
