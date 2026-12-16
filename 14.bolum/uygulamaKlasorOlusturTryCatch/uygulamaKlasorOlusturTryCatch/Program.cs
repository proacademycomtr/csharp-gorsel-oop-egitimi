using System;
using System.IO;

namespace uygulamaKlasorOlusturTryCatch
{
    class Program
    {
        static void Main(string[] args)
        {
            //klasör ve adresi    
            string klasor = @"C:\uygulama";

            //istisna olma ihtimaline karşı try bloğu
            try 
            {
                //klasörü oluşturalım    
                Directory.CreateDirectory(klasor);

                //Klasör oluştuysa bilgi verelim
                Console.WriteLine("Klasör oluşturuldu...");
            }

            //istisnanın yakalanması ve mesaj
            catch(IOException ex)
            {
                Console.WriteLine("Hata:" + ex.Message);
            }
        }
    }
}





