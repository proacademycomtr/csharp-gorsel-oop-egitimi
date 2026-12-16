using System;
namespace enumLamba
{
    class Program
    {
        enum Lamba { SARI, YEŞİL, KIRMIZI}
    
        static void Main(string[] args)
        {
            Lamba l = Lamba.KIRMIZI;
            switch(l) {
                case Lamba.SARI:
                    Console.WriteLine("Geçmeye Hazırlanın");
                    break;
                case Lamba.YEŞİL:
                    Console.WriteLine("Geçin");
                    break;
                case Lamba.KIRMIZI:
                    Console.WriteLine("Durun");
                    break;
            }
        }
    }
}
