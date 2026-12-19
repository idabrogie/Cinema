using Cinema.Helpers;
using Cinema.UI;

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
                    case MenuHelpers.Quit:
                        Environment.Exit(0);
                        break;
                    case MenuHelpers.CalculatePrice:
                        PrintPriceInformation();
                        break;
                    case MenuHelpers.CalculatePriceForGroup:
                        CalculateCinemaGroupPrice();
                        break;
                    case MenuHelpers.RepeatTenTimes:
                        RunRepeatTenTimes();
                        break;
                    case MenuHelpers.FindThirdWord:
                        RunGetThirdWord();
                        break;
                    default:
                        _ui.Print("Ogiltig input, prova igen.");
                        break;
                }
            }
            while (true);
        }


        private void RunGetThirdWord()
        {
            _ui.Print("Ange en mening med minst 3 ord.");
            string sentence = Utils.AskForString("mening", _ui);
            string thirdWord = Utils.GetWordInSentence(sentence,3);
            _ui.Print(thirdWord != string.Empty ? thirdWord : "För få ord i meningen.");
        }

        private void RunRepeatTenTimes()
        {
            string input = Utils.AskForString("text", _ui);
            _ui.Print(Utils.RepeatTenTimes(input));
        }


        private void CalculateCinemaGroupPrice()
        {
            uint number = Utils.AskForUInt("antal personer i sällskapet", _ui);
            uint totalFee = 0;
            for (int i = 0; i < number; i++)
            {
                uint age = Utils.AskForUInt("ålder", _ui);
                totalFee += CinemaUtils.CalculatePrice(age);
            }
            _ui.Print($"Antal personer i sällskapet: {number}\nTotalt pris för sällskapet blir: {totalFee} kr");
        }

        private void PrintPriceInformation()
        {
            uint age = Utils.AskForUInt("ålder", _ui);
            _ui.Print(CinemaUtils.PrintPriceInformation(age));
        }

        private void ShowMainMenu()
        {
            _ui.Print("Biomenu");
            _ui.Print("Skriv ett nummer för att göra ditt val:");
            _ui.Print($"{MenuHelpers.CalculatePrice}. Beräkna biljettpris");
            _ui.Print($"{MenuHelpers.CalculatePriceForGroup}. Beräkna biljettpris för ett sällskap");
            _ui.Print($"{MenuHelpers.RepeatTenTimes}. Repetera tio gånger");
            _ui.Print($"{MenuHelpers.FindThirdWord}. Hitta tredje ordet i en mening");
            _ui.Print($"{MenuHelpers.Quit}. Avsluta programmet");
        }
    }
}
