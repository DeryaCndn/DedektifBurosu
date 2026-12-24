
namespace DedektifBurosu.Models.Entities
{
    public class DialogueNode
    {
        public int Id { get; set; }

        public int DialogueTreeId { get; set; }
        public DialogueTree? DialogueTree { get; set; }

        public int? ParentNodeId { get; set; }
        public DialogueNode? ParentNode { get; set; }

        public ICollection<DialogueNode> ChildNodes { get; set; } = new List<DialogueNode>();

        public string Text { get; set; } = string.Empty;

        public bool IsStartingNode { get; set; } = false;

        public ICollection<DialogueQuestion> DialogueQuestions { get; set; } = new List<DialogueQuestion>();
    }
}
