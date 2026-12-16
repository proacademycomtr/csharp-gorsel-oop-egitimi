using System;
namespace istisnaCokluCatch
{
    class Program
    {
        static void Main(string[] args)
        {
            try 
            {
                Console.Write("x:");
                int x = int.Parse(Console.ReadLine());
                Console.Write("y:");
                int y = int.Parse(Console.ReadLine());
                Console.WriteLine(x / y);
            }

            catch(DivideByZeroException ez)
            {
                Console.WriteLine("Hata:" + ez.Message);
            }

            catch(OverflowException eo)
            {
                Console.WriteLine("Hata:" + eo.Message);
            }
        }
    }
}



