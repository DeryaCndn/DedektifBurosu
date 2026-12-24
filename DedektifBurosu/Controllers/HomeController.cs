
using DedektifBurosu.Models;
using DedektifBurosu.Models.Cases;
using DedektifBurosu.Models.Evidence;
using DedektifBurosu.Models.Suspects;
using DedektifBurosu.Models.Witnesses;
using DedektifBurosu.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Linq;

namespace DedektifBurosu.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var viewModel = new HomeViewModel
            {
                Cases = CaseData.AllCases
                    .OrderBy(x => Guid.NewGuid())
                    .Take(4)
                    .ToList(),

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

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
