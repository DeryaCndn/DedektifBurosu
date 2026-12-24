
namespace DedektifBurosu.Models.Entities
{
    public class UsedQuestion
    {
        public int Id { get; set; }

        public int PlayerProgressId { get; set; }

        public PlayerProgress? PlayerProgress { get; set; }

        public int DialogueQuestionId { get; set; }

        public DialogueQuestion? DialogueQuestion { get; set; }

        public DateTime UsedAt { get; set; } = DateTime.Now;
    }
}
