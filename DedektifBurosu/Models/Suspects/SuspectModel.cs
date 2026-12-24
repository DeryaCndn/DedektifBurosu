namespace DedektifBurosu.Models.Suspects
{
    public class SuspectModel
    {
        public int Id { get; set; }

        public int CaseId { get; set; }

        public string Name { get; set; } = "";

        public int Age { get; set; }

        public string Description { get; set; } = "";

        public string Image { get; set; } = "";

        public string Occupation { get; set; } = "";
    }
}