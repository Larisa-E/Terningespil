using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Terningespil
{
    public class Die
    {
        private static readonly Random rnd = new(); // shared random number generator

        public int Value { get; set; } // the current value of the die

        public void Roll()
        {
            // Generate a random number between 1 and 6 (less than 7 or equal to 6)
            Value = rnd.Next(1, 7);
        }
    }
}
