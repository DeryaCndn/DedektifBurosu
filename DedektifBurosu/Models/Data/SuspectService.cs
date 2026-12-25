using DedektifBurosu.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace DedektifBurosu.Models.Data
{
    public static class SuspectService
    {
        // Formdaki şüpheliye dönüşme koşullarını kaydeder (eskilerin yerine yazar).
        public static async Task SaveSuspectConditionsAsync(
            this ApplicationDbContext db,
            int characterId,
            int storyId,
            CharacterType type,
            IFormCollection form)
        {
            if (!form.ContainsKey("suspectForm"))
                return;

            var old = await db.SuspectConditions
                .Where(x => x.CharacterId == characterId)
                .ToListAsync();

            db.SuspectConditions.RemoveRange(old);

            // Yalnızca şahitler şüpheliye dönüşebilir.
            if (type == CharacterType.Witness)
            {
                var items = form["suspectRequired"];
                var groups = form["suspectGroups"];
                var added = new HashSet<(string, int)>();

                for (int i = 0; i < items.Count && i < groups.Count; i++)
                {
                    var item = items[i] ?? string.Empty;
                    var parts = item.Split(':');

                    if (parts.Length != 2 ||
                        !int.TryParse(parts[1], out var id) ||
                        !int.TryParse(groups[i], out var group) ||
                        group < 1 ||
                        !added.Add((item, group)))
                        continue;

                    var condition = new SuspectCondition
                    {
                        CharacterId = characterId,
                        GroupOrder = group
                    };

                    if (parts[0] == "q" && await db.DialogueQuestions.AnyAsync(q =>
                            q.Id == id && q.DialogueNode!.DialogueTree!.StoryId == storyId))
                        condition.RequiredQuestionId = id;
                    else if (parts[0] == "e" && await db.Evidences.AnyAsync(e =>
                            e.Id == id && e.StoryId == storyId))
                        condition.RequiredEvidenceId = id;
                    else
                        continue;

                    db.SuspectConditions.Add(condition);
                }
            }

            await db.SaveChangesAsync();
        }
    }
}