using System;
namespace ConsoleApplication1
{
    class Daire
    {
        //dairenin yarıçapı
        public double r;

        public Daire() { r = 1; }

        //daire yarıçapının okumaya yarayan metot
        public void oku(double yaricap) { r = yaricap; }
        //dairenin alanını döndüren metot
        public double alan(double r) { return 3.14 * r * r; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            //Daire sınıfından d adlı nesnemizi oluşturalım
            Daire d = new Daire();
            //d nesnesinin r alanına değer atayalım
            //d.r = 2;  //birinci yöntem
            d.oku(2);   //ikinci yöntem
            //Dairenin alanını yazdıralım
            Console.WriteLine("Alan=" + d.alan(d.r));
            Console.Read();
        }
    }
}
