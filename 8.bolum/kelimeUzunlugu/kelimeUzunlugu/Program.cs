using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kelimeUzunlugu
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            string kelime="";
            int uzunluk = 0;

            //konsoldan kelimeyi okuyalım
            Console.Write("kelime:");
            kelime = Console.ReadLine();

            //kelime uzunluğu
            uzunluk = kelime.Length;
            
            //kelime uzunluğunu yazalım
            Console.WriteLine("kelime uzunluğu=" + uzunluk);

            //veya
            Console.WriteLine("kelime uzunluğu=" + kelime.Length);

            Console.ReadLine();
        }
    }
}
