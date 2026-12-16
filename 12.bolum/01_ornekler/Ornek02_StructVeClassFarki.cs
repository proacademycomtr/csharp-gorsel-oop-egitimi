using Egitim.Ortak;

namespace Bolum12.Ornekler;

/// <summary>
/// DEĞER TİPİ vs REFERANS TİPİ
/// ===========================
/// struct  → değişkenin içinde VERİNİN KENDİSİ durur. Atama = kopya.
/// class   → değişkenin içinde ADRES durur. Atama = aynı nesneye ikinci isim.
///
/// Bu fark, "neden arkadaşımın listesini değiştirdim?" hatalarının kaynağıdır.
/// </summary>
internal static class Ornek02_StructVeClassFarki
{
    public static void Calistir()
    {
        Konsol.Baslik("struct vs class");

        // --- struct: kopya ---
        KonumStruct s1 = new KonumStruct(1, 1);
        KonumStruct s2 = s1;
        s2.X = 99;
        Console.WriteLine($"struct → s1 = {s1}, s2 = {s2}  (bağımsız)");

        // --- class: aynı nesne ---
        KonumClass c1 = new KonumClass(1, 1);
        KonumClass c2 = c1;
        c2.X = 99;
        Console.WriteLine($"class  → c1 = {c1}, c2 = {c2}  (aynı nesne!)");

        // --- metoda geçirme: struct kopya, class referans ---
        Console.WriteLine();
        KonumStruct s3 = new KonumStruct(5, 5);
        StructDegistir(s3);
        Console.WriteLine($"struct metottan sonra: {s3}  ← değişmedi (kopya gitti)");

        KonumClass c3 = new KonumClass(5, 5);
        ClassDegistir(c3);
        Console.WriteLine($"class metottan sonra : {c3}  ← değişti (adres gitti)");

        // ref ile struct'ı yerinde değiştirmek
        StructRefDegistir(ref s3);
        Console.WriteLine($"ref ile struct       : {s3}  ← değişti");

        // --- null ---
        KonumClass bos = null;          // class: olur
        // KonumStruct bosStruct = null; // ← DERLEME HATASI: struct null olamaz
        KonumStruct? nullableStruct = null;  // Nullable<KonumStruct> ile olur
        Console.WriteLine($"class null: {(bos is null ? "evet" : "hayır")}, nullable struct null: {(nullableStruct is null ? "evet" : "hayır")}");

        Console.WriteLine();
        Konsol.Bilgi("Küçük veri (<= 2-3 alan) → struct. Kimliği olan, değişen, büyük nesne → class.");
        Konsol.Uyari("Sık hata: class nesnesini metoda gönderip değiştirmek 'yan etki'dir; belgeleyin veya saf metot yazın.");
    }

    private static void StructDegistir(KonumStruct k) => k.X = 100;
    private static void ClassDegistir(KonumClass k) => k.X = 100;
    private static void StructRefDegistir(ref KonumStruct k) => k.X = 100;
}

internal struct KonumStruct
{
    public KonumStruct(double x, double y) { X = x; Y = y; }
    public double X;
    public double Y;
    public override string ToString() => $"({X}, {Y})";
}

internal class KonumClass
{
    public KonumClass(double x, double y) { X = x; Y = y; }
    public double X { get; set; }
    public double Y { get; set; }
    public override string ToString() => $"({X}, {Y})";
}
