using Cinema.UI;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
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

            _ui.Print("not implementes yet");
        }

        private void RepeatTenTimes()
        {
            _ui.Print("not implementes yet");
        }

        private void CalculateCinemaGroupPrice()
        {
            uint number = Utils.AskForUInt("antal personer i sällskapet", _ui);
            uint totalFee = 0;
            for (int i = 0; i < number; i++)
            {
                uint age = Utils.AskForUInt("ålder", _ui);
                totalFee += CinemaUtils.CalculateFee(age);
            }
            _ui.Print($"Antal personer i sällskapet: {number}\nTotalt pris för sällskapet blir: {totalFee} kr");
        }

        private void CheckRecuedFee()
        {
            uint age = Utils.AskForUInt("ålder", _ui);

            _ui.Print(CinemaUtils.PrintFee(age));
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
