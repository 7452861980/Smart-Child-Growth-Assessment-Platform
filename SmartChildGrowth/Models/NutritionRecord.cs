using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartChildGrowth.Models
{
    public class NutritionRecord
    {
        public int Id { get; set; }

        [Required]
        public int ChildId { get; set; }

        [ForeignKey(nameof(ChildId))]
        public Child? Child { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [NotFutureDate]
        [Display(Name = "Assessment Date")]
        public DateTime AssessmentDate { get; set; } = DateTime.Today;

        [Required]
        [Range(1, 8, ErrorMessage = "Meals per day must be between 1 and 8.")]
        [Display(Name = "Meals Per Day")]
        public int MealsPerDay { get; set; } = 3;

        [Range(0, 10)]
        [Display(Name = "Fruits (Servings/Day)")]
        public int FruitServings { get; set; } = 2;

        [Range(0, 10)]
        [Display(Name = "Vegetables (Servings/Day)")]
        public int VegetableServings { get; set; } = 2;

        [Required]
        [Range(0, 20, ErrorMessage = "Enter between 0 and 20 servings.")]
        [Display(Name = "Fruits & Vegetables (Total Servings/Day)")]
        public int FruitVegServings { get; set; } = 4;

        [Required]
        [Range(0, 10, ErrorMessage = "Enter between 0 and 10 servings.")]
        [Display(Name = "Protein Foods (Servings/Day)")]
        public int ProteinServings { get; set; } = 2;

        [Required]
        [Range(0, 10, ErrorMessage = "Enter between 0 and 10 servings.")]
        [Display(Name = "Dairy / Calcium Foods (Servings/Day)")]
        public int DairyServings { get; set; } = 2;

        [Required]
        [Range(0, 15, ErrorMessage = "Enter between 0 and 15 glasses.")]
        [Display(Name = "Water Intake (Glasses/Day)")]
        public int WaterGlasses { get; set; } = 5;

        [StringLength(200)]
        [Display(Name = "Breakfast Intake")]
        public string? BreakfastNotes { get; set; }

        [StringLength(200)]
        [Display(Name = "Lunch Intake")]
        public string? LunchNotes { get; set; }

        [StringLength(200)]
        [Display(Name = "Dinner Intake")]
        public string? DinnerNotes { get; set; }

        [Required]
        [StringLength(40)]
        [Display(Name = "Packaged / Sugary Snack Frequency")]
        public string JunkFoodFrequency { get; set; } = "1-2 times/week";

        [Required]
        [StringLength(40)]
        [Display(Name = "Appetite & Eating Pattern")]
        public string AppetiteLevel { get; set; } = "Good";

        [StringLength(300)]
        [Display(Name = "Reported Food Allergies / Sensitivities")]
        public string? AllergiesNoted { get; set; }

        [Display(Name = "Nutrition Score")]
        public int NutritionScore { get; set; }

        [StringLength(1200)]
        [Display(Name = "General Nutritional Guidance")]
        public string GuidanceSummary { get; set; } = string.Empty;
    }
}
