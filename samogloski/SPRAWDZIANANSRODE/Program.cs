using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace SPRAWDZIANANSRODE
{
    internal class Program
    {
       
        public static void Main(string[] args)
        {
            Console.WriteLine("Podaj tekst");
            string tekst = Console.ReadLine();
            int iloscsamoglosek = liczeniesamoglosek(tekst);
            Console.WriteLine($"Liczba samoglosek: {iloscsamoglosek}");
            string zwrocpoprawny = usunpowtorzenia(tekst);
            Console.WriteLine($"Poprawiony tekst: {zwrocpoprawny}");
        }




        public static int liczeniesamoglosek(string tekst)
        {
            char[] samogloski = { 'a', 'ą', 'e', 'ę', 'i', 'o', 'u', 'ó', 'y', 'A', 'Ą', 'E', 'Ę', 'I', 'O', 'U', 'Ó', 'Y' };

                    int licznik = 0;

                    if (String.IsNullOrEmpty(tekst)) return 0;
    
            for (int i = 0; i < tekst.Length; i++)
            {

                for (int j = 0; j < samogloski.Length; j++)
                {

                    if (tekst[i] == samogloski[j])
                    {
                        licznik++;
                    }
                }
            }
            return licznik;
        }

        static string usunpowtorzenia(string tekst)
        {
            string lancuch = tekst[0].ToString();

            if (String.IsNullOrEmpty(tekst)) return "";

            for (int i = 1;i < tekst.Length; i++)
            {
                if (tekst[i] != tekst[i - 1])
                {
                    lancuch += tekst[i];
                }
            }
;
            return lancuch;
        }

    }
}
