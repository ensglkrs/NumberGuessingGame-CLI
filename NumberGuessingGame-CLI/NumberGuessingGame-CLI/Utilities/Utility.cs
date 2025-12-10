using  System;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace NumberGuessingGame_CLI.Utilities
{
    public static class Utility
    {
        private static readonly Random _random = new();

        
        public static int ReadInt(string message)
        {
            Console.Write(message);

            while (true)
            {
                string? input = Console.ReadLine();

                if (int.TryParse(input, out int number))
                    return number;

                Console.Write("Invalid input. Enter a valid number: ");
            }
        }
        
        public static int RandomNumber(int min, int max)
        {
            return _random.Next(min, max + 1);
        }

        
        public static void WaitForEnter()
        {
            Console.WriteLine("\nPress ENTER to continue...");
            Console.ReadLine();
        }
    }

}
