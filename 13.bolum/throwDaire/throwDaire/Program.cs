using System;
namespace throwDaire
{
    class Daire 
    {
        private double yaricap;     //alan

        public double Yaricap       //Özellik
        {                 
            get { return yaricap; }
            set 
            {
                if (value < 0)
                    throw new ArithmeticException("Sıfırdan küçük değer girildi!");
                else
                    this.yaricap = value;
            }
        }
    }
    
    class Program
    {
        static void Main(string[] args)
        {
            try 
            {
                Daire d = new Daire();
                Console.Write("Yarıçap giriniz:");
                d.Yaricap = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("Daire Alanı=" + Math.PI * Math.Pow(d.Yaricap, 2));
            }
            
            //eğer yarıçap sıfırdan küçükse 
            catch(ArithmeticException ex) 
            {
                Console.WriteLine("Hata:" + ex.Message);
            }
        }
    }
}



