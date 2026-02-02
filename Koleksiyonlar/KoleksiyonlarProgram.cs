using System;
using System.Collections.Generic;

namespace Koleksiyonlar
{
    class KoleksiyonlarProgram
    {
        static void Main(string[] args)
        {
            /*string[] isimler = new string[] { "engin", "murat", "kerem","halil" };
            Console.WriteLine(isimler[0]);
            Console.WriteLine(isimler[1]);     BURADA ARRAY DİZİSİNE YENİDEN BİR ELEMAN
            Console.WriteLine(isimler[2]);     EKLENEMEYECEĞİNDEN ARRAY DİZİSİNDE 
            Console.WriteLine(isimler[3]);     'İSİMLER' DİZİSİNİ GÜNCELLER VE ESKİ 
                                               ELEMANLARI SİLER BUNDAN ÖTÜRÜ LİST 
            isimler = new string[5];           KULLANILIR VE LSİT DİZİSİNDE SONRADAN 
            isimler[4] = "ilker";              ELEMAN EKLENEBİLİR.
            Console.WriteLine(isimler[4]);
            Console.WriteLine(isimler[0]);*/

            List<string> isimler2 = new List<string>{"engin","murat","kerem","halil" };
            Console.WriteLine(isimler2[0]);
            Console.WriteLine(isimler2[1]); 
            Console.WriteLine(isimler2[2]);
            Console.WriteLine(isimler2[3]);
            isimler2.Add("ilker");
            Console.WriteLine(isimler2[4]);
            Console.WriteLine(isimler2[0]);

        
        }
    }
}
