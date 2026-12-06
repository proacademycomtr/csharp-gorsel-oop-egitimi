# Windows Forms — İlk Form (yalnızca Windows)

Bu klasördeki dosyalar **tam** bir Windows Forms formudur, ancak bilerek derlemeye
dahil edilmemiştir: WinForms yalnızca Windows'ta çalışır ve `net8.0-windows` hedefi ister.

## Windows'ta deneme adımları

1. Visual Studio 2022 → **Create new project** → *Windows Forms App* (.NET 8).
2. Proje adı: `IlkForm`.
3. `Form1.cs` içeriğini buradaki `Form1.cs` ile değiştirin.
4. `Form1.Designer.cs` içeriğini buradaki dosyayla değiştirin.
5. `F5`.

Ekranda bir etiket ve bir düğme görürsünüz. Düğmeye basınca etiket değişir.
**Dikkat:** `Form1.cs` içindeki `btnSelam_Click` metodu, Bölüm 1'deki "olay" fikrinin
gerçek karşılığıdır.
