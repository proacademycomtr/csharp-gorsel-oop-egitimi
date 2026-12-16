using System;
using System.Collections.Generic;

namespace koleksiyonStack
{
    class Program
    {
        static void Main(string[] args)
        {
            Stack<int> st = new Stack<int>();

            st.Push(1);                     //yığıta 1 ekle
            st.Push(3);                     //yığıta 3 ekle
            st.Push(5);                     //yığıta 5 ekle
            if (st.Contains(1))             //eğer yığıtta 1 varsa "var" yaz
                Console.WriteLine("var");
            Console.WriteLine("Eleman Sayısı:" + st.Count);
            Console.WriteLine("En Baştaki Eleman:" + st.Peek());
        }
    }
}



