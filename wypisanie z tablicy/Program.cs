//tablica 40 elementowa

int[] tablicaLiczbFibbonacciego = new int[40];
tablicaLiczbFibbonacciego[0] = 0;
tablicaLiczbFibbonacciego[1] = 1;
for(int i = 2; i < tablicaLiczbFibbonacciego.Length; i++)
{
    tablicaLiczbFibbonacciego[i] = tablicaLiczbFibbonacciego[i - 1] + tablicaLiczbFibbonacciego[i - 2];
}
//wypisz tablice
Console.WriteLine("tablica liczb Fibbonacciego:");
for (int i = 0; i < tablicaLiczbFibbonacciego.Length; i++)
{
    Console.Write(tablicaLiczbFibbonacciego[i] + ",");
}
// wypisz w postaci: element nr 0: wartosc tego elementru
Console.WriteLine();
Console.WriteLine("liczby Fibonacciego nr:wartosc");

    Console.WriteLine("liczby Fibonacciego nr:wartosc");
    for (int i = 0; i < tablicaLiczbFibbonacciego.Length; i++)
    {
        Console.WriteLine("tablica[" + i + "]=" + tablicaLiczbFibbonacciego[i] + ",");
    }
    Console.WriteLine("podaj liczbe");
    int gornaLiczbFib = 0;
    int dolnaLiczbFib = 0;
    int liczbaWpisana = int.Parse(Console.ReadLine());
    // wyszukiwanie liniowe
    for (int i = 0; i < tablicaLiczbFibbonacciego.Length; i++)
    {
        if (liczbaWpisana > tablicaLiczbFibbonacciego[i])
        {
            continue;
        }
        else
        {
            gornaLiczbFib = tablicaLiczbFibbonacciego[i];
            dolnaLiczbFib = tablicaLiczbFibbonacciego[i - 1];
        break;
        }
    }

    Console.WriteLine("gorna liczba Fibbonacciego: " + gornaLiczbFib);
    Console.WriteLine("dolna liczba Fibbonacciego: " + dolnaLiczbFib);
    Console.WriteLine("szukana liczba Fibbonacciego: " + liczbaWpisana);

    if(liczbaWpisana - dolnaLiczbFib > gornaLiczbFib - liczbaWpisana)
{
    Console.WriteLine("najblizsza liczba Fibbonacciego: " + gornaLiczbFib);
}
else
{
    Console.WriteLine("najblizsza liczba Fibbonacciego: " + dolnaLiczbFib);
}
//na cel wyszukiwania binarnego

