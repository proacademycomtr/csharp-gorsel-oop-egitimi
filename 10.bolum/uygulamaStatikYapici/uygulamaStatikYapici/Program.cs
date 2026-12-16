using System;
namespace uygulamaStatikYapici
{
    class User
    {
        //statik değişken
        public static int count;

        //statik yapıcı metot
        static User() 
        {
            count = 0;
        }

        //yapıcı metot
        public User()
        {
            count++;
        }

        //yıkıcı metot
        ~User()
        {
            count--;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            //İlk nesne (kullanıcı) oluşturulduğunda hem statik 
            //hem de normal yapıcı metotlar çalışır. count=0 olur
            User u1 = new User();
            Console.WriteLine("Kullanıcı Sayısı:" + User.count);
            
            //ikinci kullanıcı oluşturulduğunda sadece yapıcı çalışır
            User u2 = new User();
            Console.WriteLine("Kullanıcı Sayısı:" + User.count);
        }
        //nesnelerin işi bittiğinde yıkıcılar çalışır
    }
}
