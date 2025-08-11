namespace Terningespil
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // asks the user, starts the game, and shows the result
            Console.WriteLine("Enter the number of dice:");
            if (!int.TryParse(Console.ReadLine(), out int numberOfDice) || numberOfDice <= 0)
            {
                Console.WriteLine("Invalid number of dice. Program will exit");
                return;
            }

            // Create a new game with the specified number of dice
            DiceGame game = new DiceGame(numberOfDice);

            // Play the game until all dice show six
            int rolls = game.PlayUntilAllSixes();

            Console.WriteLine($"It took {rolls} rolls to get all sixes with {numberOfDice} dice.");
        }
    }
}
