using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication1
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int n;

            //konsoldan n değerini okuyalım
            Console.Write("n:");
            n = Convert.ToInt32(Console.ReadLine());
            
            //yaz isimli metodu n defa çalıştıralım
            for(int i=1; i<=n; i++)
                yaz();

            Console.Read(); //bekle
        }

        //yaz isimli parametresiz metot
        static void yaz() 
        {
            Console.WriteLine("Merhaba");
        }
    }
}
