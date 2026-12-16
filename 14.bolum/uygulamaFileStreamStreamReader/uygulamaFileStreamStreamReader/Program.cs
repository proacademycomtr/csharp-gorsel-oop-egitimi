using System;
using System.IO;

namespace uygulamaFileStreamStreamReader
{
    class Program
    {
        static void Main(string[] args)
        {
            //dosya adresi
            string dosya = @"C:\uygulama\test.txt";

            //okunan verilerin atanacağı değişken
            string okunan = "";

            //istisna olmasına karşın try-catch bloğu
            try
            {
                //dosyayı açalım
                FileStream f = new FileStream(dosya, FileMode.Open);

                //açılan dosya için StreamReader nesnesi tanımlayalım
                StreamReader sr = new StreamReader(f);

                //açılan dosyadaki veriyi oku ve "okunan" değişkenine ata
                okunan = sr.ReadLine();

                //okunan veriyi konsola yaz
                Console.WriteLine(okunan);

                //dosyayı kapat
                sr.Close();
            }

            catch(IOException e)
            {
                Console.WriteLine("Hata:" + e.Message);
            }
        }
    }
}





