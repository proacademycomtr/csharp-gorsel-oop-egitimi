using Egitim.Ortak;

namespace Bolum04.Ornekler;

/// <summary>
/// IF / ELSE IF / ELSE
/// ===================
/// Koşullar YUKARIDAN AŞAĞIYA sırayla denenir; ilk doğru olan blok çalışır, diğerleri atlanır.
/// Bu yüzden sıralama önemlidir: en özel koşul en üstte olmalı.
/// </summary>
internal static class Ornek03_IfElse
{
    public static void Calistir()
    {
        Konsol.Baslik("Yaş kontrolü ve not harfi");

        int yas = Konsol.SayiOku("Yaş", 14, 0, 120);

        // Yaş grupları: sıralama yukarıdan aşağıya daraltılıyor.
        if (yas < 0)
        {
            Konsol.Hata("Yaş negatif olamaz.");
        }
        else if (yas < 6)
        {
            Console.WriteLine("Okul öncesi");
        }
        else if (yas < 11)
        {
            Console.WriteLine("İlkokul çağı");
        }
        else if (yas < 15)
        {
            Console.WriteLine("Ortaokul çağı");
        }
        else if (yas < 19)
        {
            Console.WriteLine("Lise çağı");
        }
        else
        {
            Console.WriteLine("Yetişkin");
        }

        // Not harfi: 90-100 A, 80-89 B, 70-79 C, 60-69 D, altı F
        int not = Konsol.SayiOku("Not (0-100)", 87, 0, 100);

        if (not >= 90) Console.WriteLine("Harf notu: A");
        else if (not >= 80) Console.WriteLine("Harf notu: B");
        else if (not >= 70) Console.WriteLine("Harf notu: C");
        else if (not >= 60) Console.WriteLine("Harf notu: D");
        else Console.WriteLine("Harf notu: F");

        // Blok parantezi olmadan tek satır da yazılabilir ama okunabilirlik için önerilmez.
        if (not < 50)
            Konsol.Uyari("Telafi sınavına girmelisiniz.");

        Console.WriteLine();
        Konsol.Bilgi("Sıralama kuralı: Not harfi örneğinde önce >= 90 yazdık; ters sıra yazsaydık herkes A alırdı.");
        Konsol.Uyari("Sık hata: if (x > 0);  ← noktalı virgül blok yerine geçer, kod her zaman çalışır.");
    }
}
