using Cinema.UI;
using System;
using System.Collections.Generic;
using System.Text;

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
    }
}
