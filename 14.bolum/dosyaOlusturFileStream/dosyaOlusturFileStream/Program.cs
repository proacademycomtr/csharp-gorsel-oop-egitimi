using System;
using System.IO;

namespace dosyaOlusturFileStream
{
    class Program
    {
        static void Main(string[] args)
        {
            //dosya adresi
            string dosya = @"C:\uygulama\test.txt";

            //istisna olma ihtimaline karşın try bloğu
            try
            {
                //dosyayı oluşturalım
                FileStream f = new FileStream(dosya, FileMode.Create);

                //dosyanın oluşturulduğunu bildirelim
                Console.Write("Dosya oluşturuldu...");
            }

            //istisna oluşursa kullanıcıya bilgi verelim
            catch(IOException e)
            {
                Console.WriteLine("Hata oluştu:" + e.Message);
            }
        }
    }
}



