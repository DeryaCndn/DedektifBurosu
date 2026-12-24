
namespace DedektifBurosu.Models.Entities
{
    public class DialogueAction
    {
        public int Id { get; set; }

        public int DialogueQuestionId { get; set; }
        public DialogueQuestion? DialogueQuestion { get; set; }

        // UnlockCharacter, UnlockEvidence, UnlockDocument,
        // UnlockDialogue, CompleteStory vb.
        public string ActionType { get; set; } = string.Empty;

        // Character, Evidence, Document, DialogueTree, Ending vb.
        public string TargetType { get; set; } = string.Empty;

        // İşlem yapılacak kaydın Id değeri
        public int? TargetId { get; set; }

        // Gerekirse ek bilgi veya değer
        public string? Value { get; set; }
    }
}
