using Cinema.UI;

namespace Cinema
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ConsoleUI ui = new ConsoleUI();
            Main main = new Main(ui);
            main.Run();
        }

    }
}
