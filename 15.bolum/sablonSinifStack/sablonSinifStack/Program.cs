using System;
namespace sablonSinifStack {
    class Program {
        class Stack<T> {
            int i = 0;              //dizi indisi
            T[] dizi = new T[100];  //100 elemanlı dizi

            //diziye elemen ekle
            public void Ekle(T eleman){ dizi[i++] = eleman; }
            //diziden eleman çıkar/indisi azalt
            public T Cik() { return dizi[--i]; }
            //dizi elemanı oku
            public T Oku(int k) { return dizi[k]; }
        }
    
        static void Main(string[] args)
        {
        //int tipinde değer barındıran yığıt oluşturalım    
        Stack<int> iStack = new Stack<int>();
            iStack.Ekle(1);             //yığıta eleman ekle
            iStack.Ekle(2);             //yığıta eleman ekle
            int donen = iStack.Oku(1);  //1 indisli elemanı oku
            Console.WriteLine(donen);   //okunan değeri yaz
        }
    }
}




