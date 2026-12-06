using Bolum01.Ornekler;
using Egitim.Ortak;

// Bu dosya yalnızca "hangi örnekler var?" sorusunu cevaplar.
// Menü mantığı Ortak/Sunum.cs içindedir.
Sunum.Calistir(
    "Bölüm 1 – Kurulum, IDE ve İlk Program",
    ("01 - Merhaba Dünya", Ornek01_MerhabaDunya.Calistir),
    ("02 - Değişkenle selamlama", Ornek02_DegiskenleSelamlama.Calistir),
    ("03 - Write / WriteLine ve kaçış karakterleri", Ornek03_YazdirmaFarklari.Calistir),
    ("04 - Olay (event) mantığına ilk bakış", Ornek04_OlaySimulasyonu.Calistir));
