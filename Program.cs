using System;
using Auth;
using Game;
using GameLogger;
using Sounds;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        bool exit = true;
       string menu = "";

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Welcome To BlackJack Game!");
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("\nTo play the game you need to Log In or Sign Up!");

        while (exit) {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nChoose the Option");
            Console.WriteLine("1: Create User.");
            Console.WriteLine("2: Log In.");
            Console.WriteLine("3: Exit.");
            Console.Write(">> ");
            Console.ForegroundColor = ConsoleColor.Green;
            menu = Console.ReadLine();

            switch (menu)
            {
                case "1":
                    SoundManager.PlayMenuSelect();
                    Random randomId = new Random();
                    int id = randomId.Next(1, 100000);

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write("\nEnter Username: ");
                    Console.ForegroundColor = ConsoleColor.Green;
                    string userName = Console.ReadLine();
                    SoundManager.PlayMenuSelect();

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write("Enter Password: ");
                    Console.ForegroundColor = ConsoleColor.Green;
                    string password = Console.ReadLine();
                    SoundManager.PlayMenuSelect();

                    if (id != 0 && !string.IsNullOrWhiteSpace(userName) && !string.IsNullOrWhiteSpace(password))
                    {
               
                        if (password.Length < 8)
                        {
                            UserProfile.Spinner(1000);
                            Console.Clear();
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nPassword must be at least 8 characters long!");
                        }
                        else
                        {
                            UserProfile.Spinner(2000);
                            Console.Clear();
                            CreateUser newUser = new CreateUser(id, userName, password, 0);

                            CreateUser.SaveUser(newUser);
                        }
                    }
                    break; 

                case "2":
                    SoundManager.PlayMenuSelect();
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write("\nEnter Username: ");
                    Console.ForegroundColor = ConsoleColor.Green;
                    string LogInuserName = Console.ReadLine();
                    SoundManager.PlayMenuSelect();

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write("Enter Password: ");
                    Console.ForegroundColor = ConsoleColor.Green;
                    string LogInpassword = Console.ReadLine();
                    SoundManager.PlayMenuSelect();

                    var (isAuthenticated, userId) = AuthenticateUser.LogIn(LogInuserName, LogInpassword);

                    if (isAuthenticated)
                    {
                        UserProfile.Spinner(2000);
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\nLogin Successful!");
                        Console.WriteLine($"\nWelcome Back - {LogInuserName.ToUpper()}!");

                        while (isAuthenticated)
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("\n| BlackJack Game |");
                            Console.WriteLine("\nChoose the Option");
                            Console.WriteLine("1: Play.");
                            Console.WriteLine("2: Profile.");
                            Console.WriteLine("3: Game Settings.");
                            Console.WriteLine("4: Log Out.");
                            Console.Write(">> ");
                            Console.ForegroundColor = ConsoleColor.Green;
                            menu = Console.ReadLine();
                            bool profileMenu = true;
                            bool gameMenu = true;

                            switch (menu) {
                                case "1":
                                    SoundManager.PlayMenuSelect();
                                    UserProfile.Spinner(700);
                                    Console.Clear();
                                    Console.WriteLine("Welcome to Blackjack!");
                                    GameEngine game = new GameEngine(userId, LogInuserName.ToUpper());

                                    bool playAgain = true;
                                    while (playAgain)
                                    {
                                        game.StartGame();
                                        Console.ForegroundColor = ConsoleColor.Yellow;
                                        Console.WriteLine("\nDo you want to play again? (Y/N): ");
                                        Console.Write(">> ");
                                        Console.ForegroundColor = ConsoleColor.Green;
                                        string input = Console.ReadLine().ToUpper();
                                        playAgain = (input == "Y");
                                        SoundManager.PlayMenuSelect();
                                    }
                                    Console.Clear();
                                    Console.ForegroundColor = ConsoleColor.Green;
                                    Console.WriteLine("\nThanks for playing!");
                                    break;

                                case "2":
                                    SoundManager.PlayMenuSelect();
                                    while (profileMenu)
                                    {
                                        Console.ForegroundColor = ConsoleColor.Yellow;
                                        Console.WriteLine("\n| Profile |");
                                        Console.WriteLine("\nChoose the Option");
                                        Console.WriteLine("1: Check Balance.");
                                        Console.WriteLine("2: Add Balance.");
                                        Console.WriteLine("3: Withdraw Balance.");
                                        Console.WriteLine("4: Back");
                                        Console.Write(">> ");
                                        Console.ForegroundColor = ConsoleColor.Green;
                                        menu = Console.ReadLine();
                                        switch (menu)
                                        {
                                            case "1":
                                                SoundManager.PlayMenuSelect();
                                                Console.Clear();
                                                UserProfile.Spinner(700);
                                                Console.Clear();
                                                double balance = UserProfile.CheckBalance(userId);
                                                Console.ForegroundColor = ConsoleColor.Green;
                                                Console.WriteLine($"\n{LogInuserName.ToUpper()}, your balance is - {balance}$");
                                                break;
                                            case "2":
                                                SoundManager.PlayMenuSelect();
                                                Console.Clear();
                                                Console.ForegroundColor = ConsoleColor.Yellow;
                                                Console.WriteLine("\nEnter amount: ");
                                                Console.Write(">> ");
                                                Console.ForegroundColor = ConsoleColor.Green;  
                                                double amount = double.Parse(Console.ReadLine());
                                                SoundManager.PlayMenuSelect();

                                                UserProfile.Spinner(1000);
                                                Console.Clear();
                                                UserProfile.AddBalance(userId, amount);
                                                break;    
                                            case "3":
                                                SoundManager.PlayMenuSelect();
                                                Console.Clear();
                                                Console.ForegroundColor = ConsoleColor.Yellow;
                                                Console.WriteLine("\nEnter amount: ");
                                                Console.Write(">> ");
                                                Console.ForegroundColor = ConsoleColor.Green;
                                                double withdrawAmount = double.Parse(Console.ReadLine());
                                                SoundManager.PlayMenuSelect();

                                                UserProfile.Spinner(1000);
                                                Console.Clear();
                                                UserProfile.WithdrawBalance(userId, withdrawAmount);
                                                break;

                                            case "4":
                                                SoundManager.PlayMenuSelect();
                                                Console.Clear();
                                                profileMenu = false;
                                                break;
                                        }
                                    }
 
                                    break;

                                case "3":
                                    SoundManager.PlayMenuSelect();
                                    while (gameMenu)
                                    {
                                        Console.ForegroundColor = ConsoleColor.Yellow;
                                        Console.WriteLine("\n| Game Settings |");
                                        Console.WriteLine("\nChoose the Option");
                                        Console.WriteLine("1: Game History.");
                                        Console.WriteLine("2: Clear History.");
                                        Console.WriteLine("3: Sounds.");
                                        Console.WriteLine("4: Back");
                                        Console.Write(">> ");

                                        Console.ForegroundColor = ConsoleColor.Green;
                                        menu = Console.ReadLine();
                                        switch (menu)
                                        {
                                            case "1":
                                                SoundManager.PlayMenuSelect();
                                                UserProfile.Spinner(500);
                                                Console.Clear();
                                                Logger.ShowGameHistory();
                                                break;    
                                            case "2":
                                                SoundManager.PlayMenuSelect();
                                                UserProfile.Spinner(500);
                                                Console.Clear();
                                                Logger.ClearLogs();
                                                break;
                                            case "3":
                                                Console.Clear();
                                                SoundManager.SoundEnabled = !SoundManager.SoundEnabled;
                                                UserProfile.Spinner(500);
                                                Console.ForegroundColor = ConsoleColor.Green;
                                                Console.Clear();
                                                Console.WriteLine(SoundManager.SoundEnabled ? "\n🔊 Sounds Enabled" : "\n🔇 Sounds Disabled");
                                                Console.ResetColor();
                                                Thread.Sleep(1000);
                                                break;


                                            case "4":
                                                SoundManager.PlayMenuSelect();
                                                Console.Clear();
                                                gameMenu = false;
                                                break;
                                        }
                                    }
                                    break;

                                case "4":
                                    SoundManager.PlayMenuSelect();
                                    UserProfile.Spinner(300);
                                    Console.Clear();
                                    isAuthenticated = false;
                                    Console.ForegroundColor = ConsoleColor.Green;
                                    Logger.ClearLogs();
                                    Console.WriteLine("\nLogging Out...");
                                    Console.WriteLine($"GoodBye - {LogInuserName.ToUpper()}");
                                    break;
                            }
                        }
                    }
                    else
                    {
                        UserProfile.Spinner(1000);
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nInvalid Username or Password.");
                    }
                    break; 
                    
                case "3":
                    Console.Clear();
                    SoundManager.PlayMenuSelect();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\nGoodBye!");
                    exit = false;
                    Console.ForegroundColor = ConsoleColor.White;
                    break;

                default:
                    exit = false;
                    SoundManager.PlayMenuSelect();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Unknown Option!");
                    Console.ResetColor();
                    break;
            }
        }
    }
}