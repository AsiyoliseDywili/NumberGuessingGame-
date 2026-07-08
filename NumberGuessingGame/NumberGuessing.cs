using System;
using System.Collections.Generic;
using System.Text;

namespace NumberGuessingGame
{
    internal class NumberGuessing
    {
        public int numberToGuess = 0;
        public int minimum;
        public  int maximum;
        
        public NumberGuessing(int minimum, int maximum)
        {
            GenerateRandomNumber(minimum, maximum);
        }

        void GenerateRandomNumber(int minimum, int maximum)
        {
            Random rand = new Random();
            numberToGuess = rand.Next(minimum, maximum);

            this.minimum = minimum;
            this.maximum = maximum;
        }

        public GuessResult MakeGuess(int guess)
        {
            if (guess > maximum || guess < minimum)
            {
                return GuessResult.OutOfLimits;
            }

            if (guess == numberToGuess)
            {
                return GuessResult.Correct;
            }
            else if (guess < numberToGuess)
            {
                return GuessResult.TooLow;
            }
            else
            {
                return GuessResult.TooHigh;
            }
        }
    }
}
