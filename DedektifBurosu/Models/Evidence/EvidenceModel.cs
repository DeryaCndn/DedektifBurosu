namespace DedektifBurosu.Models.Evidence
{
    public class EvidenceModel
    {
        public int Id { get; set; }

        public int CaseId { get; set; }

        public string Title { get; set; } = "";

        public string Description { get; set; } = "";

        public string Image { get; set; } = "";

        public string DateFound { get; set; } = "";
    }
}