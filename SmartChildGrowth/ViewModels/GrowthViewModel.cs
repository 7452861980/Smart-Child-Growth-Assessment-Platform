using SmartChildGrowth.Models;
using SmartChildGrowth.Services;

namespace SmartChildGrowth.ViewModels
{
    public class GrowthViewModel
    {
        public List<Child> Children { get; set; } = new();
        public Child? SelectedChild { get; set; }
        public GrowthRecord NewRecord { get; set; } = new();
        public List<GrowthRecord> Records { get; set; } = new();
        public GrowthAssessmentResult? LatestEvaluation { get; set; }

        public string ChartLabelsJson { get; set; } = "[]";
        public string ChildHeightJson { get; set; } = "[]";
        public string WhoMedianHeightJson { get; set; } = "[]";
        public string ChildWeightJson { get; set; } = "[]";
        public string WhoMedianWeightJson { get; set; } = "[]";
        public string ChildBmiJson { get; set; } = "[]";
        public string WhoBmiLowJson { get; set; } = "[]";
        public string WhoBmiHighJson { get; set; } = "[]";
    }
}
