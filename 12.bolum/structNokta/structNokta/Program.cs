using System;
namespace structNokta
{
    struct Nokta
    {
        public double x;
        public double y;

        //parametreli yapıcı metot
        public Nokta(double a, double b)
        {
            this.x = a;
            this.y = b;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            //Nokta adlı yapıdan n1 nesnesi oluşturalım
            Nokta n1 = new Nokta(1.2, 3.56);
            Console.WriteLine("x:" + n1.x + " y:" + n1.y);
        }
    }
}




