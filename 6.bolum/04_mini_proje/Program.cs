using Egitim.Ortak;

// ============================================================
// MİNİ PROJE: METOT KÜTÜPHANESİ
// ============================================================
// Her işlem ayrı bir metot. Menü sadece "hangi metodu çağıracağım?" sorusunu sorar.
// Bu yapı, Bölüm 10'daki sınıf tasarımının hazırlığıdır.
// ============================================================

Konsol.Basla("Mini Proje – Metot Kütüphanesi");

while (true)
{
    Console.WriteLine();
    Console.WriteLine("  1) Kare alanı       2) Dikdörtgen alanı");
    Console.WriteLine("  3) Daire alanı      4) Faktöriyel");
    Console.WriteLine("  5) Asal mı?         6) Ortalama");
    Console.WriteLine("  0) Çıkış");

    int secim = Konsol.SayiOku("Seçiminiz", 0, 0, 6);
    if (secim == 0) break;

    switch (secim)
    {
        case 1:
            double kenar = Konsol.OndalikOku("Kenar", 5);
            Console.WriteLine($"Kare alanı: {KareAlani(kenar):0.00}");
            break;

        case 2:
            double en = Konsol.OndalikOku("En", 4);
            double boy = Konsol.OndalikOku("Boy", 6);
            Console.WriteLine($"Dikdörtgen alanı: {DikdortgenAlani(en, boy):0.00}");
            break;

        case 3:
            // TODO 1: DaireAlani metodu yazın ve burada çağırın (PI sabiti Bölüm 3'ten).
            Console.WriteLine("[Daire alanı henüz yapılmadı]");
            break;

        case 4:
            int n = Konsol.SayiOku("n", 5, 0, 20);
            Console.WriteLine($"{n}! = {Faktoriyel(n)}");
            break;

        case 5:
            // TODO 2: AsalMi metodu yazın ve sonucu yazdırın.
            Console.WriteLine("[Asal kontrolü henüz yapılmadı]");
            break;

        case 6:
            // TODO 3: Ortalama(params double[]) metodu yazın; kullanıcıdan 3 not alın.
            Console.WriteLine("[Ortalama henüz yapılmadı]");
            break;
    }
}

Console.WriteLine("Görüşmek üzere!");

// -------- Hazır metotlar --------

static double KareAlani(double kenar) => kenar * kenar;

static double DikdortgenAlani(double en, double boy) => en * boy;

static long Faktoriyel(int n)
{
    long sonuc = 1;
    for (int i = 2; i <= n; i++) sonuc *= i;
    return sonuc;
}
