using System;
using System.IO;
namespace deleteDirectoryDeneme
{
    class Program
    {
        static void Main(string[] args)
        {
            string klasor = @"c:\deneme";
            
            //klasörün içi doluysa, içindeki dosya ve alt klasörleri de sil
            Directory.Delete(klasor,true);
        }
    }
}




