using System.ComponentModel.DataAnnotations;

namespace SmartChildGrowth.Models
{
    /// <summary>
    /// Validates that a child's date of birth is in the past and age is between 0 and 18 years.
    /// </summary>
    public class ChildBirthDateAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is not DateTime dob)
                return new ValidationResult("Please enter a valid date of birth.");

            var today = DateTime.Today;
            if (dob.Date > today)
                return new ValidationResult("Date of birth cannot be in the future.");

            if (dob.Date < today.AddYears(-18))
                return new ValidationResult("This platform supports children and adolescents up to 18 years old.");

            return ValidationResult.Success;
        }
    }

    /// <summary>
    /// Validates that a measurement or assessment date is not in the future.
    /// </summary>
    public class NotFutureDateAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is DateTime dt && dt.Date > DateTime.Today)
                return new ValidationResult("Date cannot be in the future.");

            return ValidationResult.Success;
        }
    }
}
