# Kurulum ve Çalıştırma Rehberi

Bu rehber, eğitimi kendi bilgisayarınızda çalıştırmak için gereken her şeyi anlatır.
**Windows, macOS ve Linux** için geçerlidir (Windows Forms hariç — aşağıya bakın).

---

## 1. .NET SDK kurulumu

Tek gereksinim **.NET SDK 8.0 veya üzeri**.

### Windows

1. <https://dotnet.microsoft.com/download> adresinden **.NET 8.0 SDK** indirin.
2. Kurulumu tamamlayın.
3. **Yeni** bir komut istemi (cmd) açın ve doğrulayın:

```bat
dotnet --version
```

### macOS

```bash
# Homebrew ile
brew install --cask dotnet-sdk

# veya resmî kurulum scripti (sudo gerekmez)
curl -fsSL https://dot.net/v1/dotnet-install.sh -o /tmp/dotnet-install.sh
bash /tmp/dotnet-install.sh --channel 8.0
```

`dotnet --version` komutu bir sürüm numarası yazdırmalı (ör. `8.0.404`).

### Linux (Ubuntu/Debian)

```bash
sudo apt update && sudo apt install -y dotnet-sdk-8.0
dotnet --version
```

---

## 2. Editör seçimi

| Editör | Kimin için? | Not |
|---|---|---|
| **Visual Studio 2022 Community** | Windows, form (WinForms) çalışacaklar | Ücretsiz. Form tasarımcısı burada. Kurulumda *.NET desktop development* iş yükünü seçin. |
| **Visual Studio Code** + C# Dev Kit | Her platform, hafif | `F5` ile çalıştırma, hata ayıklama destekler. |
| **JetBrains Rider** | Öğrenci/öğretmen (ücretsiz lisans) | Güçlü refactoring araçları. |
| **Sadece terminal** | Hızlı deneme | `dotnet run` yeterli. |

> Yeni başlayanlar için öneri: **Windows'ta Visual Studio 2022**, diğerlerinde **VS Code**.

---

## 3. Depoyu indirme

```bash
git clone https://github.com/proacademycomtr/csharp-gorsel-oop-egitimi.git
cd csharp-gorsel-oop-egitimi
```

Git yoksa: GitHub sayfasında **Code → Download ZIP**, sonra klasöre çıkartın.

---

## 4. Derleme ve çalıştırma

```bash
# Tümünü derle (ilk seferde 1-2 dakika sürer)
dotnet build Egitim.sln

# Tek bir bölümün örnekleri
dotnet run --project 1.bolum/01_ornekler
```

`dotnet run` çıktısı şöyle bir menü olmalı:

```
============================================================
  Bölüm 1 – Kurulum, IDE ve İlk Program
  C# ile Görsel ve Nesne Tabanlı Programlama
============================================================

Çalıştırmak istediğiniz örneği seçin:
  1) Merhaba Dünya
  2) Değişkenle selamlama
  0) Çıkış
Seçiminiz (boş = 0):
```

- Bir numara yazıp **Enter**'a basın.
- Örneklerde sorulan değerlerde **boş Enter** = varsayılan değer (ör. `5`).
- `0` ile menüden çıkılır.

---

## 5. Sık karşılaşılan sorunlar

| Belirti | Neden | Çözüm |
|---|---|---|
| `dotnet: command not found` | SDK kurulmamış veya PATH'te yok | SDK'yı kurun, terminali **kapatıp yeniden açın** |
| `error NETSDK1045: ... does not support targeting .NET 8.0` | Eski SDK | `dotnet --list-sdks` ile kontrol edin, 8.0+ kurun |
| Türkçe karakterler `ÅŸ`, `Ã¼` gibi görünüyor | Windows konsol kod sayfası | Programlar `Console.OutputEncoding = UTF8` yapıyor; eski cmd yerine **Windows Terminal** kullanın |
| `The project file ... was not found` | Yanlış klasördesiniz | Depo kökünde olduğunuzdan emin olun (`ls` ile `Egitim.sln` görünmeli) |
| `CS0246: 'Egitim' bulunamadı` | `Ortak` klasörü silinmiş/taşınmış | `Ortak/` klasörünü geri getirin; bölüm projeleri ona referans verir |
| Formlar derlenmiyor (`System.Windows.Forms` bulunamadı) | WinForms yalnızca Windows'ta çalışır | `Forms/` dosyaları derlemeye **dahil değildir**; Windows + `net8.0-windows` gerekir |
| Menü sürekli aynı sayıyı soruyor | Hatalı giriş | Uyarı mesajını okuyun; `12` gibi sadece rakam girin |

---

## 6. Windows Forms (yalnızca Windows)

`Forms/` klasöründeki dosyalar tam form kodlarıdır:

1. Visual Studio → **Create new project** → *Windows Forms App* (.NET 8).
2. Proje adı: ör. `IlkForm`.
3. `Form1.cs` ve `Form1.Designer.cs` dosyalarının içeriğini, ilgili örnekteki dosyalarla değiştirin.
4. `F5` ile çalıştırın.

> macOS/Linux'ta WinForms **çalışmaz** (Microsoft desteklemiyor).
> Bu durumda aynı bölümün konsol örneğini çalıştırın; olay (event) mantığı orada da gösterilir.

Alternatif: **Avalonia** veya **MAUI** ile çapraz platform arayüz yapılabilir; bu eğitimde
kavramları sade tutmak için WinForms tercih edildi.

---

## 7. Depoyu güncel tutma

```bash
git pull
dotnet build Egitim.sln
```

Değişikliklerinizi denemek için kendi dalınızı açın:

```bash
git checkout -b benim-cozumlerim
```
