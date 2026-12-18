using Cinema.UI;

namespace Cinema
{
    public static class Utils
    {
        public static string AskForString(string prompt, ConsoleUI ui)
        {
            string answer;
            bool success = false;
            do
            {
                ui.Print($"{prompt}: ");
                answer = ui.ReadInput();

                if (string.IsNullOrWhiteSpace(answer))
                    ui.Print($"You must enter a valid {prompt}");
                else
                    success = true;
            }
            while (!success);

            return answer;
        }

        public static uint AskForUInt(string prompt, ConsoleUI ui)
        {
            do
            {
                string input = AskForString(prompt, ui);

                if (uint.TryParse(input, out uint result))
                {
                    return result;
                }
                else
                {
                    ui.Print($"Not a valid {prompt}");
                }
            }
            while (true);
        }

        public static string RepeatTenTimes(string input)
        {
            string returnString = string.Empty;
            for (int i = 0; i < 10; i++)
            {
                returnString += $"{i+1}.{input} ";
            }
            return returnString.Trim();
        }

        public static string GetThirdWord(string sentence)
        {
            var words = sentence.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (words.Length < 3)
            {
                return string.Empty;
            }
            return words[2];
       
        }
    }
}
