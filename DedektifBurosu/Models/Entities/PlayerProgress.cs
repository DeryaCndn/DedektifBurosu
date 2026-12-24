
namespace DedektifBurosu.Models.Entities
{
    public class PlayerProgress
    {
        public int Id { get; set; }

        // Oyuncuyu giriş yapmadan tanımak için
        public Guid SessionKey { get; set; } = Guid.NewGuid();

        public int StoryId { get; set; }
        public Story? Story { get; set; }

        public DateTime StartedAt { get; set; } = DateTime.Now;

        public DateTime LastActivityAt { get; set; } = DateTime.Now;

        public DateTime? CompletedAt { get; set; }

        // InProgress, Completed
        public string Status { get; set; } = "InProgress";

        public int? EndingId { get; set; }
        public Ending? Ending { get; set; }
    }
}
