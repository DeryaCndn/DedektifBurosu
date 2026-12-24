using DedektifBurosu.Models.Cases;
using DedektifBurosu.Models.Evidence;
using DedektifBurosu.Models.Suspects;
using DedektifBurosu.Models.Witnesses;
using System.Collections.Generic;

namespace DedektifBurosu.Models.ViewModels
{
    public class HomeViewModel
    {
        public List<CaseModel> Cases { get; set; } = new();

        public List<EvidenceModel> Evidence { get; set; } = new();

        public List<SuspectModel> Suspects { get; set; } = new();

        public List<WitnessModel> Witnesses { get; set; } = new();
    }
}