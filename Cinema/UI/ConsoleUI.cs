using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema.UI
{
    public class ConsoleUI
    {
        public void Print(string message)
        {
            Console.WriteLine(message);
        }

        public string ReadInput()
        {
            return Console.ReadLine() ?? string.Empty;
        }
    }
}
