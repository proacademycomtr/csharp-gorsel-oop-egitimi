using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nDefaMerhaba
{
    class Program
    {
        static void Main(string[] args)
        {
            //programı if ile yapalım
            int s = 1; //sayaç
        yaz:
            Console.WriteLine("merhaba");
            s = s + 1;
            if (s <= 5) goto yaz;

            Console.WriteLine();//boş satır
            //------------------------------
            //programı for ile yapalım
            for (s = 1; s <= 5; s++)
                Console.WriteLine("merhaba");

            Console.WriteLine();//boş satır
            //-------------------------------
            //programı while ile yapalım
            s = 1;
            while (s <= 5)
            {
                Console.WriteLine("merhaba");
                s++;
            }

            Console.ReadLine(); //bekle
        }
    }
}
