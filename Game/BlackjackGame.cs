using Auth;
using GameCard;
using GameDeck;
using GameLogger;
using GamePlayer;
using Sounds;

namespace Game
{
    public class GameEngine
    {
        private Deck deck;
        private List<Card> playerHand;
        private List<Card> dealerHand;
        private int playerId;
        private string PlayerName { get; set; }
        private double currentBet;

        public GameEngine(int playerId, string playerName)
        {
            this.playerId = playerId;
            this.PlayerName = playerName;
            deck = new Deck();
            playerHand = new List<Card>();
            dealerHand = new List<Card>();
        }

        public void StartGame()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("| Welcome to Blackjack |");
            double userBalance = UserProfile.CheckBalance(playerId);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nYour balance is - {userBalance}$");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nChoose your bet:");
            Console.WriteLine("1. $10\n2. $100\n3. $1000\n4. Custom amount");
            Console.Write(">> ");

            Console.ForegroundColor = ConsoleColor.Green;
            int choice = int.Parse(Console.ReadLine());
            switch (choice)
            {
                case 1: 
                    currentBet = 10;
                    SoundManager.PlayMenuSelect();
                    break;
                case 2: 
                    currentBet = 100;
                    SoundManager.PlayMenuSelect();
                    break;
                case 3: 
                    currentBet = 1000;
                    SoundManager.PlayMenuSelect();
                    break;
                case 4:
                    SoundManager.PlayMenuSelect();
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Enter custom bet amount: $");
                    Console.Write(">> ");

                    Console.ForegroundColor = ConsoleColor.Green;
                    currentBet = double.Parse(Console.ReadLine());
                    SoundManager.PlayMenuSelect();
                    break;
                default:
                    SoundManager.PlayMenuSelect();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nInvalid choice. Betting $10 by default.");
                    currentBet = 10;
                    break;
            }

            double currentBalance = UserProfile.CheckBalance(playerId);
            if (currentBalance < currentBet)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nInsufficient balance!");
                return;
            }

            Player.LoseBalance(playerId, currentBet);
            Logger.LogBet($"{playerId} - {PlayerName}", currentBet);

            playerHand.Clear();
            dealerHand.Clear();

            playerHand.Add(deck.DealCard());
            playerHand.Add(deck.DealCard());

            dealerHand.Add(deck.DealCard());
            dealerHand.Add(deck.DealCard());

            PlayTurns();
        }

        private void PlayTurns()
        {
            while (true)
            {
                Console.Clear();
                ShowHands();

                int playerValue = CalculateHandValue(playerHand);
                if (playerValue > 21)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nYou busted! Dealer wins.");
                    SoundManager.PlayLose();
                    Logger.LogLoss($"{playerId} - {PlayerName}", currentBet);
                    return;
                }

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\nDo you want to [H]it or [S]tand?");

                Console.Write(">> ");
                Console.ForegroundColor = ConsoleColor.Green;
                string action = Console.ReadLine().ToUpper();

                if (action == "H")
                {
                    var card = deck.DealCard();
                    playerHand.Add(card);
                    Logger.Log($"{playerId} - {PlayerName} Hit and drew card {card}.");
                }
                else if (action == "S")
                {
                    Logger.Log($"{playerId} - {PlayerName} Chose to Stand.");
                    break;
                }
            }

            while (CalculateHandValue(dealerHand) < 17)
            {
                var card = deck.DealCard();
                dealerHand.Add(card);
                Logger.Log($"Dealer drew card {card}.");
            }

            DetermineWinner();
        }

        private void DetermineWinner()
        {
            int playerValue = CalculateHandValue(playerHand);
            int dealerValue = CalculateHandValue(dealerHand);

            Console.Clear();
            ShowHands();

            if (playerValue > 21)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nYou busted. Dealer wins.");
                SoundManager.PlayLose();
                Logger.LogLoss($"{playerId} - {PlayerName}", currentBet);
            }
            else if (dealerValue > 21 || playerValue > dealerValue)
            {
                
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nYou win!");
                Player.WinBalance(playerId, currentBet * 2);
                SoundManager.PlayWin();
                Logger.LogWin($"{playerId} - {PlayerName}", currentBet * 2);
            }
            else if (dealerValue > playerValue)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nDealer wins.");
                SoundManager.PlayLose();
                Logger.LogLoss($"{playerId} - {PlayerName}", currentBet);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\nIt's a tie!");
                SoundManager.PlayWin();
                Player.WinBalance(playerId, currentBet);
                Logger.LogTie($"{playerId} - {PlayerName}", currentBet);
            }
        }

        public void ShowHands()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Your Hand:");
            foreach (var card in playerHand)
                Console.WriteLine(card);
            Console.WriteLine("Total: " + CalculateHandValue(playerHand));

            Console.WriteLine("\nDealer's Hand:");
            foreach (var card in dealerHand)
                Console.WriteLine(card);
            Console.WriteLine("Total: " + CalculateHandValue(dealerHand));
        }

        public int CalculateHandValue(List<Card> hand)
        {
            int value = 0;
            int aceCount = 0;

            foreach (var card in hand)
            {
                value += card.Value;
                if (card.Rank == "A") aceCount++;
            }

            while (value > 21 && aceCount > 0)
            {
                value -= 10;
                aceCount--;
            }

            return value;
        }
    }

}