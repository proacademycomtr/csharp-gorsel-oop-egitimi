using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace merhabametot
{
    class Program
    {
        static void Main(string[] args)
        {
            //ana program buradan başlıyor
            
            //yaz isimli metodu çağır
            yaz();      
            
            Console.Read(); //bekle
        }

        static void yaz() //yaz isimli parametresiz metot
        {
            Console.WriteLine("Merhaba");
        }
    }
}
