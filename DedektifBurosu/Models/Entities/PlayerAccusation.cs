
namespace DedektifBurosu.Models.Entities
{
    public class PlayerAccusation
    {
        public int Id { get; set; }

        // Oyuncunun ilerleme kaydı
        public int PlayerProgressId { get; set; }
        public PlayerProgress? PlayerProgress { get; set; }

        // Oyuncunun suçladığı karakter
        public int AccusedCharacterId { get; set; }
        public Character? AccusedCharacter { get; set; }

        // Suçlama sonucu: Successful, Partial, Failed
        public string Result { get; set; } = string.Empty;

        public DateTime AccusedAt { get; set; } = DateTime.Now;
    }
}
