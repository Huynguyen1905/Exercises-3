using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tài_xỉu
{
    internal class Program
    {
        static int wins;
        static int losses;
        static int budget = 100;
        static void Main(string[] args)
        {
            Dice_game();
        }
        static void Dice_game()
        {
            Console.WriteLine("1-Rules");
            Console.WriteLine("2-New game");
            string choice = Console.ReadLine();
            if (choice == "1")
            {
                ShowRules();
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
        static void ShowRules()
        {
            Console.WriteLine("Rules:");
            Console.WriteLine("1. The game is played with 2 six-sided dice.");
            Console.WriteLine("2. Players can bet on 'Tài' (Big),'Xỉu' (Small) or '5'.");
            Console.WriteLine("3. 'Tài' wins if the total of the three dice is between 6 and 12.");
            Console.WriteLine("4. 'Xỉu' wins if the total of the three dice is between 1 and 4.");
            Console.WriteLine("You will get/loss 5 for every wins/losses");
            Console.WriteLine("5. If the total is 5 and your guess is correct, you'll get x3 of your bet." +
                "If not,that game will be count as a lose");
            Console.WriteLine("6. Players can place bets before each round.");
            Console.WriteLine("7. The game continues until the player decides to stop or runs out of money.");
            Console.WriteLine("Good luck!(*^_^*)");
            NewGame();
        }
        static void NewGame()
        {
            Random rand = new Random();
            int dice1 = rand.Next(6) + 1;
            int dice2 = rand.Next(6) + 1;
            int total = dice1 + dice2;
            int bet;
            string input;

            do
            {
                Console.WriteLine("What you wanna bet\n[1]Tài\n[2]Xỉu\n[3]5");
                input = Console.ReadLine();
            }
            while (!(int.TryParse(input, out bet) && bet >= 1 && bet <= 3));
            if (bet == 1 && total >= 6 && total <= 12)
            {
                wins++;
                budget += 5;
                Console.WriteLine($"You win! The total is {total}. Your budget is now {budget}.");
            }
            else if (bet == 2 && total >= 1 && total <= 4)
            {
                wins++;
                budget += 5;
                Console.WriteLine($"You win! The total is {total}. Your budget is now {budget}.");
            }
            else if (bet == 3 && total == 5)
            {
                wins++;
                budget += 15;
                Console.WriteLine($"You win! The total is {total}. Your budget is now {budget}.");
            }
            else
            {
                losses++;
                budget -= 5;
                Console.WriteLine($"You lose! The total is {total}. Your budget is now {budget}.");
            }
            Console.WriteLine("Another game? [Y/N]");
            string again = Console.ReadLine();
            if (again.ToUpper() == "Y" && budget > 0)
            {
                NewGame();
            }
            else if (budget <= 0)
            {
                Console.WriteLine("You are out of money! Game over.");
            }
            else
            {
                Console.WriteLine($"Thanks for playing!");
                Console.WriteLine($"Total wins: {wins}, Total losses: {losses}; Budget: {budget}");

            }

        }
    }
}



