
namespace DedektifBurosu.Models.Entities
{
    public class UnlockedDialogue
    {
        public int Id { get; set; }

        public int PlayerProgressId { get; set; }

        public PlayerProgress? PlayerProgress { get; set; }

        public int DialogueTreeId { get; set; }

        public DialogueTree? DialogueTree { get; set; }

        public DateTime UnlockedAt { get; set; } = DateTime.Now;
    }
}
