namespace PersonalExpenseTracker.Utilities
{
    public static class ConsoleHelper
    {
        public static string ReadString(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine() ?? string.Empty;
        }

        public static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value))
                    return value;

                Console.WriteLine("Invalid input. Please enter a valid number.");
            }
        }

        public static void ShowMessage(bool success, string message)
        {
            Console.ForegroundColor = success ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey(true);
        }

        public static decimal ReadDecimal(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (decimal.TryParse(Console.ReadLine(), out decimal value))
                    return value;

                Console.WriteLine("Invalid input. Please enter a valid amount.");
            }
        }

        public static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt + " (dd-MM-yyyy, Enter for today): ");
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                    return DateTime.Today;

                if (DateTime.TryParseExact(input.Trim(), "dd-MM-yyyy",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out DateTime date))
                    return date;

                Console.WriteLine("Invalid date. Use format dd-MM-yyyy (e.g., 25-12-2026).");
            }
        }

        public static T ReadEnum<T>(string prompt) where T : struct, Enum
        {
            var values = Enum.GetValues<T>();

            while (true)
            {
                Console.WriteLine(prompt);
                for (int i = 0; i < values.Length; i++)
                    Console.WriteLine($"  {i + 1}. {values[i]}");

                int choice = ReadInt("Choose: ");
                if (choice >= 1 && choice <= values.Length)
                    return values[choice - 1];

                Console.WriteLine("Invalid choice. Try again.");
            }
        }
    }
}