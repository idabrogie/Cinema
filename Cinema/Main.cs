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
                        GetThirdWord();
                        break;
                    default:
                        _ui.Print("Invalid option. Please try again.");
                        break;
                }
            }
            while (true);
        }


        private void GetThirdWord()
        {

            _ui.Print("not implementes yet");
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
            _ui.Print("Cinema Menu");
            _ui.Print("Enter a number to choose between those options:");
            _ui.Print("1. Check Reduced Fee");
            _ui.Print("2. Calculate Cinema Group Price");
            _ui.Print("3. Repeat Ten Times");
            _ui.Print("4. Get Third Word");
            _ui.Print("Enter 0 to quit");

            _ui.Print("Select an option: ");
        }
    }
}
