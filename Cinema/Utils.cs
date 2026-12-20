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
                ui.Print($"Ange {prompt}: ");
                answer = ui.ReadInput();

                if (string.IsNullOrWhiteSpace(answer))
                    ui.Print($"Du behöver ange ett giltigt värde för {prompt}");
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
                    ui.Print($"Ogiltigt värde för {prompt}");
                }
            }
            while (true);
        }

        public static string RepeatTenTimes(string input)
        {
            if (string.IsNullOrEmpty(input.Trim()))
            {
                return string.Empty;
            }
            string returnString = string.Empty;
            for (int i = 0; i < 10; i++)
            {
                returnString += $"{i+1}.{input} ";
            }
            return returnString.Trim();
        }

        public static string GetWordInSentence(string sentence, int wordNumber)
        {
            var words = sentence.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (words.Length < wordNumber)
            {
                return string.Empty;
            }
            return words[wordNumber-1];
       
        }
    }
}
