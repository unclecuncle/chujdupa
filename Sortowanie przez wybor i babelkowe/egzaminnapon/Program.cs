internal class Program
{
    private static void Main(string[] args)
 {
        int[] tablica = new int[10];

        for (int i = 0; i < tablica.Length; i++)
        {
            Console.Write($"Podaj liczbe nr {i + 1}: ");
            int podajliczbe = int.Parse( Console.ReadLine());
            tablica[i] = podajliczbe;
           
        }

        bool prawda = true;
        while(prawda)
        {
            Console.WriteLine("Jak chcesz posortować?  malejaco - 1 rosnaco - 2 ");
            int wybierz = int.Parse(Console.ReadLine());

            if ( wybierz == 1)
            {
                min(tablica);
                Console.WriteLine($"posortowane malejaco liczby: ");
                prawda = false;
            }
            else if ( wybierz == 2)
            {
                max(tablica);
                Console.WriteLine($"posortowane malejaco liczby: ");
                prawda = false;
            }
            else
            {
                Console.WriteLine("podaj prawidlowy numer");
                prawda = true;
            }
            
        }
        Console.Write("Posortowane liczby: ");
        foreach(int i in tablica)
        {
            Console.Write($"{i}, ");
        }

    }
    static void max(int[] tabela)
    {
        int[] sortuj = tabela;
        for (int i = 0; i < sortuj.Length; i++)
        {
            int Izpetli = i;

            for (int a = i; a < sortuj.Length; a++)
            {
                if (sortuj[a] < sortuj[Izpetli])
                {
                    Izpetli = a;
                }

            }
            int zamiana = sortuj[i];
            sortuj[i] = sortuj[Izpetli];
            sortuj[Izpetli] = zamiana;
        }
        
    }    
    static void min(int[] tabela)
    {
        int[] sortuj = tabela;
        for (int i = 0; i < sortuj.Length - 1; i++)
        {

            for (int a = 0; a < sortuj.Length - 1 - i; a++)
            {
                if (sortuj[a] < sortuj[a + 1])
                {
                    int cos = sortuj[a];
                    sortuj[a] = sortuj[a + 1];
                    sortuj[a + 1] = cos;
                }
            }
        }
      
    }

}