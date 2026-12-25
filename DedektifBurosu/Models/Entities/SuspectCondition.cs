namespace DedektifBurosu.Models.Entities
{
    // Şahidin hangi delil veya soruyla şüpheli olacağını tutar.
    public class SuspectCondition
    {
        public int Id { get; set; }

        public int CharacterId { get; set; }
        public Character? Character { get; set; }

        // İkisinden yalnızca biri dolu olur.
        public int? RequiredQuestionId { get; set; }
        public DialogueQuestion? RequiredQuestion { get; set; }

        public int? RequiredEvidenceId { get; set; }
        public CaseEvidence? RequiredEvidence { get; set; }

        // Aynı gruptakilerin hepsi gerekir.
        public int GroupOrder { get; set; }
    }
}