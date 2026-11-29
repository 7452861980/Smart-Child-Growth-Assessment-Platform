using System.ComponentModel.DataAnnotations;

namespace SmartChildGrowth.Models
{
    public class MealPlan
    {
        public int Id { get; set; }

        [Required]
        [StringLength(120)]
        [Display(Name = "Meal Title")]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        [Display(Name = "Meal Type")]
        public string MealType { get; set; } = "Breakfast";

        [Required]
        [StringLength(30)]
        [Display(Name = "Age Group")]
        public string AgeGroup { get; set; } = "4-8 Years";

        [Required]
        [StringLength(25)]
        [Display(Name = "Diet Type")]
        public string DietType { get; set; } = "Vegetarian";

        [Required]
        [StringLength(500)]
        [Display(Name = "Meal Components")]
        public string FoodItemsDescription { get; set; } = string.Empty;

        [Required]
        [StringLength(250)]
        [Display(Name = "Nutritional Highlights")]
        public string NutritionalHighlights { get; set; } = string.Empty;

        [StringLength(200)]
        [Display(Name = "Allergen Notes")]
        public string? AllergenTags { get; set; }

        [StringLength(300)]
        [Display(Name = "Preparation Tip")]
        public string? PrepTips { get; set; }

        [Range(50, 1500)]
        [Display(Name = "Estimated Calories")]
        public int EstimatedCalories { get; set; } = 300;

        public bool IsActive { get; set; } = true;
    }
}
