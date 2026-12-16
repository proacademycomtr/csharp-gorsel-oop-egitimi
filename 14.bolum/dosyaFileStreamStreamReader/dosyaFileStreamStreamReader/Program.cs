using System;
using System.IO;

namespace dosyaFileStreamStreamReader
{
    class Program
    {
        static void Main(string[] args)
        {
            //okuma yapılacak dosya
            string dosya = @"C:\deneme\uygulama.txt";

            //okunan verilerin atanacağı değişken
            string okunan = "";

            //dosyayı açalım
            FileStream f = new FileStream(dosya, FileMode.Open);

            //Açılan dosya için StreamReader nesnemizi oluşturalım
            StreamReader sr = new StreamReader(f);

            //dosyadaki tüm veriyi oku ve "okunan" değişkenine ata
            okunan=sr.ReadToEnd();

            //"okunan" değişkenini yaz
            Console.WriteLine(okunan);
        }
    }
}


