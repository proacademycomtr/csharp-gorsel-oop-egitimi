using Egitim.Ortak;

namespace Bolum03.Ornekler;

/// <summary>
/// VERİ TİPLERİ
/// ============
/// Tip = kutunun şekli. Kutunun şekli, içine ne koyabileceğinizi belirler.
/// Doğru tip seçmek: daha az hata + daha az bellek.
/// </summary>
internal static class Ornek01_VeriTipleri
{
    public static void Calistir()
    {
        Konsol.Baslik("Tipler ve sınırları");

        int yas = 12;                  // tam sayı
        long nufus = 85_000_000L;      // "L" son eki: bu bir long
        double boy = 1.52;             // ondalıklı ölçü
        decimal fiyat = 19.90m;        // para → "m" son eki ZORUNLU
        bool ogrenciMi = true;
        char sube = 'A';               // tek tırnak!
        string ad = "Ayşe";            // çift tırnak!

        Console.WriteLine($"ad={ad} yas={yas} boy={boy} fiyat={fiyat} öğrenci={ogrenciMi} şube={sube}");
        Console.WriteLine($"nüfus={nufus:N0}");   // N0: binlik ayraçlı yazım

        Console.WriteLine();
        Console.WriteLine($"int en küçük: {int.MinValue}");
        Console.WriteLine($"int en büyük : {int.MaxValue}");

        // TAŞMA (overflow): sınırı aşınca değer "başa döner". Bu sessiz bir hatadır!
        int buyuk = int.MaxValue;
        int tasmis = unchecked(buyuk + 1);
        Console.WriteLine($"int.MaxValue + 1 = {tasmis}  ← dikkat: negatife döndü");

        // var: tipi derleyici bulur. Tip yine bellidir, sadece yazmıyoruz.
        var sehir = "Ankara";          // string
        var puan = 95;                 // int
        Console.WriteLine($"var örnekleri: {sehir} ({sehir.GetType().Name}), {puan} ({puan.GetType().Name})");

        Console.WriteLine();
        Konsol.Bilgi("Para hesabında double değil decimal kullanın:");
        double d = 0.1 + 0.2;
        decimal m = 0.1m + 0.2m;
        Console.WriteLine($"  double : 0.1 + 0.2 = {d}   ← tam 0.3 değil!");
        Console.WriteLine($"  decimal: 0.1 + 0.2 = {m}");
        Konsol.Uyari("Kural: para → decimal, ölçü → double, sayım → int, metin → string.");
    }
}
