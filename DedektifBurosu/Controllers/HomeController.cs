
using DedektifBurosu.Models;
using DedektifBurosu.Models.Cases;
using DedektifBurosu.Models.Data;
using DedektifBurosu.Models.Evidence;
using DedektifBurosu.Models.Suspects;
using DedektifBurosu.Models.ViewModels;
using DedektifBurosu.Models.Witnesses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace DedektifBurosu.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Yönetim panelinden yayınlanan hikâyeleri getir.
            var publishedStories = await _context.Stories
                .Where(x => x.IsPublished)
                .ToListAsync();

            // Yayınlanan hikâyeler arasından en fazla dört tanesini seç.
            var cases = publishedStories
                .OrderBy(x => Guid.NewGuid())
                .Take(4)
                .Select(x => new CaseModel
                {
                    Id = x.Id,
                    Title = x.Title,
                    Description = x.Description,
                    Image = x.CoverImage,
                    Status = "YAYINDA",
                    Priority = "—",
                    IsEmpty = false
                })
                .ToList();

            // Her zaman dört kutu bulunmasını sağla.
            while (cases.Count < 4)
            {
                cases.Add(new CaseModel
                {
                    Id = 0,
                    Title = "Yeni dosya bekleniyor",
                    Description = string.Empty,
                    Image = string.Empty,
                    Status = string.Empty,
                    Priority = string.Empty,
                    IsEmpty = true
                });
            }

            var viewModel = new HomeViewModel
            {
                Cases = cases,

                Evidence = EvidenceData.AllEvidence,

                Suspects = SuspectData.AllSuspects,

                Witnesses = WitnessData.AllWitnesses
            };

            return View(viewModel);
        }

        public IActionResult Case(int id)
        {
            var selectedCase = CaseData.AllCases
                .FirstOrDefault(x => x.Id == id);

            if (selectedCase == null)
            {
                return NotFound();
            }

            return View(selectedCase);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}
