using System;
using System.IO;
namespace DirectoryGetFiles
{
    class Program
    {
        static void Main(string[] args)
        {
            //aranan klasör    
            string klasor = @"C:\Windows";

            //eğer klasor varsa
            if(Directory.Exists(klasor)) 
            {
                //klasör içindeki dosyaları diziye ata    
                string[] dosyalar = Directory.GetFiles(klasor);

                //dizi elemanları yaz
                foreach (string dosya in dosyalar)
                    Console.WriteLine(dosya);
            }

        }
    }
}


