using System;
using System.IO;

namespace fileWriteAllText
{
    class Program
    {
        static void Main(string[] args)
        {
            //dosya adresi
            string dosya = @"C:\uygulama\test.txt";
            
            //yazdırılacak olan metin
            string metin = "Fahrettin Erdinç";
            
            //File sınıfı ile dosyaya yazdırma
            File.WriteAllText(dosya,metin);

            Console.WriteLine("İşlem tamamlandı...");
        }
    }
}
