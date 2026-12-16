# Bölüm 11 — Kalıtım, Polimorfizm, Soyutlama, Arayüz

**Süre:** 6 ders saati · **Ön koşul:** Bölüm 10 (sınıf, kapsülleme)

> Bir `Kedi` **bir** `Hayvan`'dır. Bir `Daire` **bir** `Sekil`'dir. Kalıtım "is-a" ilişkisidir.
> `BankaHesabi` ve `KrediKarti` **bir** `IOdenebilir`'dir — arayüz "yapabilir" ilişkisidir.

## Öğrenme hedefleri

- `:` ile kalıtım kurar, `base(...)` ile üst sınıfın yapıcısını çağırır.
- `virtual` / `override` ile davranışı alt sınıfta değiştirir.
- `abstract` sınıf ve `abstract` üye ile "yarım kalıp" tasarlar.
- Taban türden (`Sekil`, `Hayvan`) çağırıp alt sınıfın davranışının çalışmasını (**polimorfizm**) açıklar.
- `interface` ile sözleşme tanımlar, bir sınıfa birden çok arayüz uygular.
- `sealed`, `is`/`as`, `override`/`new` farklarını bilir.

## Adım adım ders akışı

| Dk | Adım | Ne yapılır? |
|---|---|---|
| 0-45 | Kalıtım | **01**: `Calisan` → `Yonetici`, `base` yapıcı |
| 45-85 | virtual/override | **02**: `Hayvan.Ses()` ve alt sınıflar |
| 85-120 | abstract | **03**: `Sekil.Alan` zorunlu |
| 120-160 | Polimorfizm | **04**: `List<Sekil>` tek döngü |
| 160-195 | interface | **05**: iki arayüz, tek sınıf |
| 195-230 | Alıştırmalar | `02_alistirmalar` |
| 230-290 | Çözüm + mini proje | `03_cozumler`, Şekil Stüdyosu |
| 290-300 | Kapanış | "Kalıtım mı, kompozisyon mu?" tartışması |

## Kavram özeti

```csharp
// SOYUT TABAN: doğrudan new'lenemez, ortak davranışı taşır
public abstract class Sekil
{
    public string Ad { get; }
    protected Sekil(string ad) => Ad = ad;

    public abstract double Alan();        // alt sınıf YAZMAK ZORUNDA
    public virtual string Tanit() => $"{Ad}: {Alan():N2}"; // isterse değiştirir
}

public class Daire : Sekil
{
    private readonly double _r;
    public Daire(double r) : base("Daire") => _r = r;   // base(...) şart
    public override double Alan() => Math.PI * _r * _r;
    public override string Tanit() => base.Tanit() + " br²";
}

Sekil s = new Daire(3);   // taban türden referans
Console.WriteLine(s.Tanit());  // → Daire'nin sürümü çalışır (polimorfizm)
```

| Kavram | Anahtar kelime | Ne zaman? |
|---|---|---|
| Kalıtım | `class Kedi : Hayvan` | "Kedi bir hayvandır" |
| Üst yapıcı | `: base(ad)` | Alt sınıfın yapıcısında |
| Değiştirilebilir metot | `virtual` / `override` | Varsayılan davranış var, alt sınıf değiştirebilir |
| Zorunlu üye | `abstract` | Davranış alt sınıfa bırakılır |
| Sözleşme | `interface` | İlişkili olmayan sınıflar aynı yeteneği kazanır |
| Devamı yasak | `sealed` | Sınıf/metot miras alınamaz |
| Tür kontrolü | `is`, `as`, `switch` pattern | Listede karışık nesneler |

**Sık hatalar**
- `override` yazmayı unutmak → yeni metot sanılır, polimorfizm çalışmaz (uyarı: CS0114).
- Alt sınıf yapıcısında `base(...)` çağırmamak → derleme hatası (uygun yapıcı yok).
- `abstract` metodu gövdesiz bırakıp `virtual` sanmak.
- Arayüzde sadece imza olduğunu unutup alan/kod yazmaya çalışmak (C# 8+ default metot var ama başlangıçta kullanmayın).
- Kalıtımı "kod tekrarını önlemek" için her yere uygulamak; ilişki "is-a" değilse **kompozisyon** kullanın.

## Dosya haritası

| Yol | İçerik |
|---|---|
| `01_ornekler/Ornek01_Kalitim.cs` | Kalıtım, `base`, `protected` |
| `01_ornekler/Ornek02_VirtualOverride.cs` | `virtual`/`override`, `base.Ses()` |
| `01_ornekler/Ornek03_SoyutSinifAbstract.cs` | `abstract` sınıf/üye |
| `01_ornekler/Ornek04_Polimorfizm.cs` | Taban tür listesi, `is`/`switch` |
| `01_ornekler/Ornek05_ArayuzInterface.cs` | İki arayüz, tek sınıf |
| `01_ornekler/Forms/` | Şekil çizim formu (Windows) |

## Mini proje: Şekil Stüdyosu

`Sekil` soyut sınıfı + `Daire`, `Dikdortgen`, `Ucgen`; toplam alan, en büyük şekil,
tür raporu. Konsol menüsü + form.
Yönerge: [`04_mini_proje/README.md`](04_mini_proje/README.md)

⬅️ [Bölüm 10](../10.bolum/README.md) · ➡️ [Bölüm 12 — struct, enum ve değer tipleri](../12.bolum/README.md)
