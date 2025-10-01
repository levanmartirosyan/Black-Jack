using Auth;
using System.Text.Json;

namespace GamePlayer
{
    class Player
    {
        public static double WinBalance(int id, double amount)
        {
            if (File.Exists(CreateUser.FilePath))
            {
                string json = File.ReadAllText(CreateUser.FilePath);
                if (!string.IsNullOrWhiteSpace(json))
                {
                    List<CreateUser> users = JsonSerializer.Deserialize<List<CreateUser>>(json);

                    var user = users.FirstOrDefault(u => u.Id == id);

                    if (user != null)
                    {
                        user.Balance += amount;

                        string updatedJson = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
                        File.WriteAllText(CreateUser.FilePath, updatedJson);

                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"\nCongratulations {user.Username.ToUpper()}, you won {amount}$, now you have - {user.Balance}$.");
                        return user.Balance;
                    }
                }
            }

            return -1;
        }
        public static double LoseBalance(int id, double amount)
        {
            if (File.Exists(CreateUser.FilePath))
            {
                string json = File.ReadAllText(CreateUser.FilePath);
                if (!string.IsNullOrWhiteSpace(json))
                {
                    List<CreateUser> users = JsonSerializer.Deserialize<List<CreateUser>>(json);

                    var user = users.FirstOrDefault(u => u.Id == id);

                    if (user != null)
                    {
                        if (user.Balance >= amount)
                        {
                            user.Balance -= amount;

                            string updatedJson = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
                            File.WriteAllText(CreateUser.FilePath, updatedJson);

                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"\n{user.Username.ToUpper()}, Unfortunately you lost {amount}$, now you have - {user.Balance}$.");
                            return user.Balance;
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nInsufficient balance!");
                        }
                    }
                }
            }

            return -1;
        }
    }
}