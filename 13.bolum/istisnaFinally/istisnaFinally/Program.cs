using System;
namespace istisnaFinally
{
    class Program
    {
        static void Main(string[] args)
        {
            try 
            {
                int a = 1;
                int b = 0;
                Console.WriteLine(a/b); 
            }

            catch (Exception ex)
            {
                Console.WriteLine("Message:" + ex.Message);
                Console.WriteLine("Source:" + ex.Source);
                ex.HelpLink = "http://www.msdn.microsoft.com";
                Console.WriteLine("HelpLink:" + ex.HelpLink);
            }

            finally
            {
                Console.WriteLine("finally çalıştı");
            }
        }
    }
}





