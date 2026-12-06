# Bölüm 1 — Kurulum, IDE ve İlk C# Programı

**Süre:** 3 ders saati · **Seviye:** Başlangıç · **Ön koşul:** Yok

> Bu bölümün amacı kod yazmak değil, **kod yazmayı öğrenebileceğin ortamı kurmak** ve
> ilk programın nasıl çalıştığını anlamaktır. Acele etmeyin; buradaki alışkanlıklar
> sonraki 14 bölümü kolaylaştırır.

## Öğrenme hedefleri

Bu bölümü bitirdiğinizde:

- .NET SDK ve bir editörü kurabilir, `dotnet --version` ile kontrol edebilirsiniz.
- Bir C# programının iskeletini (`using` → `namespace` → `class` → `Main`) açıklayabilirsiniz.
- `Console.WriteLine` / `Console.Write` farkını ve kaçış karakterlerini kullanabilirsiniz.
- Derleme hatası ile çalışma zamanı hatasını ayırt edebilirsiniz.
- Bir düğmenin tıklanmasının "olay (event)" olarak nasıl çalıştığını **kavramsal olarak** anlatabilirsiniz.

## Adım adım ders akışı

| Dk | Adım | Ne yapılır? |
|---|---|---|
| 0-15 | Kurulum | [KURULUM.md](../KURULUM.md) ile SDK + editör kurulumu, `dotnet --version` |
| 15-30 | İlk program | `01_ornekler` → menüden **01 - Merhaba Dünya**, kod satır satır okunur |
| 30-45 | Yazdırma | **02** ve **03** örnekleri; `Write`/`WriteLine`, `\n`, `\t`, `@"..."` |
| 45-60 | Hata okuma | Bilerek noktalı virgülü silin, derleyicinin mesajını birlikte okuyun |
| 60-80 | Olay mantığı | **04** örneği: düğme tıklaması = bir metoda "haber vermek" |
| 80-100 | Görsel karşılık | `01_ornekler/Forms` içindeki ilk formu Windows'ta deneyin (mümkünse) |
| 100-135 | Alıştırmalar | `02_alistirmalar` görevleri |
| 135-160 | Çözüm + proje | `03_cozumler` ile karşılaştırma, `04_mini_proje` başlangıcı |
| 160-180 | Kapanış | Mini projeyi çalıştırıp göster, ödev: kendi tanıtım ekranını genişlet |

## Kavram özeti

```csharp
using System;                 // 1) Hazır kütüphaneleri çağır

namespace IlkProgram         // 2) Kodun adresi (klasör gibi düşünün)
{
    class Program            // 3) Programın yaşadığı sınıf
    {
        static void Main()   // 4) Başlangıç noktası: program buradan başlar
        {
            Console.WriteLine("Merhaba!");   // 5) Ekrana yaz
        }
    }
}
```

- **Derleme (build):** Yazdığın kodu bilgisayarın anlayacağı hale çevirme. Hatalar burada çıkar (`CS1002 ; expected`).
- **Çalıştırma (run):** Programın gerçekten çalışması. Hatalar burada çıkarsa "çalışma zamanı hatası"dır.
- **Olay (event):** "Bir şey olduğunda haber ver." Düğmeye tıklanması bir olaydır; biz o olaya bir metot **bağlarız**.

## Dosya haritası

| Yol | İçerik |
|---|---|
| `01_ornekler/Ornek01_MerhabaDunya.cs` | En küçük program, satır satır açıklamalı |
| `01_ornekler/Ornek02_DegiskenleSelamlama.cs` | Değişken + metin birleştirme (bölüm 3'e köprü) |
| `01_ornekler/Ornek03_YazdirmaFarklari.cs` | `Write`/`WriteLine`, `\n \t \" \\`, `@""` |
| `01_ornekler/Ornek04_OlaySimulasyonu.cs` | Düğme tıklamasının `Action` ile simülasyonu |
| `01_ornekler/Forms/` | Windows Forms ilk form (yalnızca Windows, derlemeye dahil değil) |
| `02_alistirmalar/` | 5 görev + kod iskeleti |
| `03_cozumler/` | Açıklamalı çözümler |
| `04_mini_proje/` | **Kendini Tanıt** uygulaması |

## Çalıştırma

```bash
dotnet run --project 1.bolum/ilkprogram.csproj
dotnet run --project 1.bolum/01_ornekler
dotnet run --project 1.bolum/02_alistirmalar
dotnet run --project 1.bolum/03_cozumler
dotnet run --project 1.bolum/04_mini_proje
```

VS Code'da `ilkprogram.cs` dosyasını çalıştırmak için **Run and Debug** listesinden
**C#: ilkprogram.cs** yapılandırmasını seçin.

## Sık yapılan hatalar

1. **Noktalı virgülü unutmak** → `CS1002: ; expected`. C# her komutun sonunda `;` ister.
2. **Tırnakları karıştırmak** → `"Merhaba` yazarsanız derleyici satırın devamını arar. Çift tırnak iki tanedir.
3. **`main` yazmak** → C# büyük/küçük harfe duyarlıdır; `Main` olmalı.
4. **Yanlış klasörde `dotnet run`** → `Egitim.sln` görünen yerde olmalısınız.
5. **Programın hemen kapanması** → Çift tıklayarak çalıştırılan konsol uygulamaları işi bitince kapanır. Terminalden `dotnet run` kullanın.

## Mini proje: Kendini Tanıt

Konsolda çalışan, kullanıcıdan ad / yaş / ilgi alanı alıp düzenli bir "tanıtım kartı" yazdıran
küçük uygulama. Ayrıntılı yönerge ve değerlendirme ölçütleri: [`04_mini_proje/README.md`](04_mini_proje/README.md).

➡️ Sonraki bölüm: [Bölüm 2 — Proje Yapısı, Form ve Olay Mantığı](../2.bolum/README.md)
