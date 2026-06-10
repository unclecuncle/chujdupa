using System.ComponentModel.DataAnnotations.Schema;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Podaj tekst do zaszyfrowania");
        string TekstDoZaszyfrowania = Console.ReadLine();
        Console.WriteLine("podaj klucz");
        int.TryParse(Console.ReadLine(), out int Klucz);

        string wynik = SzyfrCezara(TekstDoZaszyfrowania, Klucz);

        Console.WriteLine(wynik);

        string wynik2 = SzyfrCezara(wynik, -Klucz);

        Console.WriteLine(wynik2);

    }

    public static string SzyfrCezara(string TekstDoZaszyfrowania, int klucz)
    {

        int asci_malego_a = 97;
        int ilosc_znakow = 26;
        int asci_duzego_A = 65;

        if(klucz < 0)
        {
            klucz = klucz % 26 + 26;
        }

        string TekstDoZwrotu = "";
        
        foreach(char c in TekstDoZaszyfrowania)
        {
            if (!char.IsLetter(c))
            {
                TekstDoZwrotu += c;
                continue;
            }

            if (char.IsUpper(c))
            {
                TekstDoZwrotu += (char)((klucz + c - asci_duzego_A) % 26 + asci_duzego_A);
            }
            if (char.IsLower(c))
            {
                TekstDoZwrotu += (char)((klucz + c - asci_malego_a) % 26 + asci_malego_a);
            }
        }
        return TekstDoZwrotu;
    }


}       
















//int ascii_pierwszego_malego_znaku = 97;
         //int ilosc_liter = 26;
         //int ascii_pierwszego_duzego_znaku = 65;

//if (klucz < 0)
//{
//    klucz = klucz % 26 + 26;

//}

//string ZaszyfrowanyTekst = "";

//foreach (char c in TekstDoZaszyfrowania)
//{
//    if (c == ' ')
//    {
//        ZaszyfrowanyTekst += c;
//        continue;
//    }

//    if (char.IsLower(c))
//    {

//        ZaszyfrowanyTekst += (char)((c + klucz - ascii_pierwszego_malego_znaku) % ilosc_liter + ascii_pierwszego_malego_znaku);
//    }
//    else
//    {
//        ZaszyfrowanyTekst += (char)((c + klucz - ascii_pierwszego_duzego_znaku) % ilosc_liter + ascii_pierwszego_duzego_znaku);
//    }


//}
//return ZaszyfrowanyTekst;