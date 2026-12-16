using System;
using System.IO;

namespace fileReadAllText
{
    class Program
    {
        static void Main(string[] args)
        {
            //okunacak dosya adresi
            string dosya = @"C:\test\yaz.txt";

            //dosya içeriğinin atanacağı değişken
            string okunan = "";

            //File sınıfı ile dosyadan okuma
            okunan = File.ReadAllText(dosya);

            //okunan metni konsola yaz
            Console.WriteLine(okunan);

            Console.WriteLine("İşlem tamamlandı...");
        }
    }
}
