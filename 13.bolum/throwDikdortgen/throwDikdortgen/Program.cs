using System;
namespace throwDikdortgen
{
    class Dikdortgen 
    {
        private int genislik, yukseklik;                //alanlar

        public Dikdortgen(int genislik, int yukseklik)  //yapıcı metot
        {
            if (genislik < 0 || yukseklik < 0)
                throw new ArithmeticException("Girilen değer sıfırdan küçük!");
            else
                {
                    this.yukseklik = yukseklik;
                    this.genislik = genislik;
                }
        }

        public void Alan()
        {
            Console.WriteLine("Alan=" + genislik * yukseklik);
        }
    }
    
    class Program
    {
        static void Main(string[] args)
        {
            try 
            {
                Dikdortgen d = new Dikdortgen(1, 3);
                d.Alan();
            }    
            
            catch(ArithmeticException e)
            {
                Console.WriteLine(e.Message);
            }

        }
    }
}



