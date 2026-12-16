# Windows Forms — Kontroller ve Olaylar (yalnızca Windows)

`Form1.cs` + `Form1.Designer.cs` birlikte **tam** bir form oluşturur:
iki sayı kutusu, bir "Topla" düğmesi ve bir sonuç etiketi.

## Windows'ta deneme

1. Visual Studio → *Windows Forms App* (.NET 8) → ad: `Kontroller`.
2. `Form1.cs` ve `Form1.Designer.cs` içeriklerini buradaki dosyalarla değiştirin.
3. `F5`, iki sayı yazıp **Topla**'ya basın.

## Deneyin

- Kutulardan birine harf yazın: program çöküyor mu? (Bölüm 13'te bunu düzelteceğiz.)
- Düğmenin `Click` olayına **ikinci** bir metot bağlayın; ikisinin de çalıştığını görün.
- `btnTopla.Enabled = false;` satırını `Form1` yapıcısına ekleyin: düğme neden pasif?
