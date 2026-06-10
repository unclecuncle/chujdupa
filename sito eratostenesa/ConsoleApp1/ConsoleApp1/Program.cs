namespace ConsoleApp29
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] tablica = new int[101];

            for (int i = 0; i < tablica.Length; i++)
            {
                tablica[i] = i;
            }
            Console.WriteLine("Liczby pierwsze w zakresie 2 do 100 to: ");


//używana do oznaczania, czy dana liczba w tablicy jest liczbą pierwszą.
            bool prawda = true;
            for (int i = 2; i < tablica.Length; i++)
            {

//Przy każdej nowej liczbie z tablicy, zakładamy, że jest to liczba pierwsza
                prawda = true;

//petla j wykona sie 100 razy 101 - 2 = 100 indeksow
                for (int j = 2; j < tablica[i]; j++)
                {
//jesli == 0, oznacza to że liczba tablica[i] jest podzielna przez j bez reszty.

                     //podzielna przez j bez reszty 
                    if (tablica[i] % j == 0)
                    {
                        prawda = false;
                    }

                }
                if (prawda) 
                {
                    Console.Write($"{tablica[i]},");
                }

            }
        }
    }
}