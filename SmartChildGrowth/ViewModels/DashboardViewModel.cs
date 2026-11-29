using SmartChildGrowth.Models;
using SmartChildGrowth.Services;

namespace SmartChildGrowth.ViewModels
{
    public class ActivityItem
    {
        public string Icon { get; set; } = "bi-activity";
        public string BadgeClass { get; set; } = "bg-sky-soft";
        public string Title { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public DateTime Date { get; set; }
    }

    public class DashboardViewModel
    {
        public string ParentName { get; set; } = string.Empty;
        public string ParentEmail { get; set; } = string.Empty;
        public List<Child> Children { get; set; } = new();
        public Child? SelectedChild { get; set; }
        public GrowthRecord? LatestGrowth { get; set; }
        public NutritionRecord? LatestNutrition { get; set; }
        public GrowthAssessmentResult? LatestGrowthEval { get; set; }
        public List<NutritionRecommendation> Recommendations { get; set; } = new();

        // Real database-connected summary metrics
        public int TotalChildrenCount { get; set; }
        public int TotalGrowthRecordsCount { get; set; }
        public int TotalNutritionRecordsCount { get; set; }
        public int RecentActivitiesCount { get; set; }
        public List<ActivityItem> RecentActivities { get; set; } = new();

        public string ChartLabelsJson { get; set; } = "[]";
        public string ChildHeightJson { get; set; } = "[]";
        public string WhoHeightJson { get; set; } = "[]";
        public string ChildWeightJson { get; set; } = "[]";
        public string WhoWeightJson { get; set; } = "[]";
    }
}
