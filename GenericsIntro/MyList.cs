using System;
using System.Collections.Generic;
using System.Text;

namespace GenericsIntro
{
    class MyList<T>
    {
        T[] items;
        //constructor = yapıcı
        public MyList()
        {
            items = [];
        }

        public void Add(T item)
        {
            T[] tempArray = items; // tempArray = geçici array
            items = new T[items.Length + 1];
            for (int i = 0; i < tempArray.Length; i++)           // BURADA TEMPARRAY İÇERİSİNDE ADD METODU ÇAĞIRILDIĞINDA ESKİ ARRAYIN VERİLERİ KOPYALANIRKEN
            {                                                    // YENİ ARRAY İÇERİSİNDE HER SEFERİNDE YENİ BİR ÜRÜN EKLENEBİLSİN DİYE FAZLADAN BİR BOŞLUK OLUŞTURUR
                items[i] = tempArray[i];                         // EKRANA YAZDIRILIRKEN İSE items[items.Length - 1] = item; KOMUTU İLE SONDAKİ BOŞ ALAN SİLİNİR VE 
            }                                                    // YAZDIRILIR [] İÇERİSİNDEKİ 'items.Length - 1' YERİNE '^1' YAZILDIĞINDA YİNE AYNI SONUCU VERECEKTİR.

            items[items.Length - 1] = item;
        }

        public T[] Items
        {
            get { return items; }
        }
        public int Lenght
        {                                   
            get { return items.Count(); }
        }
    }
}

