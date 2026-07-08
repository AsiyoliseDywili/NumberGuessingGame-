using System.Runtime.CompilerServices;

namespace NumberGuessingGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("What Difficulty would you like (E), (M), (H)?");
            string difficulty = Console.ReadLine();

            int maximum; // <-- declare the variable

            if (difficulty == "E")
            {
                maximum = 10;
            }
            else if (difficulty == "M")
            {
                maximum = 50;
            }
            else
            {
                maximum = 100;
            }
             
            NumberGuessing numberGuessing = new NumberGuessing(1, maximum);
            
            bool guessed = false;
            while (!guessed) 
            {
                Console.WriteLine("Please enter your guess:");
                
                string guess = Console.ReadLine();
                GuessResult result = numberGuessing.MakeGuess(int.Parse(guess));

                if (result == GuessResult.TooLow)
                {
                    Console.WriteLine("Your guess is too LOW. Please try again");
                }
                else if(result == GuessResult.TooHigh)
                {
                    Console.WriteLine("Your guess is too HIGH. Please try again");
                }
                else if(result == GuessResult.Correct)
                {
                    Console.WriteLine("Congratulations! You guessed the correct number!");
                    guessed = true;
                }
                else if(result == GuessResult.OutOfLimits)
                {
                    Console.WriteLine("Out of range, are you kiddingme? Please try again.");
                }
            }
        }
    }
}

