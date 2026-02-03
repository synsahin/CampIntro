namespace OOP2
{
    class OOP2Program
    {
        static void Main(string[] args)
        {
            GercekMusteri musteri1 = new GercekMusteri();
            musteri1.MusteriNo = "12345";
            musteri1.Adi = "engin";
            musteri1.Soyadi = "demiroğ";
            musteri1.TcNo = "12345678910";


            TuzelMusteri musteri2 = new TuzelMusteri();
            musteri2.Id = 2;
            musteri2.MusteriNo="54321";
            musteri2.SirketAdi = "Kodlam.io";
            musteri2.VergiNo = "1234567890"; 
        }
    }
}
