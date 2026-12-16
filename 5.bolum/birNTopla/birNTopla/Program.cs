using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace birNTopla
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int s, n, top=0;
            //n değerini alalım
            Console.Write("n değeri:");
            n = Convert.ToInt32(Console.ReadLine());

            //--------------------------
            //programı for ile yapalım
            for (s = 1; s <= n; s++)
                top = top + s;
            Console.WriteLine("for ile toplam="+top);

            //---------------------------
            //programı while ile yapalım
            top = 0;
            s = 1;
            while (s <= n)
            {
                top = top + s;
                s++;
            }
            Console.WriteLine("while ile toplam="+top);
            
            Console.ReadLine();//bekle
        }
    }
}
