using System;
using System.Collections.Generic;
using System.Text;

namespace OOP2
{
    class Musteri
    {
       /*static void Main(string[] args)
        {
            //Engin demiroğ                       //classlarda hem operasyonlar hem de 
            Musteri musteri1 = new Musteri();     //propertyler 'özellikler' tutulur 
            musteri1.Adi = "engin";               //fakat ikisi de aynı class da tutulmaz
            musteri1.Soyadi="demiroğ";
            musteri1.Id = 1;                      // gerçek müşteri-tüzel müşteri
            musteri1.TcNo = "2222222222";         // farkından yazılan kodlar doğru olmaz
            musteri1.MusteriNo = "12345";
            musteri1.SirketAdi = "?";

        }*/
        
        public int Id { get; set; }
        public string MusteriNo { get; set; }

        
         
    }
}
