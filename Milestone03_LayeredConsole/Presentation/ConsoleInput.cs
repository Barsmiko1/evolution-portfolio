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

        // Asks for an amount of money. Both 2.50 and 2,50 are accepted.
        public static decimal ReadAmount(string question)
        {
            while (true)
            {
                string text = ReadText(question).Replace(',', '.');
                decimal amount;
                if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out amount))
                {
                    return amount;
                }
                Console.WriteLine("Please type a number, for example 12.50");
            }
        }

        // Asks for a date like 2026-12-13. Empty answer means today.
        public static DateTime ReadDate(string question)
        {
            while (true)
            {
                Console.Write(question);
                string text = (Console.ReadLine() ?? "").Trim();
                if (text == "")
                {
                    return DateTime.Today;
                }

                DateTime date;
                if (DateTime.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                {
                    return date;
                }
                Console.WriteLine("Please type the date like 2026-12-13");
            }
        }

        // Asks for a password and shows * instead of the letters.
        // If the input is not a real keyboard (for example a test file), it just reads a line.
        public static string ReadPassword(string question)
        {
            Console.Write(question);
            if (Console.IsInputRedirected)
            {
                return Console.ReadLine() ?? "";
            }

            string password = "";
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter)
                {
                    break;
                }
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password = password.Substring(0, password.Length - 1);
                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    password = password + key.KeyChar;
                    Console.Write("*");
                }
            }
            Console.WriteLine();
            return password;
        }
    }
}
