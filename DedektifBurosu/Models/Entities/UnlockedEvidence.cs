
namespace DedektifBurosu.Models.Entities
{
    public class UnlockedEvidence
    {
        public int Id { get; set; }

        public int PlayerProgressId { get; set; }

        public PlayerProgress? PlayerProgress { get; set; }

        public int EvidenceId { get; set; }

        public CaseEvidence? Evidence { get; set; }

        public DateTime UnlockedAt { get; set; } = DateTime.Now;
    }
}
