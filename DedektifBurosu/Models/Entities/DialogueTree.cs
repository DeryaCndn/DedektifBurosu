
namespace DedektifBurosu.Models.Entities
{
    public class DialogueTree
    {
        public int Id { get; set; }

        public int StoryId { get; set; }
        public Story? Story { get; set; }

        public int CharacterId { get; set; }
        public Character? Character { get; set; }

        public string Name { get; set; } = string.Empty;

        public bool IsSpecial { get; set; } = false;

        public int? StartingNodeId { get; set; }
        public DialogueNode? StartingNode { get; set; }

        public ICollection<DialogueNode> DialogueNodes { get; set; } = new List<DialogueNode>();

        public ICollection<DialogueCondition> Conditions { get; set; } = new List<DialogueCondition>();
    }
}
