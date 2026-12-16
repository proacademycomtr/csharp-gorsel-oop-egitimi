using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace @object
{
    class Program
    {
        static void Main(string[] args)
        {
            //nesne türünde değişken
            object x;

            x = 1;
            Console.WriteLine(x);

            x = 3.14;
            Console.WriteLine(x);

            x = 'a';
            Console.WriteLine(x);

            x = "ali";
            Console.WriteLine(x);

            x = true;
            Console.WriteLine(x);
        }
    }
}
