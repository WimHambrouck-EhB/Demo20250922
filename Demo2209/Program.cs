using DemoLibrary;

namespace Demo2209
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Persoon persoon = new();


            Console.WriteLine(persoon.Voornaam);
            persoon.Voornaam = GetStringFromConsole("Voornaam? ");
            persoon.Achternaam = GetStringFromConsole("Achternaam? ");

            Console.WriteLine(persoon.FullName);

        }

        private static string GetStringFromConsole(string message)
        {
            Console.Write(message);
            string? invoer = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(invoer))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Geen lege invoer, aub!");
                Console.ForegroundColor = ConsoleColor.Gray;

                Console.WriteLine();
                Console.Write(message);
                invoer = Console.ReadLine();
            }

            return invoer;
        }
    }
}
