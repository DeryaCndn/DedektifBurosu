
namespace DedektifBurosu.Models.ViewModels
{
    public class DialogueTreeEditDto
    {
        public int DialogueId { get; set; }

        public string Name { get; set; } = string.Empty;

        public DialogueNodeEditDto StartingNode { get; set; } = new();
    }

    public class DialogueNodeEditDto
    {
        public int Id { get; set; }

        public string Text { get; set; } = string.Empty;

        public List<DialogueQuestionEditDto> Questions { get; set; } = new();
    }

    public class DialogueQuestionEditDto
    {
        public int Id { get; set; }

        public string QuestionText { get; set; } = string.Empty;

        public DialogueNodeEditDto Answer { get; set; } = new();
    }
}
