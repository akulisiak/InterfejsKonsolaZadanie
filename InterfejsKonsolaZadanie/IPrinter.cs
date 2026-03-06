using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfejsKonsolaZadanie
{
    internal interface IPrinter
    {
        void Drukowanie(string tresc);
        void DrukowanieStronyDomyslnej();
        void UstawienieAdresuIp(string ip);
        void WyswietlenieAdresuIp(int[] adresIpV4);
        void CzyszczenieKolejki();
    }
}
