using SmartChildGrowth.Models;

namespace SmartChildGrowth.ViewModels
{
    public class AdminUserRow
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = "Parent";
        public bool IsActive { get; set; }
        public int ChildrenCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalChildren { get; set; }
        public int TotalGrowthRecords { get; set; }
        public int TotalNutritionRecords { get; set; }
        public int TotalFoodItems { get; set; }
        public int TotalMealPlans { get; set; }
        public int TotalRecommendations { get; set; }
        public List<AdminUserRow> RecentUsers { get; set; } = new();
        public List<Child> RecentChildren { get; set; } = new();
    }
}
