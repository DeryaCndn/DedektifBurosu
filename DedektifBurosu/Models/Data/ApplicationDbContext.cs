
using DedektifBurosu.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace DedektifBurosu.Models.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Story> Stories { get; set; }
        public DbSet<Character> Characters { get; set; }
        public DbSet<CaseEvidence> Evidences { get; set; }
        public DbSet<OfficialDocument> OfficialDocuments { get; set; }

        public DbSet<DialogueTree> DialogueTrees { get; set; }
        public DbSet<DialogueNode> DialogueNodes { get; set; }
        public DbSet<DialogueQuestion> DialogueQuestions { get; set; }
        public DbSet<DialogueAction> DialogueActions { get; set; }
        public DbSet<DialogueCondition> DialogueConditions { get; set; }

        public DbSet<VisibilityCondition> VisibilityConditions { get; set; }

        public DbSet<SuspectCondition> SuspectConditions { get; set; }
        public DbSet<PlayerProgress> PlayerProgresses { get; set; }
        public DbSet<PlayerDialogueProgress> PlayerDialogueProgresses { get; set; }
        public DbSet<UsedQuestion> UsedQuestions { get; set; }
        public DbSet<PlayerAccusation> PlayerAccusations { get; set; }

        public DbSet<UnlockedDialogue> UnlockedDialogues { get; set; }
        public DbSet<UnlockedCharacter> UnlockedCharacters { get; set; }
        public DbSet<UnlockedEvidence> UnlockedEvidences { get; set; }
        public DbSet<UnlockedDocument> UnlockedDocuments { get; set; }

        public DbSet<Ending> Endings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Otomatik artan ID alanları
            modelBuilder.Entity<Story>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Character>()
                .Property(x => x.Id)
                .UseIdentityColumn();

            modelBuilder.Entity<CaseEvidence>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<OfficialDocument>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<DialogueTree>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<DialogueNode>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<DialogueQuestion>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<DialogueAction>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<DialogueCondition>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<PlayerProgress>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<PlayerDialogueProgress>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<UsedQuestion>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<PlayerAccusation>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<UnlockedDialogue>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<UnlockedCharacter>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<UnlockedEvidence>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<UnlockedDocument>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Ending>()
                .Property(x => x.Id)
                .ValueGeneratedOnAdd();

            // Hikâyenin karakterleri
            modelBuilder.Entity<Story>()
                .HasMany(s => s.Characters)
                .WithOne(c => c.Story)
                .HasForeignKey(c => c.StoryId)
                .OnDelete(DeleteBehavior.NoAction);

            // Hikâyenin gerçek katili
            modelBuilder.Entity<Story>()
                .HasOne(s => s.CulpritCharacter)
                .WithMany()
                .HasForeignKey(s => s.CulpritCharacterId)
                .OnDelete(DeleteBehavior.Restrict);

            // Hikâyenin suç ortağı
            modelBuilder.Entity<Story>()
                .HasOne(s => s.AccompliceCharacter)
                .WithMany()
                .HasForeignKey(s => s.AccompliceCharacterId)
                .OnDelete(DeleteBehavior.Restrict);

            // Diyalog ağacı - diyalog kutuları
            modelBuilder.Entity<DialogueNode>()
                .HasOne(n => n.DialogueTree)
                .WithMany(t => t.DialogueNodes)
                .HasForeignKey(n => n.DialogueTreeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Diyalog ağacının başlangıç kutusu
            modelBuilder.Entity<DialogueTree>()
                .HasOne(t => t.StartingNode)
                .WithMany()
                .HasForeignKey(t => t.StartingNodeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Diyalog kutularının alt kutuları
            modelBuilder.Entity<DialogueNode>()
                .HasOne(n => n.ParentNode)
                .WithMany(n => n.ChildNodes)
                .HasForeignKey(n => n.ParentNodeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Sorunun bulunduğu diyalog kutusu
            modelBuilder.Entity<DialogueQuestion>()
                .HasOne(q => q.DialogueNode)
                .WithMany(n => n.DialogueQuestions)
                .HasForeignKey(q => q.DialogueNodeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Soru seçildiğinde açılacak diyalog kutusu
            modelBuilder.Entity<DialogueQuestion>()
                .HasOne(q => q.NextNode)
                .WithMany()
                .HasForeignKey(q => q.NextNodeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Diyalog sorusuna bağlı işlemler
            modelBuilder.Entity<DialogueAction>()
                .HasOne(a => a.DialogueQuestion)
                .WithMany()
                .HasForeignKey(a => a.DialogueQuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Özel diyalog koşulları
            modelBuilder.Entity<DialogueCondition>()
                .HasOne(c => c.DialogueTree)
                .WithMany(t => t.Conditions)
                .HasForeignKey(c => c.DialogueTreeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DialogueCondition>()
                .HasOne(c => c.RequiredQuestion)
                .WithMany()
                .HasForeignKey(c => c.RequiredQuestionId)
                .OnDelete(DeleteBehavior.Restrict);

            // Soru silinirse ona bağlı koşul da silinsin
            modelBuilder.Entity<VisibilityCondition>()
                .HasOne(c => c.RequiredQuestion)
                .WithMany()
                .HasForeignKey(c => c.RequiredQuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SuspectCondition>()
    .HasOne(c => c.RequiredQuestion)
    .WithMany()
    .HasForeignKey(c => c.RequiredQuestionId)
    .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SuspectCondition>()
                .HasOne(c => c.RequiredEvidence)
                .WithMany()
                .HasForeignKey(c => c.RequiredEvidenceId)
                .OnDelete(DeleteBehavior.Cascade);
            // Oyuncunun ulaştığı son
            modelBuilder.Entity<PlayerProgress>()
                .HasOne(p => p.Ending)
                .WithMany()
                .HasForeignKey(p => p.EndingId)
                .OnDelete(DeleteBehavior.Restrict);

            // Oyuncunun diyalog ağacındaki ilerlemesi
            modelBuilder.Entity<PlayerDialogueProgress>()
                .HasOne(p => p.PlayerProgress)
                .WithMany()
                .HasForeignKey(p => p.PlayerProgressId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PlayerDialogueProgress>()
                .HasOne(p => p.DialogueTree)
                .WithMany()
                .HasForeignKey(p => p.DialogueTreeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PlayerDialogueProgress>()
                .HasOne(p => p.CurrentNode)
                .WithMany()
                .HasForeignKey(p => p.CurrentNodeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PlayerDialogueProgress>()
                .HasIndex(p => new { p.PlayerProgressId, p.DialogueTreeId })
                .IsUnique();

            // Kullanılan sorular
            modelBuilder.Entity<UsedQuestion>()
                .HasOne(u => u.PlayerProgress)
                .WithMany()
                .HasForeignKey(u => u.PlayerProgressId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UsedQuestion>()
                .HasOne(u => u.DialogueQuestion)
                .WithMany()
                .HasForeignKey(u => u.DialogueQuestionId)
                .OnDelete(DeleteBehavior.Restrict);


            // Açılan diyaloglar
            modelBuilder.Entity<UnlockedDialogue>()
                .HasOne(u => u.PlayerProgress)
                .WithMany()
                .HasForeignKey(u => u.PlayerProgressId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UnlockedDialogue>()
                .HasOne(u => u.DialogueTree)
                .WithMany()
                .HasForeignKey(u => u.DialogueTreeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UnlockedDialogue>()
                .HasIndex(u => new { u.PlayerProgressId, u.DialogueTreeId })
                .IsUnique();

            // Açılan karakterler
            modelBuilder.Entity<UnlockedCharacter>()
                .HasOne(u => u.PlayerProgress)
                .WithMany()
                .HasForeignKey(u => u.PlayerProgressId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UnlockedCharacter>()
                .HasOne(u => u.Character)
                .WithMany()
                .HasForeignKey(u => u.CharacterId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UnlockedCharacter>()
                .HasIndex(u => new { u.PlayerProgressId, u.CharacterId })
                .IsUnique();

            // Açılan deliller
            modelBuilder.Entity<UnlockedEvidence>()
                .HasOne(u => u.PlayerProgress)
                .WithMany()
                .HasForeignKey(u => u.PlayerProgressId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UnlockedEvidence>()
                .HasOne(u => u.Evidence)
                .WithMany()
                .HasForeignKey(u => u.EvidenceId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UnlockedEvidence>()
                .HasIndex(u => new { u.PlayerProgressId, u.EvidenceId })
                .IsUnique();

            // Açılan resmî belgeler
            modelBuilder.Entity<UnlockedDocument>()
                .HasOne(u => u.PlayerProgress)
                .WithMany()
                .HasForeignKey(u => u.PlayerProgressId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UnlockedDocument>()
                .HasOne(u => u.OfficialDocument)
                .WithMany()
                .HasForeignKey(u => u.OfficialDocumentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UnlockedDocument>()
                .HasIndex(u => new { u.PlayerProgressId, u.OfficialDocumentId })
                .IsUnique();

            // Her oyun ilerlemesinde yalnızca bir suçlama yapılabilsin
            modelBuilder.Entity<PlayerAccusation>()
                .HasIndex(a => a.PlayerProgressId)
                .IsUnique();

            // Oyuncunun yaptığı suçlama
            modelBuilder.Entity<PlayerAccusation>()
                .HasOne(a => a.PlayerProgress)
                .WithMany()
                .HasForeignKey(a => a.PlayerProgressId)
                .OnDelete(DeleteBehavior.Cascade);

            // Suçlanan karakter
            modelBuilder.Entity<PlayerAccusation>()
                .HasOne(a => a.AccusedCharacter)
                .WithMany()
                .HasForeignKey(a => a.AccusedCharacterId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
