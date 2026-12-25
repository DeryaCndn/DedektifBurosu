
using DedektifBurosu.Models.Data;
using DedektifBurosu.Models.Entities;
using DedektifBurosu.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace DedektifBurosu.Controllers
{
    public class YonetimController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public YonetimController(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task<IActionResult> Index()
        {
            var stories = await _context.Stories
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            return View(stories);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
     Story story,
     IFormFile? coverImageFile)
        {
            if (!ModelState.IsValid)
                return View(story);

            if (coverImageFile != null && coverImageFile.Length > 0)
            {
                var extension = Path.GetExtension(coverImageFile.FileName)
                    .ToLowerInvariant();

                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError(
                        "CoverImage",
                        "Yalnızca JPG, JPEG, PNG ve WEBP dosyaları yüklenebilir.");

                    return View(story);
                }

                story.CoverImage = await SaveStoryImage(
                    coverImageFile,
                    extension);
            }

            story.CreatedAt = DateTime.Now;
            story.IsPublished = false;

            _context.Stories.Add(story);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var story = await _context.Stories
                .Include(x => x.Characters)
                .Include(x => x.Evidences)
                .Include(x => x.OfficialDocuments)
                .Include(x => x.DialogueTrees)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (story == null)
                return NotFound();

            return View(story);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var story = await _context.Stories.FindAsync(id);

            if (story == null)
                return NotFound();

            return View(story);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]


        public async Task<IActionResult> Edit(
    int id,
    Story updatedStory,
    IFormFile? coverImageFile)
        {
            if (id != updatedStory.Id)
                return NotFound();

            var story = await _context.Stories.FindAsync(id);

            if (story == null)
                return NotFound();
            ModelState.Remove(nameof(Story.CoverImage));
            if (!ModelState.IsValid)
            {
                updatedStory.CoverImage = story.CoverImage;
                return View(updatedStory);
            }

            // YENİ KAPAK GÖRSELİ SEÇİLDİYSE
            if (coverImageFile != null && coverImageFile.Length > 0)
            {

                Console.WriteLine("GÖRSEL GELDİ: " + coverImageFile.FileName);
                Console.WriteLine("GÖRSEL BOYUTU: " + coverImageFile.Length);
                var extension = Path.GetExtension(coverImageFile.FileName)
                    .ToLowerInvariant();

                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError(
                        "CoverImage",
                        "Yalnızca JPG, JPEG, PNG ve WEBP dosyaları yüklenebilir.");

                    updatedStory.CoverImage = story.CoverImage;
                    return View(updatedStory);
                }

                story.CoverImage = await SaveStoryImage(
                    coverImageFile,
                    extension);
            }

            // HİKÂYE BİLGİLERİNİ GÜNCELLE
            story.Title = updatedStory.Title;
            story.Description = updatedStory.Description;
            story.Plot = updatedStory.Plot;
            story.Country = updatedStory.Country;
            story.Region = updatedStory.Region;
            story.City = updatedStory.City;
            story.Location = updatedStory.Location;
            story.StoryDate = updatedStory.StoryDate;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = story.Id });
        }

        // HİKÂYEYİ YAYINLAMA / YAYINDAN KALDIRMA

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TogglePublish(int id)
        {
            var story = await _context.Stories.FindAsync(id);

            if (story == null)
                return NotFound();

            story.IsPublished = !story.IsPublished;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id });
        }

        // KARAKTER LİSTESİ

        [HttpGet]
        public async Task<IActionResult> Characters(int id)
        {
            var story = await _context.Stories
                .Include(x => x.Characters)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (story == null)
                return NotFound();

            return View(story);
        }

        [HttpGet]
        public async Task<IActionResult> CreateCharacter(int id)
        {
            var story = await _context.Stories.FindAsync(id);

            if (story == null)
                return NotFound();

            ViewBag.StoryId = story.Id;
            ViewBag.StoryTitle = story.Title;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCharacter(
            int id,
            Character character,
            IFormFile? imageFile)
        {
            var story = await _context.Stories.FindAsync(id);

            if (story == null)
                return NotFound();

            ModelState.Remove(nameof(Character.Story));
            ModelState.Remove(nameof(Character.DialogueTrees));

            if (!ModelState.IsValid)
            {
                ViewBag.StoryId = story.Id;
                ViewBag.StoryTitle = story.Title;
                return View(character);
            }

            character.Id = 0;
            character.StoryId = story.Id;
            character.Story = null;
            character.DialogueTrees = new List<DialogueTree>();

            if (imageFile != null && imageFile.Length > 0)
            {
                var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError(
                        "ImageFile",
                        "Yalnızca JPG, JPEG, PNG ve WEBP dosyaları yüklenebilir.");

                    ViewBag.StoryId = story.Id;
                    ViewBag.StoryTitle = story.Title;
                    return View(character);
                }

                character.Image = await SaveCharacterImage(imageFile, extension);
            }

            _context.Characters.Add(character);
            await _context.SaveChangesAsync();
            await _context.SaveVisibilityAsync(
    "Character", character.Id, character.StoryId, character.ShowAtStart, Request.Form);
            await _context.SaveSuspectConditionsAsync(
    character.Id, character.StoryId, character.Type, Request.Form);

            return RedirectToAction(nameof(Characters), new { id = story.Id });
        }

        // KARAKTER DÜZENLEME

        [HttpGet]
        public async Task<IActionResult> EditCharacter(int id)
        {
            var character = await _context.Characters
                .Include(x => x.Story)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (character == null)
                return NotFound();

            ViewBag.StoryId = character.StoryId;
            ViewBag.StoryTitle = character.Story?.Title;

            return View(character);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCharacter(
            int id,
            Character updatedCharacter,
            IFormFile? imageFile,
            bool removeImage = false)
        {
            var character = await _context.Characters
                .FirstOrDefaultAsync(x => x.Id == id);

            if (character == null)
                return NotFound();

            ModelState.Remove(nameof(Character.Story));
            ModelState.Remove(nameof(Character.DialogueTrees));

            if (!ModelState.IsValid)
            {
                ViewBag.StoryId = character.StoryId;
                ViewBag.StoryTitle = await _context.Stories
                    .Where(x => x.Id == character.StoryId)
                    .Select(x => x.Title)
                    .FirstOrDefaultAsync();

                return View(updatedCharacter);
            }

            character.Name = updatedCharacter.Name;
            character.Age = updatedCharacter.Age;
            character.Occupation = updatedCharacter.Occupation;
            character.Role = updatedCharacter.Role;
            character.Description = updatedCharacter.Description;
            character.ShowAtStart = updatedCharacter.ShowAtStart;
            character.Type = updatedCharacter.Type;

            string? oldImage = null;

            if (removeImage)
            {
                oldImage = character.Image;
                character.Image = string.Empty;
            }

            if (imageFile != null && imageFile.Length > 0)
            {
                var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError(
                        "ImageFile",
                        "Yalnızca JPG, JPEG, PNG ve WEBP dosyaları yüklenebilir.");

                    ViewBag.StoryId = character.StoryId;
                    ViewBag.StoryTitle = await _context.Stories
                        .Where(x => x.Id == character.StoryId)
                        .Select(x => x.Title)
                        .FirstOrDefaultAsync();

                    return View(updatedCharacter);
                }

                oldImage ??= character.Image;
                character.Image = await SaveCharacterImage(imageFile, extension);
            }

            await _context.SaveChangesAsync();
            await _context.SaveVisibilityAsync(
    "Character", character.Id, character.StoryId, character.ShowAtStart, Request.Form);
            await _context.SaveSuspectConditionsAsync(
    character.Id, character.StoryId, character.Type, Request.Form);

            if (!string.IsNullOrEmpty(oldImage))
                DeleteCharacterImage(oldImage);

            return RedirectToAction(
                nameof(Characters),
                new { id = character.StoryId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCharacter(int id)
        {
            var character = await _context.Characters
                .FirstOrDefaultAsync(x => x.Id == id);

            if (character == null)
                return NotFound();

            bool hasDialogue = await _context.DialogueTrees
                .AnyAsync(x => x.CharacterId == id);

            bool hasUnlockedRecord = await _context.UnlockedCharacters
                .AnyAsync(x => x.CharacterId == id);

            bool hasAccusation = await _context.PlayerAccusations
                .AnyAsync(x => x.AccusedCharacterId == id);

            bool isCulpritOrAccomplice = await _context.Stories
                .AnyAsync(x =>
                    x.CulpritCharacterId == id ||
                    x.AccompliceCharacterId == id);

            if (hasDialogue || hasUnlockedRecord ||
                hasAccusation || isCulpritOrAccomplice)
            {
                TempData["CharacterError"] =
                    "Bu karakter başka kayıtlarda kullanıldığı için silinemiyor.";

                return RedirectToAction(
                    nameof(Characters),
                    new { id = character.StoryId });
            }

            var storyId = character.StoryId;
            var oldImage = character.Image;

            _context.VisibilityConditions.RemoveRange(
    _context.VisibilityConditions.Where(x => x.TargetType == "Character" && x.TargetId == id));

            _context.Characters.Remove(character);
            await _context.SaveChangesAsync();

            if (!string.IsNullOrEmpty(oldImage))
                DeleteCharacterImage(oldImage);

            return RedirectToAction(nameof(Characters), new { id = storyId });
        }

        // DELİL LİSTESİ

        [HttpGet]
        public async Task<IActionResult> Evidences(int id)
        {
            var story = await _context.Stories
                .Include(x => x.Evidences)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (story == null)
                return NotFound();

            return View(story);
        }

        // DELİL EKLEME

        [HttpGet]
        public async Task<IActionResult> CreateEvidence(int id)
        {
            var story = await _context.Stories.FindAsync(id);

            if (story == null)
                return NotFound();

            ViewBag.StoryId = story.Id;
            ViewBag.StoryTitle = story.Title;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateEvidence(
            int id,
            CaseEvidence evidence,
            IFormFile? imageFile)
        {
            var story = await _context.Stories.FindAsync(id);

            if (story == null)
                return NotFound();

            ModelState.Remove(nameof(CaseEvidence.Story));

            if (!ModelState.IsValid)
            {
                ViewBag.StoryId = story.Id;
                ViewBag.StoryTitle = story.Title;
                return View(evidence);
            }

            evidence.Id = 0;
            evidence.StoryId = story.Id;
            evidence.Story = null;

            if (imageFile != null && imageFile.Length > 0)
            {
                var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError(
                        "ImageFile",
                        "Yalnızca JPG, JPEG, PNG ve WEBP dosyaları yüklenebilir.");

                    ViewBag.StoryId = story.Id;
                    ViewBag.StoryTitle = story.Title;
                    return View(evidence);
                }

                evidence.Image = await SaveEvidenceImage(imageFile, extension);
            }

            evidence.CreatedAt = DateTime.Now;

            _context.Evidences.Add(evidence);
            await _context.SaveChangesAsync();
            await _context.SaveVisibilityAsync(
    "Evidence", evidence.Id, evidence.StoryId, evidence.ShowAtStart, Request.Form);

            return RedirectToAction(nameof(Evidences), new { id = story.Id });
        }

        // DELİL DÜZENLEME

        [HttpGet]
        public async Task<IActionResult> EditEvidence(int id)
        {
            var evidence = await _context.Evidences
                .Include(x => x.Story)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (evidence == null)
                return NotFound();

            ViewBag.StoryId = evidence.StoryId;
            ViewBag.StoryTitle = evidence.Story?.Title;

            return View(evidence);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditEvidence(
            int id,
            CaseEvidence updatedEvidence,
            IFormFile? imageFile,
            bool removeImage = false)
        {
            var evidence = await _context.Evidences
                .FirstOrDefaultAsync(x => x.Id == id);

            if (evidence == null)
                return NotFound();

            ModelState.Remove(nameof(CaseEvidence.Story));

            if (!ModelState.IsValid)
            {
                ViewBag.StoryId = evidence.StoryId;
                ViewBag.StoryTitle = await _context.Stories
                    .Where(x => x.Id == evidence.StoryId)
                    .Select(x => x.Title)
                    .FirstOrDefaultAsync();

                return View(updatedEvidence);
            }

            evidence.Name = updatedEvidence.Name;
            evidence.Category = updatedEvidence.Category;
            evidence.Description = updatedEvidence.Description;
            evidence.LocationFound = updatedEvidence.LocationFound;
            evidence.ShowAtStart = updatedEvidence.ShowAtStart;

            string? oldImage = null;

            if (removeImage)
            {
                oldImage = evidence.Image;
                evidence.Image = string.Empty;
            }

            if (imageFile != null && imageFile.Length > 0)
            {
                var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError(
                        "ImageFile",
                        "Yalnızca JPG, JPEG, PNG ve WEBP dosyaları yüklenebilir.");

                    ViewBag.StoryId = evidence.StoryId;
                    ViewBag.StoryTitle = await _context.Stories
                        .Where(x => x.Id == evidence.StoryId)
                        .Select(x => x.Title)
                        .FirstOrDefaultAsync();

                    return View(updatedEvidence);
                }

                oldImage ??= evidence.Image;
                evidence.Image = await SaveEvidenceImage(imageFile, extension);
            }

            await _context.SaveChangesAsync();
            await _context.SaveVisibilityAsync(
    "Evidence", evidence.Id, evidence.StoryId, evidence.ShowAtStart, Request.Form);

            if (!string.IsNullOrEmpty(oldImage))
                DeleteEvidenceImage(oldImage);

            return RedirectToAction(
                nameof(Evidences),
                new { id = evidence.StoryId });
        }

        // DELİL SİLME

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteEvidence(int id)
        {
            var evidence = await _context.Evidences
                .FirstOrDefaultAsync(x => x.Id == id);

            if (evidence == null)
                return NotFound();

            bool isUnlocked = await _context.UnlockedEvidences
                .AnyAsync(x => x.EvidenceId == id);

            bool isUsedInDialogue = await _context.DialogueActions
                .AnyAsync(x =>
                    x.TargetType == "Evidence" &&
                    x.TargetId == id);

            if (isUnlocked || isUsedInDialogue)
            {
                TempData["EvidenceError"] =
                    "Bu delil oyuncu ilerlemesinde veya diyaloglarda kullanıldığı için silinemiyor.";

                return RedirectToAction(
                    nameof(Evidences),
                    new { id = evidence.StoryId });
            }

            var storyId = evidence.StoryId;
            var oldImage = evidence.Image;

            _context.VisibilityConditions.RemoveRange(
    _context.VisibilityConditions.Where(x => x.TargetType == "Evidence" && x.TargetId == id));

            _context.Evidences.Remove(evidence);
            await _context.SaveChangesAsync();

            if (!string.IsNullOrEmpty(oldImage))
                DeleteEvidenceImage(oldImage);

            return RedirectToAction(nameof(Evidences), new { id = storyId });
        }

        // RESMÎ BELGE LİSTESİ

        [HttpGet]
        public async Task<IActionResult> Documents(int id)
        {
            var story = await _context.Stories
                .Include(x => x.OfficialDocuments)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (story == null)
                return NotFound();

            return View("OfficialDocuments", story);
        }

        // RESMÎ BELGE EKLEME

        [HttpGet]
        public async Task<IActionResult> CreateDocument(int id)
        {
            var story = await _context.Stories.FindAsync(id);

            if (story == null)
                return NotFound();

            ViewBag.StoryId = story.Id;
            ViewBag.StoryTitle = story.Title;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDocument(
            int id,
            OfficialDocument document)
        {
            var story = await _context.Stories.FindAsync(id);

            if (story == null)
                return NotFound();

            ModelState.Remove(nameof(OfficialDocument.Story));

            if (!ModelState.IsValid)
            {
                ViewBag.StoryId = story.Id;
                ViewBag.StoryTitle = story.Title;
                return View(document);
            }

            document.Id = 0;
            document.StoryId = story.Id;
            document.Story = null;
            document.CreatedAt = DateTime.Now;

            _context.OfficialDocuments.Add(document);
            await _context.SaveChangesAsync();

            await _context.SaveVisibilityAsync(
    "Document", document.Id, document.StoryId, document.ShowAtStart, Request.Form);

            return RedirectToAction(
                nameof(Documents),
                new { id = story.Id });
        }

        // RESMÎ BELGE DÜZENLEME

        [HttpGet]
        public async Task<IActionResult> EditDocument(int id)
        {
            var document = await _context.OfficialDocuments
                .Include(x => x.Story)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (document == null)
                return NotFound();

            ViewBag.StoryId = document.StoryId;
            ViewBag.StoryTitle = document.Story?.Title;

            return View(document);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDocument(
            int id,
            OfficialDocument updatedDocument)
        {
            var document = await _context.OfficialDocuments
                .FirstOrDefaultAsync(x => x.Id == id);

            if (document == null)
                return NotFound();

            ModelState.Remove(nameof(OfficialDocument.Story));

            if (!ModelState.IsValid)
            {
                ViewBag.StoryId = document.StoryId;
                ViewBag.StoryTitle = await _context.Stories
                    .Where(x => x.Id == document.StoryId)
                    .Select(x => x.Title)
                    .FirstOrDefaultAsync();

                return View(updatedDocument);
            }

            document.Title = updatedDocument.Title;
            document.DocumentType = updatedDocument.DocumentType;
            document.DocumentNumber = updatedDocument.DocumentNumber;
            document.IssuingAuthority = updatedDocument.IssuingAuthority;
            document.DocumentDate = updatedDocument.DocumentDate;
            document.Content = updatedDocument.Content;
            document.ShowAtStart = updatedDocument.ShowAtStart;

            await _context.SaveChangesAsync();

            await _context.SaveVisibilityAsync(
    "Document", document.Id, document.StoryId, document.ShowAtStart, Request.Form);

            return RedirectToAction(
                nameof(Documents),
                new { id = document.StoryId });
        }

        // RESMÎ BELGE SİLME

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteDocument(int id)
        {
            var document = await _context.OfficialDocuments
                .FirstOrDefaultAsync(x => x.Id == id);

            if (document == null)
                return NotFound();

            bool isUnlocked = await _context.UnlockedDocuments
                .AnyAsync(x => x.OfficialDocumentId == id);

            bool isUsedInDialogue = await _context.DialogueActions
                .AnyAsync(x =>
                    x.TargetType == "Document" &&
                    x.TargetId == id);

            if (isUnlocked || isUsedInDialogue)
            {
                TempData["DocumentError"] =
                    "Bu belge oyuncu ilerlemesinde veya diyaloglarda kullanıldığı için silinemiyor.";

                return RedirectToAction(
                    nameof(Documents),
                    new { id = document.StoryId });
            }

            var storyId = document.StoryId;
            _context.VisibilityConditions.RemoveRange(
    _context.VisibilityConditions.Where(x => x.TargetType == "Document" && x.TargetId == id));

            _context.OfficialDocuments.Remove(document);
            await _context.SaveChangesAsync();

            return RedirectToAction(
                nameof(Documents),
                new { id = storyId });
        }

        // DELİL GÖRSELİ KAYDETME

        private async Task<string> SaveEvidenceImage(
            IFormFile imageFile,
            string extension)
        {
            var uploadsFolder = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "evidences");

            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            return $"/uploads/evidences/{fileName}";
        }

        // DELİL GÖRSELİ SİLME

        private void DeleteEvidenceImage(string imagePath)
        {
            var fileName = Path.GetFileName(imagePath);

            if (string.IsNullOrEmpty(fileName))
                return;

            var filePath = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "evidences",
                fileName);

            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);
        }

        // KARAKTER GÖRSELİ KAYDETME

        // HİKÂYE KAPAK GÖRSELİ KAYDETME

        private async Task<string> SaveStoryImage(
            IFormFile imageFile,
            string extension)
        {
            var uploadsFolder = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "stories");

            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            return $"/uploads/stories/{fileName}";
        }
        private async Task<string> SaveCharacterImage(
            IFormFile imageFile,
            string extension)
        {
            var uploadsFolder = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "characters");

            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            return $"/uploads/characters/{fileName}";
        }

        // KARAKTER GÖRSELİ SİLME

        private void DeleteCharacterImage(string imagePath)
        {
            var fileName = Path.GetFileName(imagePath);

            if (string.IsNullOrEmpty(fileName))
                return;

            var filePath = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "characters",
                fileName);

            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);
        }

        // DİYALOG LİSTESİ

        [HttpGet]
        public async Task<IActionResult> Dialogues(int id)
        {
            var character = await _context.Characters
                .Include(x => x.Story)
                .Include(x => x.DialogueTrees)
                    .ThenInclude(x => x.DialogueNodes)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (character == null)
                return NotFound();

            return View(character);
        }

        // YENİ DİYALOG OLUŞTURMA

        [HttpGet]
        public async Task<IActionResult> CreateDialogue(int id)
        {
            var character = await _context.Characters
                .Include(x => x.Story)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (character == null)
                return NotFound();

            ViewBag.CharacterId = character.Id;
            ViewBag.CharacterName = character.Name;
            ViewBag.StoryTitle = character.Story?.Title;

            return View();
        }

        // DİYALOG OLUŞTURMA VE KAYDETME

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDialogue(
            int characterId,
            string Name,
            bool IsSpecial)
        {
            var character = await _context.Characters
                .FirstOrDefaultAsync(x => x.Id == characterId);

            if (character == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(Name))
                return RedirectToAction(nameof(CreateDialogue), new { id = characterId });

            var dialogue = new DialogueTree
            {
                StoryId = character.StoryId,
                CharacterId = character.Id,
                Name = Name.Trim(),
                IsSpecial = IsSpecial
            };

            _context.DialogueTrees.Add(dialogue);
            await _context.SaveChangesAsync();

            var startingNode = new DialogueNode
            {
                DialogueTreeId = dialogue.Id,
                Text = string.Empty,
                IsStartingNode = true
            };

            _context.DialogueNodes.Add(startingNode);
            await _context.SaveChangesAsync();

            dialogue.StartingNodeId = startingNode.Id;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Dialogues), new { id = character.Id });
        }

        // DİYALOG DÜZENLEME EKRANI

        [HttpGet]
        public async Task<IActionResult> EditDialogue(int id)
        {
            var dialogue = await _context.DialogueTrees
                .Include(x => x.Character)
                .Include(x => x.Story)
                .Include(x => x.StartingNode)
                    .ThenInclude(x => x!.DialogueQuestions)
                        .ThenInclude(x => x.NextNode)
                .Include(x => x.DialogueNodes)
                    .ThenInclude(x => x.DialogueQuestions)
                        .ThenInclude(x => x.NextNode)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (dialogue == null)
                return NotFound();

            return View(dialogue);
        }

        // DİYALOG AĞACININ TAMAMINI TEK SEFERDE KAYDETME

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveDialogueTree(
            int dialogueId,
            string treeJson)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                if (string.IsNullOrWhiteSpace(treeJson))
                    throw new InvalidOperationException("Diyalog verisi boş.");

                var dialogue = await _context.DialogueTrees
                    .Include(x => x.StartingNode)
                    .FirstOrDefaultAsync(x => x.Id == dialogueId);

                if (dialogue == null || dialogue.StartingNode == null)
                    return NotFound();

                var dto = JsonSerializer.Deserialize<DialogueTreeEditDto>(
                    treeJson,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (dto == null ||
                    dto.DialogueId != dialogueId ||
                    dto.StartingNode == null ||
                    dto.StartingNode.Id != dialogue.StartingNode.Id)
                {
                    throw new InvalidOperationException("Diyalog verisi geçersiz.");
                }

                if (dto.Name != null && dto.Name.Length > 200)
                    throw new InvalidOperationException("Diyalog adı çok uzun.");

                var allNodesList = await _context.DialogueNodes
                    .Where(x => x.DialogueTreeId == dialogueId)
                    .Include(x => x.DialogueQuestions)
                    .ToListAsync();

                var allNodes = allNodesList
                    .Append(dialogue.StartingNode)
                    .DistinctBy(x => x.Id)
                    .ToDictionary(x => x.Id);

                if (!allNodes.ContainsKey(dialogue.StartingNode.Id))
                    throw new InvalidOperationException("Başlangıç düğümü bulunamadı.");

                var allQuestions = allNodes.Values
                    .SelectMany(x => x.DialogueQuestions)
                    .DistinctBy(x => x.Id)
                    .ToDictionary(x => x.Id);

                var keptNodeIds = new HashSet<int>();
                var keptQuestionIds = new HashSet<int>();

                async Task<DialogueNode> SaveNode(
                    DialogueNodeEditDto nodeDto,
                    DialogueNode? parentNode,
                    bool isStartingNode = false)
                {
                    if (nodeDto == null)
                        throw new InvalidOperationException("Düğüm verisi eksik.");

                    if (nodeDto.Questions == null)
                        throw new InvalidOperationException("Soru listesi geçersiz.");

                    if (nodeDto.Questions.Count > 4)
                        throw new InvalidOperationException(
                            "Bir diyalog kutusuna en fazla 4 soru eklenebilir.");

                    DialogueNode node;

                    if (nodeDto.Id > 0)
                    {
                        if (!allNodes.TryGetValue(nodeDto.Id, out node!))
                            throw new InvalidOperationException("Geçersiz cevap düğümü.");

                        if (isStartingNode && node.Id != dialogue.StartingNode.Id)
                            throw new InvalidOperationException("Başlangıç düğümü değiştirilemez.");

                        if (!isStartingNode && node.IsStartingNode)
                            throw new InvalidOperationException("Başlangıç düğümü alt cevap olarak kullanılamaz.");

                        node.Text = nodeDto.Text ?? string.Empty;
                    }
                    else
                    {
                        if (isStartingNode)
                            throw new InvalidOperationException("Başlangıç düğümü oluşturulamaz.");

                        node = new DialogueNode
                        {
                            DialogueTreeId = dialogueId,
                            Text = nodeDto.Text ?? string.Empty,
                            IsStartingNode = false
                        };

                        _context.DialogueNodes.Add(node);

                        // Yeni düğümün gerçek ID'sini almak için kaydet.
                        await _context.SaveChangesAsync();
                    }

                    if (!keptNodeIds.Add(node.Id))
                        throw new InvalidOperationException(
                            "Aynı cevap düğümü birden fazla yerde kullanılmış.");

                    node.ParentNodeId = parentNode?.Id;
                    node.IsStartingNode = isStartingNode;

                    for (int i = 0; i < nodeDto.Questions.Count; i++)
                    {
                        var questionDto = nodeDto.Questions[i];

                        if (questionDto == null)
                            throw new InvalidOperationException("Soru verisi eksik.");

                        if (string.IsNullOrWhiteSpace(questionDto.QuestionText))
                            throw new InvalidOperationException("Soru metni boş bırakılamaz.");

                        if (questionDto.QuestionText.Length > 500)
                            throw new InvalidOperationException("Soru metni çok uzun.");

                        if (questionDto.Answer == null)
                            throw new InvalidOperationException("Sorunun cevap düğümü bulunamadı.");

                        DialogueQuestion? question = null;

                        if (questionDto.Id > 0)
                        {
                            if (!allQuestions.TryGetValue(questionDto.Id, out question))
                                throw new InvalidOperationException("Geçersiz soru.");

                            if (question.DialogueNodeId != node.Id)
                                throw new InvalidOperationException("Soru yanlış dala taşınmış.");

                            if (!keptQuestionIds.Add(question.Id))
                                throw new InvalidOperationException("Aynı soru birden fazla yerde kullanılmış.");

                            if (questionDto.Answer.Id != question.NextNodeId)
                                throw new InvalidOperationException(
                                    "Mevcut sorunun cevap bağlantısı değiştirilemez.");

                            question.QuestionText = questionDto.QuestionText.Trim();
                            question.DisplayOrder = i + 1;
                        }
                        else
                        {
                            if (questionDto.Answer.Id != 0)
                                throw new InvalidOperationException(
                                    "Yeni soru mevcut bir cevap düğümüne bağlanamaz.");
                        }

                        // Önce cevap düğümünü kaydet ve gerçek ID'sini al.
                        var answerNode = await SaveNode(
                            questionDto.Answer,
                            node);

                        if (question == null)
                        {
                            question = new DialogueQuestion
                            {
                                DialogueNodeId = node.Id,
                                QuestionText = questionDto.QuestionText.Trim(),
                                NextNodeId = answerNode.Id,
                                DisplayOrder = i + 1
                            };

                            _context.DialogueQuestions.Add(question);
                            await _context.SaveChangesAsync();

                            keptQuestionIds.Add(question.Id);
                        }
                        else
                        {
                            // Var olan sorunun bağlantısını da doğrula.
                            question.NextNodeId = answerNode.Id;
                        }
                    }

                    await _context.SaveChangesAsync();

                    return node;
                }

                await SaveNode(dto.StartingNode, null, true);

                if (!string.IsNullOrWhiteSpace(dto.Name))
                    dialogue.Name = dto.Name.Trim();

                await _context.SaveChangesAsync();

                // Artık kullanılmayan eski soruları bul.
                var removedQuestionIds = allQuestions.Keys
                    .Where(id => !keptQuestionIds.Contains(id))
                    .ToList();

                // Artık kullanılmayan eski düğümleri bul.
                var removedNodeIds = allNodes.Keys
                    .Where(id => !keptNodeIds.Contains(id))
                    .ToList();

                if (removedQuestionIds.Count > 0)
                {
                    var actions = await _context.DialogueActions
                        .Where(x => removedQuestionIds.Contains(x.DialogueQuestionId))
                        .ToListAsync();

                    var conditions = await _context.DialogueConditions
                        .Where(x => removedQuestionIds.Contains(x.RequiredQuestionId))
                        .ToListAsync();

                    var usedQuestions = await _context.UsedQuestions
                        .Where(x => removedQuestionIds.Contains(x.DialogueQuestionId))
                        .ToListAsync();

                    _context.DialogueActions.RemoveRange(actions);
                    _context.DialogueConditions.RemoveRange(conditions);
                    _context.UsedQuestions.RemoveRange(usedQuestions);

                    var questionsToRemove = removedQuestionIds
                        .Where(allQuestions.ContainsKey)
                        .Select(id => allQuestions[id])
                        .ToList();

                    _context.DialogueQuestions.RemoveRange(questionsToRemove);
                }

                // Önce soru ilişkilerini temizle.
                await _context.SaveChangesAsync();

                if (removedNodeIds.Count > 0)
                {
                    var progresses = await _context.PlayerDialogueProgresses
                        .Where(x =>
                            x.CurrentNodeId.HasValue &&
                            removedNodeIds.Contains(x.CurrentNodeId.Value))
                        .ToListAsync();

                    foreach (var progress in progresses)
                        progress.CurrentNodeId = null;

                    var nodesToRemove = removedNodeIds
                        .Where(allNodes.ContainsKey)
                        .Select(id => allNodes[id])
                        .ToList();

                    // Kendine referans veren ebeveyn bağlantılarını kaldır.
                    foreach (var node in nodesToRemove)
                        node.ParentNodeId = null;

                    await _context.SaveChangesAsync();

                    _context.DialogueNodes.RemoveRange(nodesToRemove);
                    await _context.SaveChangesAsync();
                }

                await transaction.CommitAsync();

                return RedirectToAction(
                    nameof(EditDialogue),
                    new { id = dialogueId });
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();

                TempData["DialogueError"] =
                    "Diyalog kaydedilemedi. Değişiklikleri kontrol et.";

                return RedirectToAction(
                    nameof(EditDialogue),
                    new { id = dialogueId });
            }
        }

        // AÇILIŞ KONUŞMASINI KAYDETME

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveStartingNode(int dialogueId, string Text)
        {
            var dialogue = await _context.DialogueTrees
                .Include(x => x.StartingNode)
                .FirstOrDefaultAsync(x => x.Id == dialogueId);

            if (dialogue?.StartingNode == null)
                return NotFound();

            dialogue.StartingNode.Text = Text?.Trim() ?? string.Empty;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(EditDialogue), new { id = dialogueId });
        }

        // ALT DİYALOG CEVABINI KAYDETME

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveDialogueNode(
            int dialogueId,
            int nodeId,
            string Text)
        {
            var node = await _context.DialogueNodes
                .FirstOrDefaultAsync(x =>
                    x.Id == nodeId &&
                    x.DialogueTreeId == dialogueId);

            if (node == null)
                return NotFound();

            node.Text = Text?.Trim() ?? string.Empty;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(EditDialogue), new { id = dialogueId });
        }

        // DİYALOG SORUSU EKLEME

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddDialogueQuestion(
            int dialogueId,
            int nodeId,
            string questionText)
        {
            var dialogue = await _context.DialogueTrees
                .FirstOrDefaultAsync(x => x.Id == dialogueId);

            if (dialogue == null)
                return NotFound();

            var node = await _context.DialogueNodes
                .Include(x => x.DialogueQuestions)
                .FirstOrDefaultAsync(x =>
                    x.Id == nodeId &&
                    x.DialogueTreeId == dialogueId);

            if (node == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(questionText))
            {
                TempData["DialogueError"] = "Soru metni boş bırakılamaz.";
                return RedirectToAction(nameof(EditDialogue), new { id = dialogueId });
            }

            if (node.DialogueQuestions.Count >= 4)
            {
                TempData["DialogueError"] =
                    "Bir diyalog kutusuna en fazla 4 soru ekleyebilirsin.";

                return RedirectToAction(nameof(EditDialogue), new { id = dialogueId });
            }

            var answerNode = new DialogueNode
            {
                DialogueTreeId = dialogueId,
                ParentNodeId = node.Id,
                Text = string.Empty,
                IsStartingNode = false
            };

            _context.DialogueNodes.Add(answerNode);
            await _context.SaveChangesAsync();

            var question = new DialogueQuestion
            {
                DialogueNodeId = node.Id,
                QuestionText = questionText.Trim(),
                NextNodeId = answerNode.Id,
                DisplayOrder = node.DialogueQuestions.Count + 1
            };

            _context.DialogueQuestions.Add(question);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(EditDialogue), new { id = dialogueId });
        }

        // DİYALOG SORUSUNU DÜZENLEME

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDialogueQuestion(
            int dialogueId,
            int questionId,
            string questionText)
        {
            var question = await _context.DialogueQuestions
                .Include(x => x.DialogueNode)
                .FirstOrDefaultAsync(x =>
                    x.Id == questionId &&
                    x.DialogueNode != null &&
                    x.DialogueNode.DialogueTreeId == dialogueId);

            if (question == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(questionText))
            {
                TempData["DialogueError"] = "Soru metni boş bırakılamaz.";
                return RedirectToAction(nameof(EditDialogue), new { id = dialogueId });
            }

            question.QuestionText = questionText.Trim();

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(EditDialogue), new { id = dialogueId });
        }

        // DİYALOG SORUSUNU VE ALT DALINI SİLME

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteDialogueQuestion(
            int dialogueId,
            int questionId)
        {
            var question = await _context.DialogueQuestions
                .Include(x => x.DialogueNode)
                .FirstOrDefaultAsync(x =>
                    x.Id == questionId &&
                    x.DialogueNode != null &&
                    x.DialogueNode.DialogueTreeId == dialogueId);

            if (question == null)
                return NotFound();

            var allNodes = await _context.DialogueNodes
                .Where(x => x.DialogueTreeId == dialogueId)
                .ToListAsync();

            var nodeIds = new HashSet<int> { question.NextNodeId };

            bool added;

            do
            {
                added = false;

                foreach (var node in allNodes)
                {
                    if (node.ParentNodeId.HasValue &&
                        nodeIds.Contains(node.ParentNodeId.Value) &&
                        nodeIds.Add(node.Id))
                    {
                        added = true;
                    }
                }
            }
            while (added);

            var questionIds = await _context.DialogueQuestions
                .Where(x =>
                    x.Id == questionId ||
                    nodeIds.Contains(x.DialogueNodeId))
                .Select(x => x.Id)
                .ToListAsync();

            var actions = await _context.DialogueActions
                .Where(x => questionIds.Contains(x.DialogueQuestionId))
                .ToListAsync();

            var conditions = await _context.DialogueConditions
                .Where(x => questionIds.Contains(x.RequiredQuestionId))
                .ToListAsync();

            var usedQuestions = await _context.UsedQuestions
                .Where(x => questionIds.Contains(x.DialogueQuestionId))
                .ToListAsync();

            var playerDialogueProgresses = await _context.PlayerDialogueProgresses
                .Where(x =>
                    x.CurrentNodeId.HasValue &&
                    nodeIds.Contains(x.CurrentNodeId.Value))
                .ToListAsync();

            _context.DialogueActions.RemoveRange(actions);
            _context.DialogueConditions.RemoveRange(conditions);
            _context.UsedQuestions.RemoveRange(usedQuestions);

            foreach (var progress in playerDialogueProgresses)
                progress.CurrentNodeId = null;

            var questionsToDelete = await _context.DialogueQuestions
                .Where(x => questionIds.Contains(x.Id))
                .ToListAsync();

            _context.DialogueQuestions.RemoveRange(questionsToDelete);

            foreach (var node in allNodes.Where(x => nodeIds.Contains(x.Id)))
                node.ParentNodeId = null;

            await _context.SaveChangesAsync();

            var nodesToDelete = allNodes
                .Where(x => nodeIds.Contains(x.Id))
                .ToList();

            _context.DialogueNodes.RemoveRange(nodesToDelete);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(EditDialogue), new { id = dialogueId });
        }

        // DİYALOG ADINI DÜZENLEME

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RenameDialogue(
            int dialogueId,
            int characterId,
            string name)
        {
            var dialogue = await _context.DialogueTrees
                .FirstOrDefaultAsync(x =>
                    x.Id == dialogueId &&
                    x.CharacterId == characterId);

            if (dialogue == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["DialogueError"] = "Diyalog adı boş bırakılamaz.";
                return RedirectToAction(nameof(EditDialogue), new { id = dialogueId });
            }

            dialogue.Name = name.Trim();

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(EditDialogue), new { id = dialogueId });
        }

        // DİYALOĞUN TAMAMINI SİLME

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteDialogue(
            int dialogueId,
            int characterId)
        {
            var dialogue = await _context.DialogueTrees
                .FirstOrDefaultAsync(x =>
                    x.Id == dialogueId &&
                    x.CharacterId == characterId);

            if (dialogue == null)
                return NotFound();

            var characterIdToReturn = dialogue.CharacterId;

            var nodes = await _context.DialogueNodes
                .Where(x => x.DialogueTreeId == dialogueId)
                .ToListAsync();

            var nodeIds = nodes.Select(x => x.Id).ToList();

            var questions = await _context.DialogueQuestions
                .Where(x => nodeIds.Contains(x.DialogueNodeId))
                .ToListAsync();

            var questionIds = questions.Select(x => x.Id).ToList();

            var actions = await _context.DialogueActions
                .Where(x => questionIds.Contains(x.DialogueQuestionId))
                .ToListAsync();

            var conditions = await _context.DialogueConditions
                .Where(x =>
                    x.DialogueTreeId == dialogueId ||
                    questionIds.Contains(x.RequiredQuestionId))
                .ToListAsync();

            var usedQuestions = await _context.UsedQuestions
                .Where(x => questionIds.Contains(x.DialogueQuestionId))
                .ToListAsync();

            var unlockedDialogues = await _context.UnlockedDialogues
                .Where(x => x.DialogueTreeId == dialogueId)
                .ToListAsync();

            var playerDialogueProgresses = await _context.PlayerDialogueProgresses
                .Where(x => x.DialogueTreeId == dialogueId)
                .ToListAsync();

            _context.DialogueActions.RemoveRange(actions);
            _context.DialogueConditions.RemoveRange(conditions);
            _context.UsedQuestions.RemoveRange(usedQuestions);
            _context.UnlockedDialogues.RemoveRange(unlockedDialogues);
            _context.PlayerDialogueProgresses.RemoveRange(playerDialogueProgresses);

            _context.DialogueQuestions.RemoveRange(questions);

            dialogue.StartingNodeId = null;

            foreach (var node in nodes)
                node.ParentNodeId = null;

            await _context.SaveChangesAsync();

            _context.DialogueNodes.RemoveRange(nodes);
            await _context.SaveChangesAsync();

            _context.DialogueTrees.Remove(dialogue);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Dialogues), new { id = characterIdToReturn });
        }

        // ÖZEL DİYALOG KOŞULLARINI DÜZENLEME EKRANI

        [HttpGet]
        public async Task<IActionResult> EditDialogueConditions(int id)
        {
            var dialogue = await _context.DialogueTrees
                .Include(x => x.Character)
                .Include(x => x.Story)
                .Include(x => x.Conditions)
                    .ThenInclude(x => x.RequiredQuestion)
                        .ThenInclude(x => x!.DialogueNode)
                            .ThenInclude(x => x!.DialogueTree)
                                .ThenInclude(x => x!.Character)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (dialogue == null || !dialogue.IsSpecial)
                return NotFound();

            var availableQuestions = await _context.DialogueQuestions
                .Where(q =>
                    q.DialogueNode != null &&
                    q.DialogueNode.DialogueTree != null &&
                    q.DialogueNode.DialogueTree.StoryId == dialogue.StoryId &&
                    q.DialogueNode.DialogueTree.IsSpecial == false)
                .Include(q => q.DialogueNode)
                    .ThenInclude(n => n!.DialogueTree)
                        .ThenInclude(t => t!.Character)
                .OrderBy(q => q.DialogueNode!.DialogueTree!.Character!.Name)
                .ThenBy(q => q.DialogueNode!.DialogueTree!.Name)
                .ThenBy(q => q.DisplayOrder)
                .ToListAsync();

            ViewBag.AvailableQuestions = availableQuestions;

            return View(dialogue);
        }

        // ÖZEL DİYALOG KOŞULUNA SORU EKLEME

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddDialogueCondition(
            int dialogueId,
            int requiredQuestionId,
            int groupOrder)
        {
            var dialogue = await _context.DialogueTrees
                .FirstOrDefaultAsync(x => x.Id == dialogueId);

            if (dialogue == null || !dialogue.IsSpecial)
                return NotFound();

            if (groupOrder < 1)
            {
                TempData["DialogueError"] = "Koşul grubu en az 1 olmalıdır.";
                return RedirectToAction(nameof(EditDialogueConditions), new { id = dialogueId });
            }

            var question = await _context.DialogueQuestions
                .Include(x => x.DialogueNode)
                    .ThenInclude(x => x!.DialogueTree)
                .FirstOrDefaultAsync(x => x.Id == requiredQuestionId);

            if (question?.DialogueNode?.DialogueTree == null ||
                question.DialogueNode.DialogueTree.StoryId != dialogue.StoryId ||
                question.DialogueNode.DialogueTree.IsSpecial)
            {
                TempData["DialogueError"] = "Geçerli bir normal diyalog sorusu seçmelisin.";
                return RedirectToAction(nameof(EditDialogueConditions), new { id = dialogueId });
            }

            var alreadyExists = await _context.DialogueConditions.AnyAsync(x =>
                x.DialogueTreeId == dialogueId &&
                x.RequiredQuestionId == requiredQuestionId &&
                x.GroupOrder == groupOrder);

            if (alreadyExists)
            {
                TempData["DialogueError"] = "Bu soru bu koşul grubuna zaten eklenmiş.";
                return RedirectToAction(nameof(EditDialogueConditions), new { id = dialogueId });
            }

            var lastSequence = await _context.DialogueConditions
                .Where(x =>
                    x.DialogueTreeId == dialogueId &&
                    x.GroupOrder == groupOrder)
                .Select(x => (int?)x.SequenceOrder)
                .MaxAsync() ?? 0;

            var condition = new DialogueCondition
            {
                DialogueTreeId = dialogueId,
                RequiredQuestionId = requiredQuestionId,
                GroupOrder = groupOrder,
                SequenceOrder = lastSequence + 1
            };

            _context.DialogueConditions.Add(condition);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(EditDialogueConditions), new { id = dialogueId });
        }

        // ÖZEL DİYALOG KOŞULUNU SİLME

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteDialogueCondition(
            int dialogueId,
            int conditionId)
        {
            var condition = await _context.DialogueConditions
                .FirstOrDefaultAsync(x =>
                    x.Id == conditionId &&
                    x.DialogueTreeId == dialogueId);

            if (condition == null)
                return NotFound();

            _context.DialogueConditions.Remove(condition);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(EditDialogueConditions), new { id = dialogueId });
        }
    }
}
