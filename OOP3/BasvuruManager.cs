using System;
using System.Collections.Generic;
using System.Text;

namespace OOP3
{
    internal class BasvuruManager
    {
        public void BasvuruYap(ICrediManager crediManager, List<ILoggerService> loggerServices)
        {
            //Başvuran bilgilerini değerlendirme
            crediManager.Hesapla();
            foreach (var loggerService in loggerServices)
            {
                loggerService.log();
            }
        }

        public void CrediOnBilgilendirmesiYap(List<ICrediManager> crediler)
        {
            foreach (var credi in crediler)
            {
                credi.Hesapla();
            }
        }
    }
}
