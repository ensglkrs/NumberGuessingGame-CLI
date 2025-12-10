using NumberGuessingGame_CLI.Models;
using NumberGuessingGame_CLI.Services;
using NumberGuessingGame_CLI.Utilities;

namespace NumberGuessingGame_CLI.Game
{
    public class GameEngine
    {
        private readonly ScoreRecord _score = new ScoreRecord();

        public void Start()
        {
            Console.Clear();
            ConsoleMessage.Title("Number Guessing Game");
            Console.WriteLine("Welcome! Try to guess the correct number between 1 and 100.\n");

            bool playAgain = true;

            while (playAgain)
            {
                PlayRound();

                Console.Write("\nDo you want to play again? (y/n): ");
                string input = Console.ReadLine()?.Trim().ToLower() ?? "";
                playAgain = input == "y";
            }

            Console.WriteLine("\nThanks for playing!");
            Console.WriteLine("\nYour Score Summary:\n");
            Console.WriteLine(_score);
        }

        private void PlayRound()
        {
            int target = Utility.RandomNumber(1, 100);

            ConsoleMessage.Info("\nSelect difficulty:");
            Console.WriteLine("1. Easy (10 chances)");
            Console.WriteLine("2. Medium (5 chances)");
            Console.WriteLine("3. Hard (3 chances)");

           
            int chances = 0;

            while (true)
            {
                int mode = Utility.ReadInt("Enter choice (1-3): ");

                if (mode == 1)
                {
                    chances = 10;
                    break;
                }
                else if (mode == 2)
                {
                    chances = 5;
                    break;
                }
                else if (mode == 3)
                {
                    chances = 3;
                    break;
                }

                ConsoleMessage.Error("Invalid choice! Please enter 1, 2, or 3.\n");
            }

            ConsoleMessage.Info($"\nYou have {chances} chances. Let's start!");

            int attempts = 0;
            bool win = false;

            while (chances > 0)
            {
                int guess = Utility.ReadInt("\nEnter your guess: ");
                attempts++;
                chances--;

                if (guess == target)
                {
                    ConsoleMessage.Success($"\nCorrect! You guessed the number in {attempts} attempts.");
                    win = true;
                    break;
                }
                else if (guess > target)
                {
                    ConsoleMessage.Warning("Incorrect! The number is smaller.");
                }
                else
                {
                    ConsoleMessage.Warning("Incorrect! The number is larger.");
                }
            }

            _score.TotalGamesPlayed++;

            if (win)
            {
                _score.TotalWins++;
                _score.UpdateBestAttempt(attempts);
            }
            else
            {
                ConsoleMessage.Error($"\nYou lost! The correct number was: {target}");
            }
        }
    }
}
