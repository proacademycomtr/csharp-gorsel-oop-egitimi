namespace Bolum11.MiniProje;

/// <summary>
/// Şekilleri toplayan servis. Hiçbir yerde "şu türse şunu yap" yok:
/// tüm işler sanal metotlarla yapılır. Yeni şekil eklemek bu sınıfı değiştirmez.
/// </summary>
internal class SekilStudyo
{
    private readonly List<Sekil> _sekiller = new();

    public int Adet => _sekiller.Count;

    /// <summary>Arayüzler için salt okunur görünüm (dışarıdan değiştirilemez).</summary>
    public IReadOnlyList<Sekil> Sekiller => _sekiller;

    public void Ekle(Sekil sekil)
    {
        if (sekil is null) throw new ArgumentNullException(nameof(sekil));
        _sekiller.Add(sekil);
    }

    public void Temizle() => _sekiller.Clear();

    public void Listele()
    {
        Console.WriteLine($"--- Şekil Stüdyosu ({Adet} şekil) ---");
        if (Adet == 0)
        {
            Console.WriteLine("  (stüdyo boş — 1 ile şekil ekleyin)");
            return;
        }

        foreach (Sekil s in _sekiller)
            Console.WriteLine(s.Tanit());
    }

    public double ToplamAlan() => _sekiller.Sum(s => s.Alan());

    public Sekil EnBuyuk()
    {
        if (Adet == 0) return null;
        Sekil en = _sekiller[0];
        foreach (Sekil s in _sekiller)
            if (s.Alan() > en.Alan()) en = s;
        return en;
    }

    /// <summary>Tür adına göre sayım: GroupBy + çalışma anı türü.</summary>
    public string TurRaporu()
    {
        if (Adet == 0) return "  (kayıt yok)";

        var gruplar = _sekiller.GroupBy(s => s.GetType().Name)
                               .Select(g => $"{g.Key} {g.Count()}");
        return "  " + string.Join(" · ", gruplar);
    }
}
