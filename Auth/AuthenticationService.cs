using System.Text.Json;
using System.Linq;


namespace Auth
{
    class CreateUser
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public double Balance { get; set; }

        public static string FilePath = "Data/users.json";

        public CreateUser(int id, string username, string password, double balance)
        {
            Id = id;
            Username = username;
            Password = password;
            Balance = balance;
        }

        public static void SaveUser(CreateUser newUser)
        {
            List<CreateUser> users = new List<CreateUser>();

            if (File.Exists(FilePath))
            {
                string json = File.ReadAllText(FilePath);
                if (!string.IsNullOrWhiteSpace(json))
                {
                    users = JsonSerializer.Deserialize<List<CreateUser>>(json);
                }
            }
            else
            {
                Directory.CreateDirectory("Data");
                File.WriteAllText(FilePath, "[]");
            }

            if (users.Any(user => user.Username.Equals(newUser.Username, StringComparison.OrdinalIgnoreCase)))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nUsername '{newUser.Username}' already exists! Please choose a different username.");
                return;
            }

            users.Add(newUser);

            string updatedJson = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FilePath, updatedJson);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nNew User '{newUser.Username}' Has Been Created!");
            Console.WriteLine($"\nWelcome - {newUser.Username}!");
        }
    }
    class AuthenticateUser
    {
        public string Username { get; set; }
        public string Password { get; set; }

        public AuthenticateUser(string username, string password)
        {
            Username = username;
            Password = password;
        }

        public static (bool, int) LogIn(string username, string password)
        {
            if (File.Exists(CreateUser.FilePath))
            {
                string json = File.ReadAllText(CreateUser.FilePath);
                if (!string.IsNullOrWhiteSpace(json))
                {
                    List<CreateUser> users = JsonSerializer.Deserialize<List<CreateUser>>(json);

                    var user = users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) && u.Password == password);
                    if (user != null)
                    {
                        return (true, user.Id);
                    }
                }
            }
            return (false, -1);
        }
    }
    class UserProfile
    {
        public int Id { get; set; }

        public UserProfile(int id) { 
            Id = id; 
        }

        public static double CheckBalance(int id) {
            if (File.Exists(CreateUser.FilePath))
            {
                string json = File.ReadAllText(CreateUser.FilePath);
                if (!string.IsNullOrWhiteSpace(json))
                {
                    List<CreateUser> users = JsonSerializer.Deserialize<List<CreateUser>>(json);

                    var user = users.FirstOrDefault(u => u.Id == id);
                    
                        return user.Balance;
                }
            }
            return -1;
        }
        public static double AddBalance(int id, double amount)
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
                        Console.WriteLine($"\n{user.Username.ToUpper()}, you deposited {amount}$, now you have - {user.Balance}$.");
                        return user.Balance;
                    }
                }
            }

            return -1;  
        }     
        public static double WithdrawBalance(int id, double amount)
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
                        if (user.Balance >= amount) {
                            user.Balance -= amount;

                            string updatedJson = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
                            File.WriteAllText(CreateUser.FilePath, updatedJson);

                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"\n{user.Username.ToUpper()}, you withdrew {amount}$, now you have - {user.Balance}$.");
                            return user.Balance;
                        } else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nInsufficient balance!");
                        }
                    }
                }
            }

            return -1;  
        }
        public static void Spinner(int duration)
        {
            var symbols = new[] { "/", "-", "\\", "|" };
            int counter = 0;
            int time = 0;
            while (time < duration)
            {
                Console.Write(symbols[counter % symbols.Length]);
                Thread.Sleep(100);
                Console.Write("\b"); 
                counter++;
                time += 100;
            }
        }

    }
}