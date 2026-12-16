using System;
using System.IO;
namespace klasorExist
{
    class Program
    {
        static void Main(string[] args)
        {
            //aranan klasor
            string klasor = @"C:\Windows";
            
            //eğer klasor varsa
            if(Directory.Exists(klasor))
            {
                Console.WriteLine("Aranan klasör bulundu.");
                Console.WriteLine("Alt klasör listesi aşağıdadır:");

                //alt klasorleri diziye ata ve yazdır
                string[] altklasor = Directory.GetDirectories(klasor);
                foreach (string k in altklasor)
                    Console.WriteLine(k);
            }
        }
    }
}



