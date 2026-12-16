using System;
namespace istisnaException
{
    class Program
    {
        static void Main(string[] args)
        {
            int x = 5;
            int y = 0;

            try 
            {
                int z = x / y;
                Console.WriteLine(z);
            }

            catch(Exception e) 
            {
                Console.WriteLine("Hata:" + e.Message);
            }
        }
    }
}


