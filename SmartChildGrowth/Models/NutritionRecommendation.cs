using System.ComponentModel.DataAnnotations;

namespace SmartChildGrowth.Models
{
    public class NutritionRecommendation
    {
        public int Id { get; set; }

        [Required]
        [StringLength(120)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        [Display(Name = "Age Group")]
        public string AgeGroup { get; set; } = "All";

        [Required]
        [StringLength(50)]
        [Display(Name = "Focus Area")]
        public string FocusArea { get; set; } = "General";

        [Required]
        [StringLength(600)]
        [Display(Name = "Recommendation Details")]
        public string RecommendationText { get; set; } = string.Empty;

        [StringLength(20)]
        [Display(Name = "Priority")]
        public string PriorityLevel { get; set; } = "Recommended";

        public bool IsActive { get; set; } = true;
    }
}
