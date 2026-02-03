namespace OOP3
{
    class OOP3Program
    {
        static void Main(string[] args)
        {
            ICrediManager ihtiyacCrediManager =new IhtiyacCrediManager();
            ICrediManager tasitCrediManager = new TasitCrediManager();
            ICrediManager konutCrediManager = new KonutCrediManager();
            
            ILoggerService dataBasseLoggerService = new DatabaseLoggerService();
            ILoggerService fileLoggerService = new FileLoggerService();

            List<ILoggerService> loggers = new List<ILoggerService> { new SmsLoggerService(), new FileLoggerService() };  

            BasvuruManager basvuruManager = new BasvuruManager();
            basvuruManager.BasvuruYap (new EsnafCrediManager(), new List<ILoggerService> { new DatabaseLoggerService(), new SmsLoggerService()});


            List<ICrediManager> crediler = new List<ICrediManager>() {ihtiyacCrediManager, tasitCrediManager};

            //basvuruManager.CrediOnBilgilendirmesiYap(crediler);
        }
    }
}
