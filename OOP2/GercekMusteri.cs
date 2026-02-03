using System;
using System.Collections.Generic;
using System.Text;

namespace OOP2
{
    //indivudal = gerçek / bireysel müşteri
    class GercekMusteri:Musteri //miras = inheritance GercekMusteri bir Musteri'dir
    {                           //Musteri'de olan tüm özellikler GercekMusteri'de de var
        public string Adi { get; set; }
        public string Soyadi { get; set; }
        public string TcNo { get; set; }


    }
}
