using SmartChildGrowth.Models;

namespace SmartChildGrowth.ViewModels
{
    public class NutritionViewModel
    {
        public List<Child> Children { get; set; } = new();
        public Child? SelectedChild { get; set; }
        public NutritionRecord NewAssessment { get; set; } = new();
        public List<NutritionRecord> PastAssessments { get; set; } = new();
        public List<NutritionRecommendation> Recommendations { get; set; } = new();
    }
}
