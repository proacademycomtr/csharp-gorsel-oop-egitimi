using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lokalDegisken
{
    class Program
    {
        static void Main(string[] args)
        {
            //local (yerel) değişkenler
            int s1 = 5, s2 = 10, top = 0;
            top = s1 + s2;

        }

        static int hesapla()
        { 
        //Main()'deki yerel değişkenler
            top = s1 + s2;
            return top;
        }
    }
}
