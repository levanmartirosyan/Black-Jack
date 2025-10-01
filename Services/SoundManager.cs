using System.Media;

namespace Sounds
{
    public static class SoundManager
    {
        public static bool SoundEnabled { get; set; } = true;

        public static void Play(string filePath)
        {
            if (!SoundEnabled) return;

            try
            {
                using (SoundPlayer player = new SoundPlayer(filePath))
                {
                    player.Play();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Sound error: {ex.Message}");
            }
        }

        public static void PlayMenuSelect() => Play("Services/Sounds/menu_select.wav");
        public static void PlayWin() => Play("Services/Sounds/win.wav");
        public static void PlayLose() => Play("Services/Sounds/lose.wav");
        public static void PlayShuffle() => Play("Services/Sounds/shuffle.wav");
        public static void PlayCardDeal() => Play("Services/Sounds/card_deal.wav");
    }
}
