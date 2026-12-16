using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mathkarekok
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            double sayi,karekok;
           
            //konsoldan değeri okuyalım
            Console.Write("sayı giriniz:");
            sayi = Convert.ToInt32(Console.ReadLine());

            //alınan sayının karekökünü hesaplayalım
            karekok = Math.Sqrt(sayi);
           
            //hiç yukarıdaki hesaplamayı yapmadan 
            //karekökü aşağıdaki gibi de yazdırabiliriz
            Console.Write("sayı=" + sayi + " karekök=" + Math.Sqrt(sayi));

            //pencereyi kapatma
            Console.ReadLine();
        }
    }
}
