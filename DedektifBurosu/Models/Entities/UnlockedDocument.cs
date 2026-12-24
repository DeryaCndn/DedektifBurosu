namespace DedektifBurosu.Models.Entities
{
    public class UnlockedDocument
    {
        public int Id { get; set; }

        public int PlayerProgressId { get; set; }
        public PlayerProgress? PlayerProgress { get; set; }

        public int OfficialDocumentId { get; set; }
        public OfficialDocument? OfficialDocument { get; set; }

        public DateTime UnlockedAt { get; set; } = DateTime.Now;
    }
}