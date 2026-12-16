using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algDiziTopla
{
    class Program
    {
        static void Main(string[] args)
        {
            //dizileri tanımlayalım
            int[] a = { 1, 2, 3, 4, 5 };
            int[] b = { 6, 7, 8, 9, 10 };
            int[] c = new int[5];

            //toplama işlemini yapalım
            for (int i = 0; i < 5; i++)
                c[i] = a[i] + b[i];

            //c dizisinin elemanlarını yazdıralım
            foreach (int eleman in c)
                Console.WriteLine(eleman);
            
            //bekle
            Console.ReadLine();
        }
    }
}
