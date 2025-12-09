using System;
namespace _5._9
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] namn = new string[1000];

            string användare = "";
            int antal = 0;

            while (användare != "n" && antal < namn.Length)
            {
                Console.WriteLine("Skriv in ett namn:");
                namn[antal] = Console.ReadLine().ToLower();

                antal++;

                if (antal==namn.Length)
                {
                    Console.WriteLine("Du har skrivit in max antalet namn.");
                    break;
                }
                else
                {
                    Console.WriteLine("Vill du skriva in ett till namn?");
                    användare = Console.ReadLine();
                }
            }
            Console.WriteLine();
            Console.WriteLine("Skriv ett namn för att veta hur många gånger du skrivit in det.");
            string söknamnet = Console.ReadLine().ToLower();

            int antalgånger = 0;

            for (int i = 0; i < antal;  i++)
            {
                if (namn[i] == söknamnet)
                {
                    antalgånger++;
                }
            }
            Console.WriteLine($"Namnet {söknamnet} har du skrivit in {antalgånger}.");
        }
    }
}