using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Terningespil
{
    // manage the game logic for rolling dice
    public class DiceGame
    {
        private List<Die> dice; // list of dice in the game

        // construcor, crate the specified number of dice
        public DiceGame(int numberOfDice)
        {
            dice = new List<Die>();
            for (int i = 0; i < numberOfDice; i++)
            {
                dice.Add(new Die());
            }
        }

        public int PlayUntilAllSixes()
        {
            int rollCount = 0;
            bool allSixes = false;

            while (!allSixes)
            {
                rollCount++;
                allSixes = true;
                foreach (var die in dice)
                {
                    die.Roll();
                    if (die.Value != 6)
                    {
                        continue;
                    }
                    allSixes = false; // if any die is not six, set flag to false
                    break; // no need to check further
                }
            }
            return rollCount; // return the number of rolls it took to get all sixes
        }
    }
}
