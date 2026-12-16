using Egitim.Ortak;

namespace Bolum04.Ornekler;

/// <summary>
/// SWITCH
/// ======
/// Çok seçenekli durumlar için if-else zincirinden daha okunurdur.
/// Klasik switch: case + break.
/// Switch expression (C# 8+): değer üretir, daha kısa.
/// </summary>
internal static class Ornek04_Switch
{
    public static void Calistir()
    {
        Konsol.Baslik("switch örnekleri");

        int gun = Konsol.SayiOku("Haftanın günü (1-7)", 3, 1, 7);

        string gunAdi;

        switch (gun)
        {
            case 1: gunAdi = "Pazartesi"; break;
            case 2: gunAdi = "Salı"; break;
            case 3: gunAdi = "Çarşamba"; break;
            case 4: gunAdi = "Perşembe"; break;
            case 5: gunAdi = "Cuma"; break;
            case 6: gunAdi = "Cumartesi"; break;
            case 7: gunAdi = "Pazar"; break;
            default: gunAdi = "Geçersiz"; break;
        }

        Console.WriteLine($"Gün: {gunAdi}");

        // Hafta sonu mu? Birden çok case aynı bloğa bağlanabilir.
        switch (gun)
        {
            case 6:
            case 7:
                Console.WriteLine("Hafta sonu! Dinlenme zamanı.");
                break;
            default:
                Console.WriteLine("Hafta içi: okul/çalışma günü.");
                break;
        }

        // Switch expression: hem kısa hem güvenli (tüm durumlar yazılıysa default gerekmez).
        string tur = gun switch
        {
            1 or 2 or 3 or 4 or 5 => "Hafta içi",
            6 or 7 => "Hafta sonu",
            _ => "Bilinmiyor"
        };
        Console.WriteLine($"switch expression → {tur}");

        Console.WriteLine();
        Konsol.Uyari("Sık hata: case içinde break unutmak (C# bunu derlemede yakalar).");
        Konsol.Bilgi("Kural: 2-3 seçenek → if; 4+ seçenek veya sabit değerler → switch.");
    }
}
