using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartChildGrowth.Models
{
    public class Child
    {
        public int Id { get; set; }

        [Required]
        public string ParentId { get; set; } = string.Empty;

        [ForeignKey(nameof(ParentId))]
        public ApplicationUser? Parent { get; set; }

        [Required(ErrorMessage = "Child's full name is required.")]
        [StringLength(100, MinimumLength = 2)]
        [Display(Name = "Child Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date of birth is required.")]
        [DataType(DataType.Date)]
        [ChildBirthDate]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Please select gender.")]
        [StringLength(15)]
        public string Gender { get; set; } = "Male";

        [Required(ErrorMessage = "Height is required.")]
        [Range(30, 220, ErrorMessage = "Height must be between 30 cm and 220 cm.")]
        [Display(Name = "Height (cm)")]
        public double HeightCm { get; set; }

        [Required(ErrorMessage = "Weight is required.")]
        [Range(1.5, 150, ErrorMessage = "Weight must be between 1.5 kg and 150 kg.")]
        [Display(Name = "Weight (kg)")]
        public double WeightKg { get; set; }

        [StringLength(300)]
        [Display(Name = "Known Food Allergies")]
        public string? KnownAllergies { get; set; }

        [Required]
        [StringLength(25)]
        [Display(Name = "Dietary Preference")]
        public string DietaryPreference { get; set; } = "Both";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<GrowthRecord> GrowthRecords { get; set; } = new List<GrowthRecord>();
        public ICollection<NutritionRecord> NutritionRecords { get; set; } = new List<NutritionRecord>();

        [NotMapped]
        public int AgeInMonths
        {
            get
            {
                var today = DateTime.Today;
                int months = ((today.Year - DateOfBirth.Year) * 12) + today.Month - DateOfBirth.Month;
                if (today.Day < DateOfBirth.Day) months--;
                return Math.Max(0, months);
            }
        }

        [NotMapped]
        public string AgeDisplay
        {
            get
            {
                int totalMonths = AgeInMonths;
                int years = totalMonths / 12;
                int months = totalMonths % 12;
                if (years == 0) return $"{months} mo{(months == 1 ? "" : "s")}";
                if (months == 0) return $"{years} yr{(years == 1 ? "" : "s")}";
                return $"{years} yr{(years == 1 ? "" : "s")} {months} mo{(months == 1 ? "" : "s")}";
            }
        }

        [NotMapped]
        public string AgeGroupLabel
        {
            get
            {
                int years = AgeInMonths / 12;
                if (years <= 3) return "1-3 Years";
                if (years <= 8) return "4-8 Years";
                return "9-18 Years";
            }
        }
    }
}
