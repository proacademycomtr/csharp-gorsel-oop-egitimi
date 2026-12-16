using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace konsolSinifi
{
    class Program
    {
        static void Main(string[] args)
        {
            //konsol açıldığında uyarı sesi çıksın
            Console.Beep();

            //konsoldaki metinlerin ardalan ve rengini değiştirelim
            Console.BackgroundColor = ConsoleColor.Yellow;
            Console.ForegroundColor = ConsoleColor.Blue;

            //konsola "merhaba" yaz
            Console.Write("merhaba");

            //pencereyi kapatma
            Console.ReadLine();

        }
    }
}
