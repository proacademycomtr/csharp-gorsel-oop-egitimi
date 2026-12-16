using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1nYaz
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int s = 0, n;
            //n değerini alalım
            Console.Write("n değeri:");
            n = Convert.ToInt32(Console.ReadLine());
            
            //--------------------------
            //programı for ile yapalım
            for (s = 1; s <= n; s++)
                Console.WriteLine(s);
            
            //---------------------------
            //programı while ile yapalım
            s = 1;
            while(s<=n)
            {
                Console.WriteLine(s);
                s++;
            }
            
            Console.ReadLine();//bekle
        }
    }
}
