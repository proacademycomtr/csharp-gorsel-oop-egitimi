using System;
namespace enumOrnek
{
    class Program
    {
        enum Yon { dogu, bati, kuzey, guney}
        
        static void Main(string[] args)
        {
            Yon yon1 = Yon.bati;
            //yon1 = Yon.bati;

            Console.WriteLine(yon1);
        }
    }
}
