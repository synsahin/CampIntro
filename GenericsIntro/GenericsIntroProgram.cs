using System;

namespace GenericsIntro
{
    class GenericsIntroProgram
    {
        static void Main(string[] args)
        {
            MyList<string> isimler = new MyList<string>();       //BURADA ARRAY DİZİSİNDE BİR LİSTE BELİRLENDİ VE İSİMLER.ITEMS İLE ITEMS DİZİSİNDE İSİMLER LİSTESİ 
            isimler.Add("engin");                                //ÇAĞIRILDI TEMPARRAY 'GEÇİCİ ARRAY' İLE BİRLİKTE VERİLER TUTULDU VE YENİDEN BİR ARRAY OLUŞTURULUP 
            isimler.Add("Engin");                                //ESKİ ARRAY İÇERİSİNDE TUTULAN VERİLER items[i] = tempArray[i]; İLE BERABER AYNI İNDEKSE ATANIR
            isimler.Add("Derin");                                //HER YENİ ADD METODU ÇAĞIRILDIĞINDA  BU DÖNGÜ TEKRAR EDER
            isimler.Add("Salih");                                
            isimler.Add("keydır");                               
          
            foreach (string isim in isimler.Items)
            {
                Console.WriteLine(isim);
            }
            
            Console.WriteLine("Toplam eleman sayısı: " + isimler.Lenght);
        }
    }
}

