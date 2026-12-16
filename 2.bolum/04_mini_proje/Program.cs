using Egitim.Ortak;

// ============================================================
// MİNİ PROJE: HESAP MAKİNESİ (Konsol sürümü)
// ============================================================
// Amaç: "kutu → düğme → sonuç" akışını, hatalı girişe dayanıklı şekilde kurmak.
// Windows sürümü: Forms/HesapMakinesiForm.cs (README'ye bakın)
// ============================================================

Konsol.Basla("Mini Proje – Hesap Makinesi");
Konsol.Bilgi("İşlem seçin, iki sayı girin. Çıkmak için 0.");

while (true)
{
    Console.WriteLine();
    Console.WriteLine("  1) Topla   2) Çıkar   3) Çarp   4) Böl   0) Çıkış");
    int secim = Konsol.SayiOku("İşlem", 1, 0, 4);

    if (secim == 0)
    {
        Console.WriteLine("Görüşmek üzere!");
        break;
    }

    // Bölme için ondalık gerekebilir; bu yüzden double okuyoruz.
    double a = Konsol.OndalikOku("1. sayı", 10);
    double b = Konsol.OndalikOku("2. sayı", 3);

    double sonuc;

    switch (secim)
    {
        case 1:
            sonuc = a + b;   // örnek olarak yazıldı
            break;
        case 2:
            // TODO 1: çıkarma işlemini yazın (a - b)
            sonuc = 0;
            break;
        case 3:
            // TODO 2: çarpma işlemini yazın (a * b)
            sonuc = 0;
            break;
        case 4:
            // TODO 3: bölmede b == 0 kontrolü yapın; sıfırsa uyarı verip döngüye dönün.
            sonuc = 0;
            break;
        default:
            sonuc = 0;
            break;
    }

    Console.WriteLine($"Sonuç: {sonuc}");
    Konsol.Uyari("TODO'ları tamamlayınca bu satırı silin.");
}
