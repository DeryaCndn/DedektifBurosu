namespace DedektifBurosu.Models.Entities
{
    // Hangi sorular seçilince neyin görüneceğini tutar.
    public class VisibilityCondition
    {
        public int Id { get; set; }

        // "Character", "Evidence" veya "Document"
        public string TargetType { get; set; } = string.Empty;

        public int TargetId { get; set; }

        public int RequiredQuestionId { get; set; }
        public DialogueQuestion? RequiredQuestion { get; set; }

        // Aynı gruptaki soruların hepsi seçilmeli.
        public int GroupOrder { get; set; }
    }
}