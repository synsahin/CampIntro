using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace OOP1
{
     class ProductManager
    {
        public void Add(Product product)
        {

            Console.WriteLine(product.ProductName + "eklendi.");
        }

        public void Update(Product product)
        {
            Console.WriteLine(product.ProductName + "güncellendi.");
        }




        public int Topla(int sayi1, int sayi2)      // public void kullanımında işlem 
        {                                           // yapılır ve yapılan işlem sonucu  
            return sayi1 + sayi2;                   //bir başka yerde kullanılamaz 
        }                                           //ancak public'tür' kullanımında 
                                                    //('return' zorunlu) değer başka 
        public void Topla2(int sayi1, int sayi2)    //bir yerde kullanıma açıktır.
        {
            Console.WriteLine( sayi1 + sayi2);
        }
    }
}
