using Egitim.Ortak;

namespace Bolum15.Ornekler;

/// <summary>
/// STACK (YIĞIN) VE QUEUE (KUYRUK)
/// ================================
/// Stack: LIFO — son giren ilk çıkar. Geri al (undo), parantez kontrolü, tarayıcı geçmişi.
/// Queue: FIFO — ilk giren ilk çıkar. Yazıcı kuyruğu, bilet sırası, mesaj işleme.
///
/// İkisinde de boşken Pop/Dequeue hata verir → önce Count kontrolü.
/// </summary>
internal static class Ornek04_StackVeQueue
{
    public static void Calistir()
    {
        Konsol.Baslik("Stack ve Queue");

        // --- STACK: geri al ---
        var gecmis = new Stack<string>();
        gecmis.Push("yazı yazıldı");
        gecmis.Push("kalın yapıldı");
        gecmis.Push("renk değiştirildi");

        Console.WriteLine($"Yığın ({gecmis.Count}): {string.Join(" | ", gecmis)}");
        Console.WriteLine($"En üst (Peek): {gecmis.Peek()}");

        while (gecmis.Count > 0)
            Console.WriteLine($"  Geri al → {gecmis.Pop()}");

        Console.WriteLine($"Boş mu? {gecmis.Count == 0} · Pop denemek hata verir.");

        // --- STACK: parantez kontrolü ---
        Console.WriteLine();
        foreach (string metin in new[] { "([]{})", "([)]", "(((" })
            Console.WriteLine($"  '{metin}' → {(ParantezlerDengeliMi(metin) ? "dengeli" : "HATALI")}");

        // --- QUEUE: yazıcı kuyruğu ---
        Console.WriteLine();
        var yaziciKuyrugu = new Queue<string>();
        yaziciKuyrugu.Enqueue("rapor.pdf");
        yaziciKuyrugu.Enqueue("özgeçmiş.docx");
        yaziciKuyrugu.Enqueue("foto.jpg");

        Console.WriteLine($"Kuyruk ({yaziciKuyrugu.Count}): {string.Join(" | ", yaziciKuyrugu)}");
        Console.WriteLine($"Sıradaki: {yaziciKuyrugu.Peek()}");

        while (yaziciKuyrugu.Count > 0)
            Console.WriteLine($"  Yazdırılıyor: {yaziciKuyrugu.Dequeue()}");

        Console.WriteLine();
        Konsol.Bilgi("Stack = geri al / özyineleme; Queue = sırayla işleme. Yanlış seçim mantık hatası üretir.");
        Konsol.Uyari("Sık hata: boş Stack/Queue üzerinde Pop/Dequeue → InvalidOperationException.");
        Konsol.Bilgi("Stack<T> ve Queue<T> generic: hangi tipi koyarsanız onu döndürür, cast gerekmez.");
    }

    /// <summary>Klasik yığın algoritması: açılan parantezi yığına at, kapanışta eşleştir.</summary>
    private static bool ParantezlerDengeliMi(string metin)
    {
        var yigin = new Stack<char>();

        foreach (char c in metin)
        {
            if (c is '(' or '[' or '{') yigin.Push(c);
            else if (c is ')' or ']' or '}')
            {
                if (yigin.Count == 0) return false;
                char acilan = yigin.Pop();
                if (!EslesiyorMu(acilan, c)) return false;
            }
        }

        return yigin.Count == 0;
    }

    private static bool EslesiyorMu(char acilan, char kapanan) =>
        (acilan, kapanan) is ('(', ')') or ('[', ']') or ('{', '}');
}
