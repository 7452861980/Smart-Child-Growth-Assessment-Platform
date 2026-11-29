using System.ComponentModel.DataAnnotations;

namespace SmartChildGrowth.Models
{
    public class FoodItem
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Food Name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Category { get; set; } = "Fruits & Vegetables";

        [Required]
        [StringLength(25)]
        [Display(Name = "Diet Type")]
        public string DietType { get; set; } = "Vegetarian";

        [Required]
        [StringLength(30)]
        [Display(Name = "Recommended Age Group")]
        public string AgeGroup { get; set; } = "All";

        [Required]
        [StringLength(200)]
        [Display(Name = "Key Nutrients")]
        public string KeyNutrients { get; set; } = string.Empty;

        [Range(0, 1500)]
        [Display(Name = "Calories / Serving")]
        public int CaloriesPerServing { get; set; }

        [Required]
        [StringLength(80)]
        [Display(Name = "Serving Size")]
        public string ServingSize { get; set; } = "1 bowl";

        [Required]
        [StringLength(400)]
        [Display(Name = "Health Benefits")]
        public string Benefits { get; set; } = string.Empty;

        [StringLength(150)]
        [Display(Name = "Common Allergen Tag")]
        public string? AllergenInfo { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
