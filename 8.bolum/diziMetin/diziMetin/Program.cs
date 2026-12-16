using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace diziMetin
{
    class Program
    {
        static void Main(string[] args)
        {
            //konsoldan bir değer/metin okuyalım
            Console.Write("metin giriniz:");
            string metin = Console.ReadLine();

            //alınan metni büyük harfe çevirelim
            metin = metin.ToUpper();

            //metni ekrana yazdıralım
            for(int i=0; i<=metin.Length; i++)
                Console.WriteLine(metin.Substring(0,i));

            Console.ReadLine();//bekle
        }
    }
}
