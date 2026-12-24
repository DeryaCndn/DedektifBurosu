
namespace DedektifBurosu.Models.Entities
{
    public class DialogueQuestion
    {
        public int Id { get; set; }

        public int DialogueNodeId { get; set; }

        public DialogueNode? DialogueNode { get; set; }

        public string QuestionText { get; set; } = string.Empty;

        public int NextNodeId { get; set; }

        public DialogueNode? NextNode { get; set; }

        public int DisplayOrder { get; set; }
    }
}
