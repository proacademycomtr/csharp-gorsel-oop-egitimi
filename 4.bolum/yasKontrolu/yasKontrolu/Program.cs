using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yasKontrolu
{
    class Program
    {
        static void Main(string[] args)
        {
            //önce değişken tanımlayalım
            int yas;

            //kullanıcının yaşını alalım
            Console.Write("Yaşınız:");
            yas = Convert.ToInt32(Console.ReadLine());

            //yaş bilgisini sorgulayalım
            //18'den küçükse uyaralım
            if (yas < 18)
                Console.WriteLine("Yaşınız küçük");

            //siteye giriş yaptıralım
            Console.Write("Siteye Gir...");

            //pencereyi kapatma
            Console.ReadLine();
        }
    }
}
