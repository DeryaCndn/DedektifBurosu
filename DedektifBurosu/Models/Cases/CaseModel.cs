namespace DedektifBurosu.Models.Cases
{
    public class CaseModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Image { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public string Priority { get; set; } = string.Empty;

        public bool IsEmpty { get; set; } = false;
    }
}