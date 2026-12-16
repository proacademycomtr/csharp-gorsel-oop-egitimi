using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace metotNmerhaba
{
    class Program
    {
        static void Main(string[] args)
        {
            //ana program buradan başlıyor
            int n;
            
            //n değerini alalım
            Console.Write("n değeri:");
            n = Convert.ToInt32(Console.ReadLine());

            //yaz metodunu okunan n değeri ile çalıştıralım
            yaz(n);
            Console.Read();//bekle
        }

        static void yaz(int x) //yaz isimli parametreli metot
        {
            for(int i=1; i<=x;i++)
                Console.WriteLine("Merhaba");
        }
    }
}
