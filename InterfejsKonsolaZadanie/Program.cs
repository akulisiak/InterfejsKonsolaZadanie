// See https://aka.ms/new-console-template for more information
using InterfejsKonsolaZadanie;

/*stworz interfejs o nazwie IPrinter, w którym zdefiniujesz nastepujace metody: 

	Drukowanie(), przyjmuje argument string, drukuj na konsole tego stringa
	DrukowanieStronyDomyslnej(), wydruk strony domyślnej z pola z klasy DrukarkaLaserowa, a w Drukarka3D ma się wyswietlic brak druku domyślnego
	UstawienieAdresuIp(), DrukarkaLaserowa - tablica intow, Drukarka3D - string
	WyswietlenieAdresuIp(), przy DrukarkaLaserowa np. 123.321.432.123
	CzyszczenieKolejki();

Stworz 2 klasy implementujące interfejs IPrinter:

	DrukarkaLaserowa - posiadajaca pola: marka, model, kolor(bool), adres ip v4(tablica intow 12 znakow), tresc domyślnej strony 
	Drukarka3D - marka, model, grubosc filamentu(double), adres ip v6(string) */

IPrinter drukarka = new DrukarkaLaserowa();
string stringDoDruku = Console.ReadLine();
drukarka.Drukowanie(stringDoDruku);
drukarka.DrukowanieStronyDomyslnej();
