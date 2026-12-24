
namespace DedektifBurosu.Models.Entities
{
    public class Story
    {
        public int Id { get; set; }

        // Temel bilgiler
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Plot { get; set; } = string.Empty;

        // Hikâyenin geçtiği yer
        public string Country { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;

        // Hikâyenin geçtiği tarih
        public DateTime? StoryDate { get; set; }

        // Kapak görseli
        public string CoverImage { get; set; } = string.Empty;

        // Yayın durumu
        public bool IsPublished { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Hikâyenin gerçek suçlusu
        public int? CulpritCharacterId { get; set; }
        public Character? CulpritCharacter { get; set; }

        // Varsa suç ortağı
        public int? AccompliceCharacterId { get; set; }
        public Character? AccompliceCharacter { get; set; }

        // Hikâyeye bağlı kayıtlar
        public ICollection<Character> Characters { get; set; } = new List<Character>();

        public ICollection<CaseEvidence> Evidences { get; set; } = new List<CaseEvidence>();

        public ICollection<OfficialDocument> OfficialDocuments { get; set; } = new List<OfficialDocument>();

        public ICollection<DialogueTree> DialogueTrees { get; set; } = new List<DialogueTree>();

        public ICollection<Ending> Endings { get; set; } = new List<Ending>();

        public ICollection<PlayerProgress> PlayerProgresses { get; set; } = new List<PlayerProgress>();
    }
}
