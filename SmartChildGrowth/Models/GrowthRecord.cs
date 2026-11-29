using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartChildGrowth.Models
{
    public class GrowthRecord
    {
        public int Id { get; set; }

        [Required]
        public int ChildId { get; set; }

        [ForeignKey(nameof(ChildId))]
        public Child? Child { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [NotFutureDate]
        [Display(Name = "Measurement Date")]
        public DateTime RecordedDate { get; set; } = DateTime.Today;

        [Required]
        [Range(30, 220, ErrorMessage = "Height must be between 30 cm and 220 cm.")]
        [Display(Name = "Height (cm)")]
        public double HeightCm { get; set; }

        [Required]
        [Range(1.5, 150, ErrorMessage = "Weight must be between 1.5 kg and 150 kg.")]
        [Display(Name = "Weight (kg)")]
        public double WeightKg { get; set; }

        [Display(Name = "Calculated BMI")]
        public double Bmi { get; set; }

        [StringLength(100)]
        [Display(Name = "WHO Height Reference")]
        public string WhoHeightStatus { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "WHO Weight Reference")]
        public string WhoWeightStatus { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "Growth Screening Note")]
        public string BmiCategory { get; set; } = string.Empty;

        [StringLength(400)]
        public string? Notes { get; set; }
    }
}
