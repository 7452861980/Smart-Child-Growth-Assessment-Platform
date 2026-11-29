using SmartChildGrowth.Models;

namespace SmartChildGrowth.ViewModels
{
    public class MealPlannerViewModel
    {
        public List<Child> Children { get; set; } = new();
        public Child? SelectedChild { get; set; }
        public string SelectedDietType { get; set; } = "All";
        public string SelectedMealType { get; set; } = "All";
        public string SelectedAgeGroup { get; set; } = "All";
        public bool HideAllergens { get; set; } = true;
        public List<MealPlan> MealPlans { get; set; } = new();
        public List<FoodItem> FoodItems { get; set; } = new();
    }
}
