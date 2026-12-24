
namespace DedektifBurosu.Models.Entities
{
    public class DialogueCondition
    {
        public int Id { get; set; }

        public int DialogueTreeId { get; set; }
        public DialogueTree? DialogueTree { get; set; }

        public int RequiredQuestionId { get; set; }
        public DialogueQuestion? RequiredQuestion { get; set; }

        // Aynı numaralı koşullar birlikte tamamlanır (AND).
        // Farklı gruplardan herhangi birinin tamamlanması yeterlidir (OR).
        public int GroupOrder { get; set; }

        // Grup içerisindeki soru sırası.
        public int SequenceOrder { get; set; }
    }
}
