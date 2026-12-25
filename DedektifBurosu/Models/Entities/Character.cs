namespace DedektifBurosu.Models.Entities
{
    public class Character
    {
        public int Id { get; set; }

        public int StoryId { get; set; }
        public Story? Story { get; set; }

        // Karakter bilgileri
        public string Name { get; set; } = string.Empty;
        public int? Age { get; set; }
        public string Image { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.DisplayFormat(ConvertEmptyStringToNull = false)]
        public string Occupation { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.DisplayFormat(ConvertEmptyStringToNull = false)]
        public string Role { get; set; } = string.Empty;

        [System.ComponentModel.DataAnnotations.DisplayFormat(ConvertEmptyStringToNull = false)]
        public string Description { get; set; } = string.Empty;

        // Şüpheli mi, şahit mi?
        public CharacterType Type { get; set; } = CharacterType.Other;

        // Oyuncuya başlangıçta gösterilsin mi?
        public bool ShowAtStart { get; set; } = true;

        // Karaktere ait normal ve özel diyalog ağaçları
        public ICollection<DialogueTree> DialogueTrees { get; set; } = new List<DialogueTree>();
    }
    public enum CharacterType
    {
        Other = 0,     // Diğer
        Suspect = 1,   // Şüpheli
        Witness = 2    // Şahit
    }
}