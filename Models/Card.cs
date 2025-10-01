namespace GameCard
{
    public class Card
    {
        public string Suit { get; set; }  
        public string Rank { get; set; }


        public int Value
        {
            get
            {
                return Rank switch
                {
                    "A" => 11,
                    "K" => 10,
                    "Q" => 10,
                    "J" => 10,
                    _ => int.TryParse(Rank, out int result) ? result : 0
                };
            }
        }

        public override string ToString() => $"{Rank}{Suit}";
    }
}