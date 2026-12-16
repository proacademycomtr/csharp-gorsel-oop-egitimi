using System;

namespace sablonSinifYapici
{
    class Program
    {
        class Test<T>
        {
            T x;
            public Test(T val)
            {
                x = val;
            }
        }    

        static void Main(string[] args)
        {
        }
    }
}
