using SmartChildGrowth.Models;

namespace SmartChildGrowth.Services
{
    public record WhoReferencePoint(
        int AgeMonths,
        double MedianHeightCm,
        double HeightSd,
        double MedianWeightKg,
        double WeightSd,
        double BmiLowHealthy,
        double BmiMedian,
        double BmiHighHealthy);

    public record GrowthAssessmentResult(
        double Bmi,
        string WhoHeightStatus,
        string WhoWeightStatus,
        string BmiCategory,
        double ReferenceMedianHeight,
        double ReferenceMedianWeight,
        double ReferenceHealthyBmiLow,
        double ReferenceHealthyBmiHigh,
        string ExplanationText);

    public class WhoGrowthService
    {
        // WHO Child Growth Standards (0-60m) & WHO 2007 Reference (61-216m) median & SD reference points
        private static readonly WhoReferencePoint[] MaleCurve =
        {
            new(0,   49.9, 1.9,  3.3, 0.4, 11.3, 13.4, 15.8),
            new(6,   67.6, 2.1,  7.9, 0.9, 14.8, 17.3, 19.6),
            new(12,  75.7, 2.4,  9.6, 1.1, 14.6, 16.8, 19.0),
            new(24,  87.1, 3.0, 12.2, 1.4, 13.9, 15.7, 17.8),
            new(36,  96.1, 3.6, 14.3, 1.7, 13.6, 15.6, 17.6),
            new(48, 103.3, 4.1, 16.3, 2.0, 13.4, 15.3, 17.4),
            new(60, 110.0, 4.5, 18.3, 2.4, 13.2, 15.2, 17.4),
            new(72, 116.0, 4.9, 20.5, 2.8, 13.3, 15.3, 17.6),
            new(96, 127.3, 5.5, 25.4, 3.8, 13.7, 15.7, 18.4),
            new(120,137.8, 6.1, 31.2, 5.2, 14.2, 16.4, 19.7),
            new(144,149.1, 6.9, 39.0, 7.0, 14.9, 17.5, 21.3),
            new(168,163.2, 7.4, 50.8, 8.8, 16.0, 19.0, 23.0),
            new(192,173.4, 7.3, 60.8, 9.6, 17.1, 20.3, 24.4),
            new(216,176.5, 7.2, 65.8, 9.8, 18.0, 21.2, 24.9)
        };

        private static readonly WhoReferencePoint[] FemaleCurve =
        {
            new(0,   49.1, 1.9,  3.2, 0.4, 11.2, 13.3, 15.7),
            new(6,   65.7, 2.1,  7.3, 0.9, 14.3, 16.9, 19.3),
            new(12,  74.0, 2.4,  8.9, 1.1, 14.1, 16.4, 18.7),
            new(24,  85.7, 3.0, 11.5, 1.4, 13.6, 15.4, 17.6),
            new(36,  95.1, 3.6, 13.9, 1.7, 13.4, 15.4, 17.5),
            new(48, 102.7, 4.1, 16.1, 2.1, 13.2, 15.3, 17.5),
            new(60, 109.4, 4.5, 18.2, 2.5, 13.1, 15.2, 17.6),
            new(72, 115.1, 4.9, 20.2, 2.9, 13.1, 15.3, 17.8),
            new(96, 126.6, 5.6, 25.0, 4.0, 13.5, 15.7, 18.7),
            new(120,138.6, 6.3, 31.9, 5.7, 14.0, 16.6, 20.1),
            new(144,151.2, 6.7, 41.5, 7.5, 14.9, 18.0, 21.8),
            new(168,159.8, 6.5, 49.4, 8.2, 15.9, 19.3, 23.3),
            new(192,162.9, 6.4, 53.5, 8.5, 16.7, 20.1, 24.0),
            new(216,163.8, 6.3, 55.2, 8.6, 17.2, 20.5, 24.4)
        };

        public double CalculateBmi(double heightCm, double weightKg)
        {
            if (heightCm <= 0) return 0;
            double heightM = heightCm / 100.0;
            return Math.Round(weightKg / (heightM * heightM), 2);
        }

        public int GetAgeInMonthsAtDate(DateTime dob, DateTime atDate)
        {
            int months = ((atDate.Year - dob.Year) * 12) + atDate.Month - dob.Month;
            if (atDate.Day < dob.Day) months--;
            return Math.Clamp(months, 0, 216);
        }

