using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NSayiOrt
{
    class Program
    {
        static void Main(string[] args)
        {
            //değişkenleri tanımlayalım
            int s, n, sayi, top = 0;
            //n değerini okuyalım
            Console.Write("n değeri:");
            n = Convert.ToInt32(Console.ReadLine());
            //-------------------------------------------
            //programı for ile yapalım
            for (s = 1; s <= n; s++)
            {
                Console.Write(s + ". sayı:");
                sayi = Convert.ToInt32(Console.ReadLine());
                top = top + sayi;
            }
            Console.WriteLine("for_ortalama=" + top / n);
            //-------------------------------------------
            //programı while ile yapalım
            s=1;
            top = 0;
            while (s <= n)
            {
                Console.Write(s + ". sayı:");
                sayi = Convert.ToInt32(Console.ReadLine());
                top = top + sayi;
                s++;
            }
            Console.WriteLine("while_ortalama=" + top / n);
            Console.ReadLine();
        }
    }
}
