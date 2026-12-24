
namespace DedektifBurosu.Models.Entities
{
    public class UnlockedCharacter
    {
        public int Id { get; set; }

        public int PlayerProgressId { get; set; }

        public PlayerProgress? PlayerProgress { get; set; }

        public int CharacterId { get; set; }

        public Character? Character { get; set; }

        public DateTime UnlockedAt { get; set; } = DateTime.Now;
    }
}
