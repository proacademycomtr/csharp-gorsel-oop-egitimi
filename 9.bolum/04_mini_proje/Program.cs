using Egitim.Ortak;

// ============================================================
// MİNİ PROJE: ALGORİTMA LABORATUVARI
// ============================================================
Konsol.Basla("Mini Proje – Algoritma Laboratuvarı");

int[] dizi = { 42, 7, 19, 3, 88, 55, 12, 64, 27, 33 };

while (true)
{
    Console.WriteLine();
    Console.WriteLine("  1) Diziyi göster      2) Doğrusal arama");
    Console.WriteLine("  3) İkili arama        4) Bubble sort");
    Console.WriteLine("  5) Asal sayılar       6) 10'luk → 2'lik");
    Console.WriteLine("  0) Çıkış");

    int secim = Konsol.SayiOku("Seçiminiz", 0, 0, 6);
    if (secim == 0) break;

    switch (secim)
    {
        case 1:
            Console.WriteLine($"Dizi: {string.Join(", ", dizi)}");
            break;

        case 2:
        {
            int hedef = Konsol.SayiOku("Aranacak", 27);
            int adim = 0;
            int bulunan = -1;
            for (int i = 0; i < dizi.Length; i++)
            {
                adim++;
                if (dizi[i] == hedef) { bulunan = i; break; }
            }
            Console.WriteLine(bulunan >= 0 ? $"Bulundu: {bulunan} ({adim} adım)" : $"Yok ({adim} adım)");
            break;
        }

        case 3:
            // TODO 1: İkili aramayı yazın. ÖNEMLİ: diziyi önce sıralamanız gerekir!
            //         Sıralamadan ikili arama yaparsanız yanlış sonuç alırsınız.
            Console.WriteLine("[İkili arama henüz yapılmadı]");
            break;

        case 4:
            // TODO 2: Bubble sort yazın. Sıralanmış diziyi yazdırın.
            //         Dizi kalıcı olarak değişecek (referans tip).
            Console.WriteLine("[Sıralama henüz yapılmadı]");
            break;

        case 5:
            // TODO 3: n'e kadar asalları kalburla bulun ve sayısını yazdırın.
            Console.WriteLine("[Asal sayılar henüz yapılmadı]");
            break;

        case 6:
            // TODO 4: Sayıyı 2'lik sisteme çevirin (Convert.ToString(sayi, 2)).
            Console.WriteLine("[Dönüşüm henüz yapılmadı]");
            break;
    }
}
