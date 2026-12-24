namespace DedektifBurosu.Models.Witnesses
{
    public class WitnessModel
    {
        public int Id { get; set; }

        public int CaseId { get; set; }

        public string Name { get; set; } = "";

        public int Age { get; set; }

        public string Description { get; set; } = "";

        public string Image { get; set; } = "";

        public string Statement { get; set; } = "";
    }
}