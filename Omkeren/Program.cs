namespace Omkeren
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("*** Omkeren van een string ***");
                Console.Write("Voer een string in: ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("De string mag niet leeg zijn. Druk op een toets om opnieuw te proberen...");
                    Console.ReadKey();
                    continue;
                }

                Console.WriteLine("\nKies een methode om de string om te keren:");
                Console.WriteLine("1. For-loop");
                Console.WriteLine("2. While-loop");
                Console.WriteLine("3. Do-While-loop");
                Console.WriteLine("4. Recursie");
                Console.WriteLine("0. Afsluiten");

                Console.Write("\nUw keuze: ");
                string keuze = Console.ReadLine();

                Console.WriteLine("\nOmgekeerde string:");

                switch (keuze)
                {
                    case "1":
                        Console.WriteLine(OmkeerMetForLoop(input));
                        break;
                    case "2":
                        Console.WriteLine(OmkeerMetWhileLoop(input));
                        break;
                    case "3":
                        Console.WriteLine(OmkeerMetDoWhileLoop(input));
                        break;
                    case "4":
                        Console.WriteLine(OmkeerMetRecursie(input));
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Ongeldige keuze.");
                        break;
                }

                Console.WriteLine("\nDruk op een toets om opnieuw te starten...");
                Console.ReadKey();
            }
        }

        static string OmkeerMetForLoop(string input)
        {
            string result = "";
            for (int i = input.Length - 1; i >= 0; i--)
            {
                result += input[i];
            }
            return result;
        }

        static string OmkeerMetWhileLoop(string input)
        {
            string result = "";
            int i = input.Length - 1;
            while (i >= 0)
            {
                result += input[i];
                i--;
            }
            return result;
        }

        static string OmkeerMetDoWhileLoop(string input)
        {
            string result = "";
            int i = input.Length - 1;
            if (i < 0) return result;

            do
            {
                result += input[i];
                i--;
            } while (i >= 0);
            return result;
        }

        static string OmkeerMetRecursie(string input)
        {
            if (input.Length <= 1)
                return input;
            return input[^1] + OmkeerMetRecursie(input.Substring(0, input.Length - 1));
        }
    }
}
