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
                        RunRepeatTenTimes();
                        break;
                    case "4":
                        RunGetThirdWord();
                        break;
                    default:
                        _ui.Print("Invalid option. Please try again.");
                        break;
                }
            }
            while (true);
        }


        private void RunGetThirdWord()
        {
            _ui.Print("Ange en mening med minst 3 ord.");
            string sentence = Utils.AskForString("mening", _ui);
            string thirdWord = Utils.GetThirdWord(sentence);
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
            _ui.Print("Biomenu");
            _ui.Print("Skriv ett nummer för att göra ditt val:");
            _ui.Print("1. Beräkna biljettpris");
            _ui.Print("2. Beräkna biljettpris för ett sällskap");
            _ui.Print("3. Repetera tio gånger");
            _ui.Print("4. Hitta tredje ordet i en mening");
            _ui.Print("0. Avsluta programmet");
        }
    }
}
