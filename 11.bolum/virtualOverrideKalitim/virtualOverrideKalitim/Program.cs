using System;
namespace virtualOverrideKalitim
{
    class Sekil
    { public virtual void Ciz() { Console.WriteLine("Temel Sınıf"); } 
    }

    class Kare:Sekil
    { public override void Ciz() { Console.WriteLine("Kare..."); }
    }

    class Daire:Sekil
    { public override void Ciz() { Console.WriteLine("Daire..."); }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Sekil k = new Kare();
            k.Ciz();

            Sekil d = new Daire();
            d.Ciz();
        }
    }
}
