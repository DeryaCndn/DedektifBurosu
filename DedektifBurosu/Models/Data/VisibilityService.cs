using DedektifBurosu.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace DedektifBurosu.Models.Data
{
    public static class VisibilityService
    {
        // Formdan gelen koşulları kaydeder (eskilerin yerine yazar).
        public static async Task SaveVisibilityAsync(
            this ApplicationDbContext db,
            string targetType,
            int targetId,
            int storyId,
            bool showAtStart,
            IFormCollection form)
        {
            if (!form.ContainsKey("visibilityForm"))
                return;

            var old = await db.VisibilityConditions
                .Where(x => x.TargetType == targetType && x.TargetId == targetId)
                .ToListAsync();

            db.VisibilityConditions.RemoveRange(old);

            if (!showAtStart)
            {
                var questionIds = form["conditionQuestionIds"];
                var groups = form["conditionGroups"];
                var added = new HashSet<(int, int)>();

                for (int i = 0; i < questionIds.Count && i < groups.Count; i++)
                {
                    if (!int.TryParse(questionIds[i], out var questionId) ||
                        !int.TryParse(groups[i], out var group) ||
                        group < 1 ||
                        !added.Add((questionId, group)))
                        continue;

                    // Soru aynı hikâyeden olmalı; karakter kendi diyaloğuyla açılamaz.
                    bool valid = await db.DialogueQuestions.AnyAsync(q =>
                        q.Id == questionId &&
                        q.DialogueNode!.DialogueTree!.StoryId == storyId &&
                        (targetType != "Character" ||
                         q.DialogueNode.DialogueTree.CharacterId != targetId));

                    if (valid)
                    {
                        db.VisibilityConditions.Add(new VisibilityCondition
                        {
                            TargetType = targetType,
                            TargetId = targetId,
                            RequiredQuestionId = questionId,
                            GroupOrder = group
                        });
                    }
                }
            }

            await db.SaveChangesAsync();
        }
    }
}