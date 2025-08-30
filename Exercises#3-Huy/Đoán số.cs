using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX3
{
    internal class Program
    {
        static int wins = 0;
        static int loses = 0;
        static void Main(string[] args)
        {
            Blind_guess();
        }
        static void Blind_guess()
        {
            Console.WriteLine("Welcome to Blind guess - A number guessing game");
            Console.WriteLine("Instruction or New game");
            Console.WriteLine("1 - Instruction");
            Console.WriteLine("2 - New game");
            string choice = Console.ReadLine();
            if (choice == "1")
            {
                ShowInstruction();
            }
            else if (choice == "2")
            {
                NewGame();
            }
            else
            {
                Console.WriteLine("Invalid choice. Please enter 1 or 2.");
            }
        }
        static void ShowInstruction()
        {
            Console.WriteLine("Instructions:");
            Console.WriteLine("1. The computer will randomly select a number between 1 and 100.");
            Console.WriteLine("2. You have to guess the number within allowed attempts.");
            Console.WriteLine("3. After each guess, you will be told if your guess is too high, too low, or correct.");
            Console.WriteLine("4. If you guess the number correctly within allowed attempts, you win!");
            Console.WriteLine("5. If you fail to guess the number within allowed attempts, you lose.");
            Console.WriteLine("*You will have the budget of 100$");
            Console.WriteLine("*For every win/lose you will get/lose 4/7/10$ depend on the selected level ");
            Console.WriteLine("*The game will end when you choose to stop or run our of money");
            Console.WriteLine("Good luck!(*^_^*)");
            NewGame();
        }
        static void NewGame()
        {
            Console.WriteLine("Level:\n\t[1]Hard: 4 attemps\n\t[2]Medium: 7 at  temps\n\t[3]Easy: 10 attemps");
            bool valid = false;
            int level = 0;
            while (!valid)
            {
                Console.WriteLine("Choose the level you want and start the game");
                if (int.TryParse(Console.ReadLine(), out level) && level >= 1 && level <= 3)
                {
                    valid = true;
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a number between 1 and 3.");
                }

            }
            Console.WriteLine($"You select level {level}");
            int attempts = 10;
            attempts = level == 1 ? 4 : level == 2 ? 7 : 10;
            int budget = 100;
            Random rand = new Random();
            int numberToGuess = rand.Next(1, 101);
            bool is_won = false;
            for (int i = 0; i < attempts; i++)
            {
                Console.WriteLine($"{i + 1}.Guess a number");
                int userGuess;
                int.TryParse(Console.ReadLine(), out userGuess);
                if (userGuess < 1 || userGuess > 100)
                {
                    Console.WriteLine("Please enter a number between 1 and 100.");
                    i--;
                    continue;
                }
                if (userGuess == numberToGuess)
                {
                    is_won = true;
                    Console.WriteLine("Correct!");
                    wins++;
                    break;
                    budget += level == 1 ? 10 : level == 2 ? 7 : 4;
                }
                else
                {
                    if (userGuess < numberToGuess)
                    {
                        Console.WriteLine("Too low!");
                    }
                    else
                    {
                        Console.WriteLine("Too high!");
                    }
                }
            }
            if (!is_won)
            {
                Console.WriteLine($"The answer was {numberToGuess}");
                loses++;
                budget -= level == 1 ? 10 : level == 2 ? 7 : 4;

            }
            Console.WriteLine($"Your budget now: {budget}");
            Console.Write("\nAnother game?[Y/N]");
            string choice = Console.ReadLine().ToUpper();
            if (choice == "Y")
            {
                if (budget <= 0)
                {
                    Console.WriteLine("You run out of money. Game over!");
                }
                else
                {
                    NewGame();
                }
            }
            static void ShowStats(int wins, int loses, int budget)
            else if (choice == "N")
            {
                Console.WriteLine($"Your record is: {wins} W and {loses} L");
                Console.WriteLine($"Your budget now: {budget}");
                Console.WriteLine("Thanks for playing! Goodbye!");
            }
            else
            {
                Console.Write("Invalid choice. Please enter Y or N.");
                ShowStats();

            }
        }

    }
}

