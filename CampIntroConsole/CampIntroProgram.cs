namespace CampIntroConsole
{
    internal class CampIntroProgram
    {
        static void Main(string[] args)
        {
            string kategoriEtiketi = ("Kategori");
            int ogrenciSayisi = 32000;
            double faizOranı = 1.45;
            bool sistemeGirişYapmisMi = true;
            double dolarDun = 7.55;
            double dolarbugun = 7.55;

            if (dolarDun > dolarbugun)
            {
                Console.WriteLine("Azalış Butonu");
            }
            else if (dolarDun < dolarbugun)
            {
                Console.WriteLine("Artış Butonu");
            }
            else
            {
                Console.WriteLine("Değişmedi Butonu");
            }

            if (sistemeGirişYapmisMi == true)
            {
                Console.WriteLine("Kullanıcı ayarları butonu");
            }
            else
            {
                Console.WriteLine("Giriş yap butonu");
            }
            Console.WriteLine(kategoriEtiketi);


        }
    }
}
