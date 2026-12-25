
namespace DedektifBurosu.Models.Entities
{
    public class CaseEvidence
    {
        public int Id { get; set; }

        public int StoryId { get; set; }
        public Story? Story { get; set; }

        public string Name { get; set; } = string.Empty;

        // Delilin türü
        [System.ComponentModel.DataAnnotations.DisplayFormat(ConvertEmptyStringToNull = false)]
        public string Category { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.DisplayFormat(ConvertEmptyStringToNull = false)]
        public string Description { get; set; } = string.Empty;

        // Görsel dosyasının yolu
        public string Image { get; set; } = string.Empty;

        // Bulunduğu yer
        [System.ComponentModel.DataAnnotations.DisplayFormat(ConvertEmptyStringToNull = false)]
        public string LocationFound { get; set; } = string.Empty;

        // Oyuncuya başlangıçta gösterilsin mi?
        public bool ShowAtStart { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
