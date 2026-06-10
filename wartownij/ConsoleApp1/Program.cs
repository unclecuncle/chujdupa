using System.Security.Cryptography.X509Certificates;

internal class Program
{
    private static void Main(string[] args)
    {
        int[] tablica = new int[50];
        WypelnijTablice(tablica);
        Wyszukanie(tablica);
        
    }
    public static  int Wyszukanie(int[] tablica)
    {
        Console.WriteLine("Jakiej liczby szukasz?");
        int szukana = int.Parse(Console.ReadLine());

  
        int licznik = 1;
        foreach (int i in tablica)
        {
            if (szukana == i)
            {
                Console.WriteLine($"znaleziono na miejscu {licznik}");
                return licznik;
               
            }
            licznik++;
        }

        Console.WriteLine("nie znaleziono: Wartownik ");
        return -1;

    }
    public static void WypelnijTablice(int[] tablica)
    {
        
        Random rng = new Random();
        for (int i = 0; i < tablica.Length; i++)
        {
            tablica[i] = rng.Next(1, 101);

        }
        int licznik = 0;
        foreach (int i in tablica)
        {
            licznik++;
            Console.WriteLine($"Index {licznik}: {i}");

        }
    }
}