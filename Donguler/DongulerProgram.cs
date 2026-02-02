namespace Donguler
{
    internal class DongulerProgram
    {
        static void Main(string[] args)
        {
            string kurs1 = "Yazılım geliştirici yetiştirme kampı";
            string kurs2 = "programlamaya başlangıç için temel kurs";
            string kurs3 = "java";

            string[] kurslar = new string[] { "Yazılım geliştirici yetiştirme kampı" ,
                "programlamaya başlangıç için temel kurs",
                "java" ,"python","C#"};



            for (int i = 0; i < kurslar.Length; i++)//kurslar.Lenght yerine sayı yazılsaydı uzunluk için
                                                    //o sayıyı baz alırdı, i++ birer birer nesneleri atlar
                                                    //kaçar kaçar atladığını i+='sayı'  ile belirleriz.
            {
                Console.WriteLine(kurslar[i]);
            }

            Console.WriteLine("for bitti");

            foreach (string kurs in kurslar) { Console.WriteLine(kurs); }

            Console.WriteLine("Sayfa sonu - footer");//footer = alt bilgi
        }
    }
}
