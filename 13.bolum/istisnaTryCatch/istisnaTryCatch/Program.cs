using System;
namespace istisnaTryCatch
{
    class Program
    {
        static void Main(string[] args)
        {
            try 
            {
                int x = 1, y = 0;  
                Console.WriteLine(x / y);    
            }

            catch(Exception e)
            {
                Console.WriteLine(e);
            }
        }
    }
}


