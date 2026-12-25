using System.ComponentModel.DataAnnotations;

namespace DedektifBurosu.Models.Entities
{
    public class OfficialDocument
    {
        public int Id { get; set; }

        public int StoryId { get; set; }
        public Story? Story { get; set; }

        // Belge bilgileri
        public string Title { get; set; } = string.Empty;
        public string DocumentType { get; set; } = string.Empty;

        [DisplayFormat(ConvertEmptyStringToNull = false)]
        public string DocumentNumber { get; set; } = string.Empty;

        [DisplayFormat(ConvertEmptyStringToNull = false)]
        public string IssuingAuthority { get; set; } = string.Empty;

        public DateTime? DocumentDate { get; set; }

        // Belgenin içeriği
        public string Content { get; set; } = string.Empty;

        // Oyuncuya başlangıçta gösterilsin mi?
        public bool ShowAtStart { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}