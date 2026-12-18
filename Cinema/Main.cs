using Cinema.UI;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema
{
    internal class Main
    {
        private ConsoleUI _ui;
        public Main(ConsoleUI ui)
        {
            _ui = ui;

        }

        public void Run()
        {
            do
            {
                ShowMainMenu();

                string input = _ui.ReadInput();

                switch (input)
                {
                    case "0":
                        Environment.Exit(0);
                        break;
                    case "1":
                        CheckRecuedFee();
                        break;
                    case "2":
                        CalculateCinemaGroupPrice();
                        break;
                    case "3":
                        RepeatTenTimes();
                        break;
                    case "4":
                        GetThirdWord();
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
            while (true);
        }


        private void GetThirdWord()
        {

            throw new NotImplementedException();
        }

        private void RepeatTenTimes()
        {
            throw new NotImplementedException();
        }

        private void CalculateCinemaGroupPrice()
        {
            throw new NotImplementedException();
        }

        private void CheckRecuedFee()
        {
            throw new NotImplementedException();
        }

        private void ShowMainMenu()
        {
            Console.WriteLine("Cinema Menu");
            Console.WriteLine("Enter a number to choose between those options:");
            Console.WriteLine("1. Check Reduced Fee");
            Console.WriteLine("2. Calculate Cinema Group Price");
            Console.WriteLine("3. Repeat Ten Times");
            Console.WriteLine("4. Get Third Word");
            Console.WriteLine("Enter 0 to quit");

            Console.Write("Select an option: ");
        }
    }
}
