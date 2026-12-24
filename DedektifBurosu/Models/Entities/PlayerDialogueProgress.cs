
namespace DedektifBurosu.Models.Entities
{
    public class PlayerDialogueProgress
    {
        public int Id { get; set; }

        public int PlayerProgressId { get; set; }
        public PlayerProgress? PlayerProgress { get; set; }

        public int DialogueTreeId { get; set; }
        public DialogueTree? DialogueTree { get; set; }

        // Oyuncunun şu anda bulunduğu diyalog kutusu
        public int? CurrentNodeId { get; set; }
        public DialogueNode? CurrentNode { get; set; }

        public DateTime LastUpdatedAt { get; set; } = DateTime.Now;
    }
}
