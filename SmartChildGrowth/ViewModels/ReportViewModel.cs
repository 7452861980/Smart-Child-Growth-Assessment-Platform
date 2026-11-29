using SmartChildGrowth.Models;
using SmartChildGrowth.Services;

namespace SmartChildGrowth.ViewModels
{
    public class ReportViewModel
    {
        public List<Child> Children { get; set; } = new();
        public Child? SelectedChild { get; set; }
        public List<GrowthRecord> GrowthRecords { get; set; } = new();
        public List<NutritionRecord> NutritionRecords { get; set; } = new();
        public GrowthAssessmentResult? LatestEvaluation { get; set; }
        public DateTime GeneratedOn { get; set; } = DateTime.Now;

        public string ChartLabelsJson { get; set; } = "[]";
        public string ChildHeightJson { get; set; } = "[]";
        public string ChildWeightJson { get; set; } = "[]";
        public string ChildBmiJson { get; set; } = "[]";
    }
}
