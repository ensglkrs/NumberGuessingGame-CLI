namespace NumberGuessingGame_CLI.Services
{
    public class RandomNumberGenerator
    {
        private readonly Random _random = new();

        public int Generate(int min = 1, int max = 100)
        {
            return _random.Next(min, max + 1);
        }
    }
}
