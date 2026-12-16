using System;
namespace unboxing
{
    class Program
    {
        static void Main(string[] args)
        {
            int x = 10;
            object y = x;
            int z=(int)y;
            Console.WriteLine("int:"+z);
            Console.WriteLine("object:" + y);
        }
    }
}