        public WhoReferencePoint GetWhoReference(string gender, int ageMonths)
        {
            var curve = string.Equals(gender, "Female", StringComparison.OrdinalIgnoreCase)
                ? FemaleCurve
                : MaleCurve;

            int clamped = Math.Clamp(ageMonths, 0, 216);

            for (int i = 0; i < curve.Length - 1; i++)
            {
                var p1 = curve[i];
                var p2 = curve[i + 1];
                if (clamped >= p1.AgeMonths && clamped <= p2.AgeMonths)
                {
                    double t = (double)(clamped - p1.AgeMonths) / (p2.AgeMonths - p1.AgeMonths);
                    return new WhoReferencePoint(
                        clamped,
                        Math.Round(Lerp(p1.MedianHeightCm, p2.MedianHeightCm, t), 1),
                        Math.Round(Lerp(p1.HeightSd, p2.HeightSd, t), 2),
                        Math.Round(Lerp(p1.MedianWeightKg, p2.MedianWeightKg, t), 1),
                        Math.Round(Lerp(p1.WeightSd, p2.WeightSd, t), 2),
                        Math.Round(Lerp(p1.BmiLowHealthy, p2.BmiLowHealthy, t), 1),
                        Math.Round(Lerp(p1.BmiMedian, p2.BmiMedian, t), 1),
                        Math.Round(Lerp(p1.BmiHighHealthy, p2.BmiHighHealthy, t), 1)
                    );
                }
            }

            return curve[^1];
        }

        public GrowthAssessmentResult Evaluate(Child child, double heightCm, double weightKg, DateTime measurementDate)
        {
            int ageMonths = GetAgeInMonthsAtDate(child.DateOfBirth, measurementDate);
            var who = GetWhoReference(child.Gender, ageMonths);
            double bmi = CalculateBmi(heightCm, weightKg);

            double heightZ = (heightCm - who.MedianHeightCm) / who.HeightSd;
            string heightStatus = heightZ switch
            {
                < -2.0 => "Below WHO Expected Range (<-2 SD)",
                < -1.0 => "Slightly Below WHO Median",
                <= 1.5 => "Normal Height for Age (WHO Standard)",
                _ => "Above WHO Median (Tall for Age)"
            };

            double weightZ = (weightKg - who.MedianWeightKg) / who.WeightSd;
            string weightStatus = weightZ switch
            {
                < -2.0 => "Below WHO Weight Reference (<-2 SD)",
                < -1.0 => "Slightly Below WHO Median",
                <= 1.5 => "Healthy Weight for Age (WHO Standard)",
                _ => "Above WHO Median Weight"
            };

            string bmiCategory;
            string explanation;

            if (bmi < who.BmiLowHealthy)
            {
                bmiCategory = "Below Age Reference Band";
                explanation = $"BMI of {bmi:F1} is below the typical WHO reference range ({who.BmiLowHealthy:F1}–{who.BmiHighHealthy:F1}) for age. Consider nutrient-dense meals and discuss steady weight trends with a pediatrician.";
            }
            else if (bmi <= who.BmiHighHealthy)
            {
                bmiCategory = "Within WHO Healthy Growth Band";
                explanation = $"BMI of {bmi:F1} falls comfortably within the age-appropriate WHO reference band ({who.BmiLowHealthy:F1}–{who.BmiHighHealthy:F1}). Continue balanced nutrition and active play.";
            }
            else if (bmi <= who.BmiHighHealthy + 2.5)
            {
                bmiCategory = "Slightly Above Reference Band";
                explanation = $"BMI of {bmi:F1} is modestly above the WHO reference band ({who.BmiLowHealthy:F1}–{who.BmiHighHealthy:F1}). Focus on whole foods, hydration, and regular physical activity; growth spurts also shift proportions.";
            }
            else
            {
                bmiCategory = "Above Age Reference Band";
                explanation = $"BMI of {bmi:F1} is above the typical WHO reference band ({who.BmiLowHealthy:F1}–{who.BmiHighHealthy:F1}). Remember BMI alone is not a medical diagnosis—a pediatrician can evaluate body composition and growth velocity.";
            }

            return new GrowthAssessmentResult(
                bmi,
                heightStatus,
                weightStatus,
                bmiCategory,
                who.MedianHeightCm,
                who.MedianWeightKg,
                who.BmiLowHealthy,
                who.BmiHighHealthy,
                explanation
            );
        }

        private static double Lerp(double a, double b, double t) => a + ((b - a) * t);
    }
}
