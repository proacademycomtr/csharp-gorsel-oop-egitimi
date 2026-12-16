using System;
using System.IO;

namespace uygulamaFileStreamStreamWriter
{
    class Program
    {
        static void Main(string[] args)
        {
            //çalışacağımız dosya
            string dosya = @"C:\uygulama\test.txt";

            //okunacak veri
            Console.Write("Adınızı giriniz:");
            string ad = Console.ReadLine();

            //istisna ihtimaline karşı try bloğu
            try
            {
                //dosyayı açalım
                FileStream f = new FileStream(dosya, FileMode.Open);

                //StreamWriter nesnesini oluşturalım
                StreamWriter sw = new StreamWriter(f);

                //konsoldan okunan veriyi yazalım
                sw.Write(ad);

                //dosyayı kapatalım
                sw.Close();
                
                //işlemin bittiğini bildirelim
                Console.WriteLine("Dosyaya yazma işlemi bitti!");
            }

            catch(IOException ex)
            {
                Console.WriteLine("Hata:" + ex.Message);
            }
        }
    }
}



