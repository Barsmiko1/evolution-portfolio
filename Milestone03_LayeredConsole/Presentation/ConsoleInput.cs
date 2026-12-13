using System.Globalization;

namespace Milestone03_LayeredConsole.Presentation
{
    // Helper methods that ask the user for input in the console.
    public static class ConsoleInput
    {
        // Asks for a text. Repeats until the text is not empty.
        public static string ReadText(string question)
        {
            while (true)
            {
                Console.Write(question);
                string text = (Console.ReadLine() ?? "").Trim();
                if (text != "")
                {
                    return text;
                }
                Console.WriteLine("Please type something.");
            }
        }

        // Asks for a whole number.
        public static int ReadInt(string question)
        {
            while (true)
            {
                int number;
                if (int.TryParse(ReadText(question), out number))
                {
                    return number;
                }
                Console.WriteLine("Please type a whole number.");
            }
        }
    }
}
