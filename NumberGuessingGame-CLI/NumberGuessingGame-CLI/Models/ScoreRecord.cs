namespace NumberGuessingGame_CLI.Models
{
    public class ScoreRecord
    {
        public int TotalGamesPlayed { get; set; }
        public int TotalWins { get; set; }
        public int BestAttempt { get; set; } = int.MaxValue;

        public void UpdateBestAttempt(int attempts)
        {
            if (attempts < BestAttempt)
                BestAttempt = attempts;
        }

        public override string ToString()
        {
            string best = BestAttempt == int.MaxValue ? "None" : BestAttempt.ToString();

            return
                $"Games Played: {TotalGamesPlayed}\n" +
                $"Games Won: {TotalWins}\n" +
                $"Best Attempt: {best}";
        }
    }
}
