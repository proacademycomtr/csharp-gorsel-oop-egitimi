using System;
using System.IO;
namespace dosyaFileStreamStreamWriter
{
    class Program
    {
        static void Main(string[] args)
        {
            //çalışacağımız dosya
            string dosya = @"C:\deneme\uygulama.txt";

            //dosyaya yazacağımız değişken ve değeri
            string yaz = "Merhaba Zeynep!!!"; 

            //FileStream ile dosyayı açalım
            FileStream f = new FileStream(dosya, FileMode.Append, FileAccess.Write, FileShare.Write);

            //StreamWriter nesnesi oluşturalım
            StreamWriter sw = new StreamWriter(f);

            //değişken değerini dosyaya yazıp dosyayı kapatalım
            sw.Write(yaz);
            sw.Close();

            //İşlemin bittiğini bildirelim
            Console.WriteLine("Yazma işlemi tamamlandı...");
        }
    }
}


