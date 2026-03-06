using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Loader;
using System.Text;
using System.Threading.Tasks;

namespace InterfejsKonsolaZadanie
{
    internal class DrukarkaLaserowa : IPrinter
    {
        public string marka;
        public string model;
        public bool kolor;
        public int[] adresIpV4;
        public string trescDomyslnejStrony = "Strona domyślna drukarki laserowej";

        public void Drukowanie(string tresc)
        {

            Console.WriteLine(tresc);
        }

        public void DrukowanieStronyDomyslnej()
        {
            Console.WriteLine(trescDomyslnejStrony);
        }

        public void UstawienieAdresuIp(string ip)
        {
            //adresIpV4 = ;
        }

        public void WyswietlenieAdresuIp(int[] adresIpV4)
        {
            Console.WriteLine(adresIpV4);
        }

        public void CzyszczenieKolejki()
        {
            throw new NotImplementedException();
        }
    }
}
