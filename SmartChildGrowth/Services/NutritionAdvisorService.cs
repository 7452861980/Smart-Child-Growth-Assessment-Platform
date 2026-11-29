using SmartChildGrowth.Models;

namespace SmartChildGrowth.Services
{
    public class NutritionAdvisorService
    {
        public (int Score, string Guidance) EvaluateNutrition(NutritionRecord record, Child child)
        {
            int score = 0;
            var tips = new List<string>();

            // Meals per day (ideal 3-5 structured meals/snacks)
            if (record.MealsPerDay is >= 3 and <= 5)
                score += 15;
            else
            {
                score += 8;
                tips.Add("Aim for 3 balanced main meals plus 1–2 nutritious snacks to keep energy steady.");
            }

            // Fruits & Vegetables (target >= 4 servings)
            score += Math.Min(25, record.FruitVegServings * 6);
            if (record.FruitVegServings < 3)
                tips.Add("Add colorful fruits and leafy/seasonal vegetables to at least two meals daily for fiber and micronutrients.");

            // Protein (target >= 2-3 servings)
            score += Math.Min(20, record.ProteinServings * 8);
            if (record.ProteinServings < 2)
                tips.Add("Include age-appropriate protein sources (lentils, paneer, eggs, fish, beans, or lean poultry) to support healthy muscle and height growth.");

            // Dairy / Calcium (target >= 2 servings)
            score += Math.Min(15, record.DairyServings * 7);
            if (record.DairyServings < 2)
                tips.Add("Offer calcium-rich foods such as milk, curd/yogurt, ragi, or fortified alternatives for strong bone development.");

            // Water intake (target >= 5 glasses depending on age)
            int recommendedGlasses = (child.AgeInMonths / 12) <= 4 ? 4 : 6;
            if (record.WaterGlasses >= recommendedGlasses)
                score += 15;
            else
            {
                score += Math.Max(4, record.WaterGlasses * 2);
                tips.Add($"Encourage around {recommendedGlasses}+ glasses of plain water daily and limit sweetened beverages.");
            }

            // Junk food penalty/bonus
            score += record.JunkFoodFrequency switch
            {
                "Rarely" => 10,
                "1-2 times/week" => 7,
                "3-4 times/week" => 3,
                _ => 0
            };
            if (record.JunkFoodFrequency is "3-4 times/week" or "Daily")
                tips.Add("Gradually swap packaged sugary snacks with fruit slices, roasted makhana, nuts (if allergy-safe), or homemade smoothies.");

            if (record.AppetiteLevel.Contains("Low", StringComparison.OrdinalIgnoreCase))
                tips.Add("For picky or low appetites, serve smaller colorful portions at consistent times and avoid screen distractions during meals.");

            if (!string.IsNullOrWhiteSpace(record.AllergiesNoted))
                tips.Add($"Allergy note recorded ({record.AllergiesNoted}): ensure safe nutrient substitutes are used.");

            score = Math.Clamp(score, 0, 100);

            if (tips.Count == 0)
                tips.Add("Great nutritional balance! Continue offering diverse whole foods, adequate hydration, and consistent mealtime routines.");

            tips.Add("Note: This guidance is educational and does not replace advice from a registered dietitian or pediatrician.");

            return (score, string.Join(" ", tips));
        }
    }
}
