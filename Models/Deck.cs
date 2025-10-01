using GameCard;

namespace GameDeck
{
    class Deck
    {
        public List<Card> Cards { get; set; }

        public Deck() { 
            Cards = new List<Card>();
            CreateDeck();
        }

        public void CreateDeck()
        {
            string[] suits = { "♠", "♥", "♦", "♣" };
            string[] ranks = { "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K", "A" };

            foreach (string suit in suits)
            {
                foreach (string rank in ranks)
                {
                    Cards.Add(new Card { Suit = suit, Rank = rank });
                }
            }

            Shuffle();
        }

        public void Shuffle()
        {
            Random rand = new Random();
            int n = Cards.Count;
            while (n > 1) {
                n--;
                int k = rand.Next(n + 1);
                var value = Cards[k];
                Cards[k] = Cards[n];
                Cards[n] = value;
            }
        }

        public Card DealCard()
        {
            if (Cards.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\nDeck is empty. Reshuffling a new deck...");
                Console.ResetColor();

                CreateDeck(); 
            }

            var card = Cards[0];
            Cards.RemoveAt(0);
            return card;
        }
    }
}