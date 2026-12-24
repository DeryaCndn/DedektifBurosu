using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DedektifBurosu.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Characters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StoryId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Age = table.Column<int>(type: "int", nullable: true),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Occupation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ShowAtStart = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Characters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Stories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Plot = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Region = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StoryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CoverImage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CulpritCharacterId = table.Column<int>(type: "int", nullable: true),
                    AccompliceCharacterId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Stories_Characters_AccompliceCharacterId",
                        column: x => x.AccompliceCharacterId,
                        principalTable: "Characters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Stories_Characters_CulpritCharacterId",
                        column: x => x.CulpritCharacterId,
                        principalTable: "Characters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Endings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StoryId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Endings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Endings_Stories_StoryId",
                        column: x => x.StoryId,
                        principalTable: "Stories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Evidences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StoryId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LocationFound = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ShowAtStart = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Evidences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Evidences_Stories_StoryId",
                        column: x => x.StoryId,
                        principalTable: "Stories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OfficialDocuments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StoryId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DocumentType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DocumentNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IssuingAuthority = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DocumentDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ShowAtStart = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfficialDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OfficialDocuments_Stories_StoryId",
                        column: x => x.StoryId,
                        principalTable: "Stories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PlayerProgresses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SessionKey = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StoryId = table.Column<int>(type: "int", nullable: false),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastActivityAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EndingId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayerProgresses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlayerProgresses_Endings_EndingId",
                        column: x => x.EndingId,
                        principalTable: "Endings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PlayerProgresses_Stories_StoryId",
                        column: x => x.StoryId,
                        principalTable: "Stories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PlayerAccusations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlayerProgressId = table.Column<int>(type: "int", nullable: false),
                    AccusedCharacterId = table.Column<int>(type: "int", nullable: false),
                    Result = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AccusedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayerAccusations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlayerAccusations_Characters_AccusedCharacterId",
                        column: x => x.AccusedCharacterId,
                        principalTable: "Characters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PlayerAccusations_PlayerProgresses_PlayerProgressId",
                        column: x => x.PlayerProgressId,
                        principalTable: "PlayerProgresses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UnlockedCharacters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlayerProgressId = table.Column<int>(type: "int", nullable: false),
                    CharacterId = table.Column<int>(type: "int", nullable: false),
                    UnlockedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UnlockedCharacters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UnlockedCharacters_Characters_CharacterId",
                        column: x => x.CharacterId,
                        principalTable: "Characters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UnlockedCharacters_PlayerProgresses_PlayerProgressId",
                        column: x => x.PlayerProgressId,
                        principalTable: "PlayerProgresses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UnlockedDocuments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlayerProgressId = table.Column<int>(type: "int", nullable: false),
                    OfficialDocumentId = table.Column<int>(type: "int", nullable: false),
                    UnlockedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UnlockedDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UnlockedDocuments_OfficialDocuments_OfficialDocumentId",
                        column: x => x.OfficialDocumentId,
                        principalTable: "OfficialDocuments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UnlockedDocuments_PlayerProgresses_PlayerProgressId",
                        column: x => x.PlayerProgressId,
                        principalTable: "PlayerProgresses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UnlockedEvidences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlayerProgressId = table.Column<int>(type: "int", nullable: false),
                    EvidenceId = table.Column<int>(type: "int", nullable: false),
                    UnlockedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UnlockedEvidences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UnlockedEvidences_Evidences_EvidenceId",
                        column: x => x.EvidenceId,
                        principalTable: "Evidences",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UnlockedEvidences_PlayerProgresses_PlayerProgressId",
                        column: x => x.PlayerProgressId,
                        principalTable: "PlayerProgresses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DialogueActions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DialogueQuestionId = table.Column<int>(type: "int", nullable: false),
                    ActionType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TargetType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TargetId = table.Column<int>(type: "int", nullable: true),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DialogueActions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DialogueConditions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DialogueTreeId = table.Column<int>(type: "int", nullable: false),
                    RequiredQuestionId = table.Column<int>(type: "int", nullable: false),
                    GroupOrder = table.Column<int>(type: "int", nullable: false),
                    SequenceOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DialogueConditions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DialogueNodes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DialogueTreeId = table.Column<int>(type: "int", nullable: false),
                    ParentNodeId = table.Column<int>(type: "int", nullable: true),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsStartingNode = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DialogueNodes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DialogueNodes_DialogueNodes_ParentNodeId",
                        column: x => x.ParentNodeId,
                        principalTable: "DialogueNodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DialogueQuestions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DialogueNodeId = table.Column<int>(type: "int", nullable: false),
                    QuestionText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NextNodeId = table.Column<int>(type: "int", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DialogueQuestions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DialogueQuestions_DialogueNodes_DialogueNodeId",
                        column: x => x.DialogueNodeId,
                        principalTable: "DialogueNodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DialogueQuestions_DialogueNodes_NextNodeId",
                        column: x => x.NextNodeId,
                        principalTable: "DialogueNodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DialogueTrees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StoryId = table.Column<int>(type: "int", nullable: false),
                    CharacterId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsSpecial = table.Column<bool>(type: "bit", nullable: false),
                    StartingNodeId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DialogueTrees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DialogueTrees_Characters_CharacterId",
                        column: x => x.CharacterId,
                        principalTable: "Characters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DialogueTrees_DialogueNodes_StartingNodeId",
                        column: x => x.StartingNodeId,
                        principalTable: "DialogueNodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DialogueTrees_Stories_StoryId",
                        column: x => x.StoryId,
                        principalTable: "Stories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UsedQuestions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlayerProgressId = table.Column<int>(type: "int", nullable: false),
                    DialogueQuestionId = table.Column<int>(type: "int", nullable: false),
                    UsedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsedQuestions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UsedQuestions_DialogueQuestions_DialogueQuestionId",
                        column: x => x.DialogueQuestionId,
                        principalTable: "DialogueQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UsedQuestions_PlayerProgresses_PlayerProgressId",
                        column: x => x.PlayerProgressId,
                        principalTable: "PlayerProgresses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PlayerDialogueProgresses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlayerProgressId = table.Column<int>(type: "int", nullable: false),
                    DialogueTreeId = table.Column<int>(type: "int", nullable: false),
                    CurrentNodeId = table.Column<int>(type: "int", nullable: true),
                    LastUpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayerDialogueProgresses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlayerDialogueProgresses_DialogueNodes_CurrentNodeId",
                        column: x => x.CurrentNodeId,
                        principalTable: "DialogueNodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PlayerDialogueProgresses_DialogueTrees_DialogueTreeId",
                        column: x => x.DialogueTreeId,
                        principalTable: "DialogueTrees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PlayerDialogueProgresses_PlayerProgresses_PlayerProgressId",
                        column: x => x.PlayerProgressId,
                        principalTable: "PlayerProgresses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UnlockedDialogues",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlayerProgressId = table.Column<int>(type: "int", nullable: false),
                    DialogueTreeId = table.Column<int>(type: "int", nullable: false),
                    UnlockedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UnlockedDialogues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UnlockedDialogues_DialogueTrees_DialogueTreeId",
                        column: x => x.DialogueTreeId,
                        principalTable: "DialogueTrees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UnlockedDialogues_PlayerProgresses_PlayerProgressId",
                        column: x => x.PlayerProgressId,
                        principalTable: "PlayerProgresses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Characters_StoryId",
                table: "Characters",
                column: "StoryId");

            migrationBuilder.CreateIndex(
                name: "IX_DialogueActions_DialogueQuestionId",
                table: "DialogueActions",
                column: "DialogueQuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_DialogueConditions_DialogueTreeId",
                table: "DialogueConditions",
                column: "DialogueTreeId");

            migrationBuilder.CreateIndex(
                name: "IX_DialogueConditions_RequiredQuestionId",
                table: "DialogueConditions",
                column: "RequiredQuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_DialogueNodes_DialogueTreeId",
                table: "DialogueNodes",
                column: "DialogueTreeId");

            migrationBuilder.CreateIndex(
                name: "IX_DialogueNodes_ParentNodeId",
                table: "DialogueNodes",
                column: "ParentNodeId");

            migrationBuilder.CreateIndex(
                name: "IX_DialogueQuestions_DialogueNodeId",
                table: "DialogueQuestions",
                column: "DialogueNodeId");

            migrationBuilder.CreateIndex(
                name: "IX_DialogueQuestions_NextNodeId",
                table: "DialogueQuestions",
                column: "NextNodeId");

            migrationBuilder.CreateIndex(
                name: "IX_DialogueTrees_CharacterId",
                table: "DialogueTrees",
                column: "CharacterId");

            migrationBuilder.CreateIndex(
                name: "IX_DialogueTrees_StartingNodeId",
                table: "DialogueTrees",
                column: "StartingNodeId");

            migrationBuilder.CreateIndex(
                name: "IX_DialogueTrees_StoryId",
                table: "DialogueTrees",
                column: "StoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Endings_StoryId",
                table: "Endings",
                column: "StoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Evidences_StoryId",
                table: "Evidences",
                column: "StoryId");

            migrationBuilder.CreateIndex(
                name: "IX_OfficialDocuments_StoryId",
                table: "OfficialDocuments",
                column: "StoryId");

            migrationBuilder.CreateIndex(
                name: "IX_PlayerAccusations_AccusedCharacterId",
                table: "PlayerAccusations",
                column: "AccusedCharacterId");

            migrationBuilder.CreateIndex(
                name: "IX_PlayerAccusations_PlayerProgressId",
                table: "PlayerAccusations",
                column: "PlayerProgressId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PlayerDialogueProgresses_CurrentNodeId",
                table: "PlayerDialogueProgresses",
                column: "CurrentNodeId");

            migrationBuilder.CreateIndex(
                name: "IX_PlayerDialogueProgresses_DialogueTreeId",
                table: "PlayerDialogueProgresses",
                column: "DialogueTreeId");

            migrationBuilder.CreateIndex(
                name: "IX_PlayerDialogueProgresses_PlayerProgressId_DialogueTreeId",
                table: "PlayerDialogueProgresses",
                columns: new[] { "PlayerProgressId", "DialogueTreeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PlayerProgresses_EndingId",
                table: "PlayerProgresses",
                column: "EndingId");

            migrationBuilder.CreateIndex(
                name: "IX_PlayerProgresses_StoryId",
                table: "PlayerProgresses",
                column: "StoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Stories_AccompliceCharacterId",
                table: "Stories",
                column: "AccompliceCharacterId");

            migrationBuilder.CreateIndex(
                name: "IX_Stories_CulpritCharacterId",
                table: "Stories",
                column: "CulpritCharacterId");

            migrationBuilder.CreateIndex(
                name: "IX_UnlockedCharacters_CharacterId",
                table: "UnlockedCharacters",
                column: "CharacterId");

            migrationBuilder.CreateIndex(
                name: "IX_UnlockedCharacters_PlayerProgressId_CharacterId",
                table: "UnlockedCharacters",
                columns: new[] { "PlayerProgressId", "CharacterId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UnlockedDialogues_DialogueTreeId",
                table: "UnlockedDialogues",
                column: "DialogueTreeId");

            migrationBuilder.CreateIndex(
                name: "IX_UnlockedDialogues_PlayerProgressId_DialogueTreeId",
                table: "UnlockedDialogues",
                columns: new[] { "PlayerProgressId", "DialogueTreeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UnlockedDocuments_OfficialDocumentId",
                table: "UnlockedDocuments",
                column: "OfficialDocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_UnlockedDocuments_PlayerProgressId_OfficialDocumentId",
                table: "UnlockedDocuments",
                columns: new[] { "PlayerProgressId", "OfficialDocumentId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UnlockedEvidences_EvidenceId",
                table: "UnlockedEvidences",
                column: "EvidenceId");

            migrationBuilder.CreateIndex(
                name: "IX_UnlockedEvidences_PlayerProgressId_EvidenceId",
                table: "UnlockedEvidences",
                columns: new[] { "PlayerProgressId", "EvidenceId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UsedQuestions_DialogueQuestionId",
                table: "UsedQuestions",
                column: "DialogueQuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_UsedQuestions_PlayerProgressId_DialogueQuestionId",
                table: "UsedQuestions",
                columns: new[] { "PlayerProgressId", "DialogueQuestionId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Characters_Stories_StoryId",
                table: "Characters",
                column: "StoryId",
                principalTable: "Stories",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DialogueActions_DialogueQuestions_DialogueQuestionId",
                table: "DialogueActions",
                column: "DialogueQuestionId",
                principalTable: "DialogueQuestions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DialogueConditions_DialogueQuestions_RequiredQuestionId",
                table: "DialogueConditions",
                column: "RequiredQuestionId",
                principalTable: "DialogueQuestions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DialogueConditions_DialogueTrees_DialogueTreeId",
                table: "DialogueConditions",
                column: "DialogueTreeId",
                principalTable: "DialogueTrees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DialogueNodes_DialogueTrees_DialogueTreeId",
                table: "DialogueNodes",
                column: "DialogueTreeId",
                principalTable: "DialogueTrees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Characters_Stories_StoryId",
                table: "Characters");

            migrationBuilder.DropForeignKey(
                name: "FK_DialogueTrees_Stories_StoryId",
                table: "DialogueTrees");

            migrationBuilder.DropForeignKey(
                name: "FK_DialogueNodes_DialogueTrees_DialogueTreeId",
                table: "DialogueNodes");

            migrationBuilder.DropTable(
                name: "DialogueActions");

            migrationBuilder.DropTable(
                name: "DialogueConditions");

            migrationBuilder.DropTable(
                name: "PlayerAccusations");

            migrationBuilder.DropTable(
                name: "PlayerDialogueProgresses");

            migrationBuilder.DropTable(
                name: "UnlockedCharacters");

            migrationBuilder.DropTable(
                name: "UnlockedDialogues");

            migrationBuilder.DropTable(
                name: "UnlockedDocuments");

            migrationBuilder.DropTable(
                name: "UnlockedEvidences");

            migrationBuilder.DropTable(
                name: "UsedQuestions");

            migrationBuilder.DropTable(
                name: "OfficialDocuments");

            migrationBuilder.DropTable(
                name: "Evidences");

            migrationBuilder.DropTable(
                name: "DialogueQuestions");

            migrationBuilder.DropTable(
                name: "PlayerProgresses");

            migrationBuilder.DropTable(
                name: "Endings");

            migrationBuilder.DropTable(
                name: "Stories");

            migrationBuilder.DropTable(
                name: "DialogueTrees");

            migrationBuilder.DropTable(
                name: "Characters");

            migrationBuilder.DropTable(
                name: "DialogueNodes");
        }
    }
}
