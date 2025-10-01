using System.Text;
using Sounds;

namespace GameLogger
{
    public static class Logger
    {
        private static readonly string LogPath = "Data/logs.txt";

        public static void Log(string message)
        {
            try
            {
                Directory.CreateDirectory("Data");
                using FileStream stream = new FileStream(LogPath, FileMode.Append, FileAccess.Write);
                using StreamWriter writer = new StreamWriter(stream, Encoding.UTF8);

                writer.WriteLine($"[{DateTime.Now}] {message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Logging failed: {ex.Message}");
            }
        }

        public static void LogBet(string username, double amount)
        {
            Log($"{username} placed a bet of ${amount}");
        }

        public static void LogWin(string username, double winnings)
        {
            Log($"{username} won ${winnings}!");
        }

        public static void LogLoss(string username, double loss)
        {
            Log($"{username} lost ${loss}.");
        }

        public static void LogTie(string username, double refund)
        {
            Log($"{username} tied with dealer. ${refund} refunded.");
        }
        public static List<string> GetGameHistory()
        {
            try
            {
                if (!File.Exists(LogPath))
                    return new List<string> { "No game history found." };

                return File.ReadAllLines(LogPath).ToList();
            }
            catch (Exception ex)
            {
                return new List<string> { $"Failed to load history: {ex.Message}" };
            }
        }
        public static void ShowGameHistory()
        {
            var history = GetGameHistory();
            Console.Clear();
            Console.WriteLine("\n--- Game History ---\n");

            foreach (var line in history)
            {
                Console.WriteLine(line);
            }

            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
            SoundManager.PlayMenuSelect();
        }
        public static void ClearLogs()
        {
            try
            {
                if (File.Exists(LogPath))
                {
                    File.WriteAllText(LogPath, string.Empty);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\nAll logs have been cleared.");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Log file doesn't exist.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error clearing logs: {ex.Message}");
            }
        }

    }
}