using Microsoft.AspNetCore.Identity;
using SmartChildGrowth.Models;
using SmartChildGrowth.Services;

namespace SmartChildGrowth.Data
{
    /// <summary>
    /// Thread-safe in-memory data store (no database required; resets when the application stops).
    /// </summary>
    public class InMemoryDataStore
    {
        private readonly object _lock = new();
        private readonly PasswordHasher<ApplicationUser> _passwordHasher = new();

        private int _nextChildId = 1;
        private int _nextGrowthId = 1;
        private int _nextNutritionId = 1;
        private int _nextFoodId = 1;
        private int _nextMealId = 1;
        private int _nextRecId = 1;

        public List<ApplicationUser> Users { get; } = new();
        public List<Child> Children { get; } = new();
        public List<GrowthRecord> GrowthRecords { get; } = new();
        public List<NutritionRecord> NutritionRecords { get; } = new();
        public List<FoodItem> FoodItems { get; } = new();
        public List<MealPlan> MealPlans { get; } = new();
        public List<NutritionRecommendation> NutritionRecommendations { get; } = new();

        public InMemoryDataStore(WhoGrowthService whoService, NutritionAdvisorService nutritionAdvisor)
        {
            Seed(whoService, nutritionAdvisor);
        }

        public string HashPassword(ApplicationUser user, string password) =>
            _passwordHasher.HashPassword(user, password);

        public bool VerifyPassword(ApplicationUser user, string password)
        {
            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
            return result is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
        }

        public int NextChildId() { lock (_lock) return _nextChildId++; }
        public int NextGrowthId() { lock (_lock) return _nextGrowthId++; }
        public int NextNutritionId() { lock (_lock) return _nextNutritionId++; }
        public int NextFoodId() { lock (_lock) return _nextFoodId++; }
        public int NextMealId() { lock (_lock) return _nextMealId++; }
        public int NextRecId() { lock (_lock) return _nextRecId++; }

        private void Seed(WhoGrowthService whoService, NutritionAdvisorService nutritionAdvisor)
        {
            var admin = new ApplicationUser
            {
                Id = Guid.NewGuid().ToString(),
                FullName = "Dr. Ananya Sharma (Admin)",
                Email = "admin@smartgrowth.com",
                Role = "Admin",
                IsActive = true
            };
            admin.PasswordHash = HashPassword(admin, "Admin@123");

            var parent = new ApplicationUser
            {
                Id = Guid.NewGuid().ToString(),
                FullName = "Priya Verma",
                Email = "parent@smartgrowth.com",
                Role = "Parent",
                IsActive = true
            };
            parent.PasswordHash = HashPassword(parent, "Parent@123");

            Users.AddRange(new[] { admin, parent });

            FoodItems.AddRange(new[]
            {
                new FoodItem { Id = NextFoodId(), Name = "Spinach & Moong Dal Khichdi", Category = "Protein", DietType = "Vegetarian", AgeGroup = "1-3 Years", KeyNutrients = "Iron, Plant Protein, Folate", CaloriesPerServing = 210, ServingSize = "1 small bowl (150g)", Benefits = "Easy-to-digest balanced protein and iron for toddlers.", AllergenInfo = "None" },
                new FoodItem { Id = NextFoodId(), Name = "Greek Yogurt with Mixed Berries", Category = "Dairy", DietType = "Vegetarian", AgeGroup = "All", KeyNutrients = "Calcium, Probiotics, Vitamin C", CaloriesPerServing = 140, ServingSize = "1 cup (150g)", Benefits = "Supports gut health, bone mineralization, and immunity.", AllergenInfo = "Dairy" },
                new FoodItem { Id = NextFoodId(), Name = "Boiled Egg & Whole Wheat Toast", Category = "Protein", DietType = "Non-Vegetarian", AgeGroup = "4-8 Years", KeyNutrients = "Choline, Protein, Vitamin B12", CaloriesPerServing = 230, ServingSize = "1 egg + 1 slice", Benefits = "Supports brain development and sustained morning energy.", AllergenInfo = "Egg, Gluten" },
                new FoodItem { Id = NextFoodId(), Name = "Steamed Broccoli & Carrot Sticks", Category = "Fruits & Vegetables", DietType = "Vegetarian", AgeGroup = "All", KeyNutrients = "Vitamin A, Vitamin K, Dietary Fiber", CaloriesPerServing = 65, ServingSize = "1 cup (100g)", Benefits = "Promotes vision, digestion, and micronutrient diversity.", AllergenInfo = "None" },
                new FoodItem { Id = NextFoodId(), Name = "Grilled Salmon Bites", Category = "Protein", DietType = "Non-Vegetarian", AgeGroup = "4-8 Years", KeyNutrients = "Omega-3 DHA, Vitamin D, Protein", CaloriesPerServing = 240, ServingSize = "100g fillet", Benefits = "Essential fatty acids for cognitive growth and bone health.", AllergenInfo = "Fish" },
                new FoodItem { Id = NextFoodId(), Name = "Ragi (Finger Millet) Porridge", Category = "Whole Grains", DietType = "Vegetarian", AgeGroup = "1-3 Years", KeyNutrients = "Calcium, Iron, Complex Carbs", CaloriesPerServing = 180, ServingSize = "1 bowl (160g)", Benefits = "Rich natural calcium source for growing bones.", AllergenInfo = "Optional Milk" },
                new FoodItem { Id = NextFoodId(), Name = "Soaked Almonds & Walnuts", Category = "Healthy Fats", DietType = "Vegetarian", AgeGroup = "9-18 Years", KeyNutrients = "Vitamin E, Omega-3, Magnesium", CaloriesPerServing = 160, ServingSize = "25g handful", Benefits = "Brain-healthy fats and steady energy for school children.", AllergenInfo = "Tree Nuts" },
                new FoodItem { Id = NextFoodId(), Name = "Banana & Oats Smoothie", Category = "Fruits & Vegetables", DietType = "Vegetarian", AgeGroup = "All", KeyNutrients = "Potassium, Soluble Fiber, B6", CaloriesPerServing = 195, ServingSize = "1 tall glass (250ml)", Benefits = "Quick wholesome breakfast or post-play recovery drink.", AllergenInfo = "Dairy (if milk used)" }
            });

            MealPlans.AddRange(new[]
            {
                new MealPlan { Id = NextMealId(), Title = "Ragi Banana Mash & Warm Milk", MealType = "Breakfast", AgeGroup = "1-3 Years", DietType = "Vegetarian", FoodItemsDescription = "2 tbsp roasted ragi porridge cooked with mashed ripe banana + 100ml warm milk.", NutritionalHighlights = "High Calcium, Natural Sweetness, Iron", AllergenTags = "Dairy", PrepTips = "Serve lukewarm; skip added sugar.", EstimatedCalories = 240 },
                new MealPlan { Id = NextMealId(), Title = "Oats Vegetable Chilla & Curd", MealType = "Breakfast", AgeGroup = "4-8 Years", DietType = "Vegetarian", FoodItemsDescription = "2 savory oat-besan pancakes loaded with grated carrots and spinach + 1 small bowl fresh curd.", NutritionalHighlights = "Protein, Fiber, Probiotics", AllergenTags = "Dairy", PrepTips = "Cook on low flame with 1 tsp ghee.", EstimatedCalories = 320 },
                new MealPlan { Id = NextMealId(), Title = "Scrambled Egg Muffin & Apple Slices", MealType = "Breakfast", AgeGroup = "4-8 Years", DietType = "Non-Vegetarian", FoodItemsDescription = "2 soft scrambled eggs on toasted whole wheat English muffin + sliced apple.", NutritionalHighlights = "Choline, Lean Protein, Fiber", AllergenTags = "Egg, Gluten", PrepTips = "Add finely chopped bell peppers for color.", EstimatedCalories = 350 },
                new MealPlan { Id = NextMealId(), Title = "Dal Tadka, Jeera Rice & Cucumber Salad", MealType = "Lunch", AgeGroup = "1-3 Years", DietType = "Vegetarian", FoodItemsDescription = "Soft yellow moong-masoor dal with mild cumin tempering, steamed rice, and finely diced cucumber.", NutritionalHighlights = "Complete Plant Protein, Hydration", AllergenTags = "None", PrepTips = "Mash lightly for younger toddlers.", EstimatedCalories = 310 },
                new MealPlan { Id = NextMealId(), Title = "Paneer Veg Wrap & Sweet Corn Soup", MealType = "Lunch", AgeGroup = "9-18 Years", DietType = "Vegetarian", FoodItemsDescription = "Whole wheat chapati wrap with grilled paneer cubes, capsicum, mint chutney + 1 cup sweet corn soup.", NutritionalHighlights = "High Protein, Calcium, Complex Carbs", AllergenTags = "Dairy, Gluten", PrepTips = "Use homemade paneer for softer texture.", EstimatedCalories = 480 },
                new MealPlan { Id = NextMealId(), Title = "Herb Chicken Bowl & Brown Rice", MealType = "Lunch", AgeGroup = "9-18 Years", DietType = "Non-Vegetarian", FoodItemsDescription = "Grilled herb chicken breast strips, steamed brown rice, roasted broccoli and carrots.", NutritionalHighlights = "High Lean Protein, B-Vitamins, Fiber", AllergenTags = "None", PrepTips = "Marinate with lemon and olive oil.", EstimatedCalories = 510 },
                new MealPlan { Id = NextMealId(), Title = "Soft Vegetable Pulao & Beetroot Raita", MealType = "Dinner", AgeGroup = "4-8 Years", DietType = "Vegetarian", FoodItemsDescription = "Mildly spiced vegetable pulao with peas and beans paired with pink beetroot yogurt raita.", NutritionalHighlights = "Antioxidants, Probiotics, Energy", AllergenTags = "Dairy", PrepTips = "Light on spices for easy digestion before sleep.", EstimatedCalories = 360 },
                new MealPlan { Id = NextMealId(), Title = "Baked Fish Fingers & Mashed Sweet Potato", MealType = "Dinner", AgeGroup = "4-8 Years", DietType = "Non-Vegetarian", FoodItemsDescription = "Oven-baked white fish strips with oat crust, creamy mashed sweet potato, and steamed peas.", NutritionalHighlights = "Omega-3, Beta-Carotene, Protein", AllergenTags = "Fish", PrepTips = "Ensure all fish bones are removed.", EstimatedCalories = 380 },
                new MealPlan { Id = NextMealId(), Title = "Roasted Makhana & Fruit Skewers", MealType = "Healthy Snack", AgeGroup = "All", DietType = "Vegetarian", FoodItemsDescription = "1 cup crisp ghee-roasted fox nuts (makhana) + colorful watermelon and papaya cubes.", NutritionalHighlights = "Low Calorie, Antioxidants, Crunch", AllergenTags = "None", PrepTips = "Great evening swap for potato chips.", EstimatedCalories = 160 },
                new MealPlan { Id = NextMealId(), Title = "Boiled Egg Chaat & Pomegranate", MealType = "Healthy Snack", AgeGroup = "9-18 Years", DietType = "Non-Vegetarian", FoodItemsDescription = "1 sliced boiled egg with lemon, pinch of black salt, cucumber, and fresh pomegranate arils.", NutritionalHighlights = "Protein, Iron, Vitamin C", AllergenTags = "Egg", PrepTips = "Serve fresh after school sports.", EstimatedCalories = 185 }
            });

            NutritionRecommendations.AddRange(new[]
            {
                new NutritionRecommendation { Id = NextRecId(), Title = "Rainbow Plate Rule", AgeGroup = "All", FocusArea = "Fruits & Vegetables", RecommendationText = "Include at least 3 different natural colors of fruits and vegetables daily to cover essential vitamins A, C, and phytonutrients.", PriorityLevel = "Essential" },
                new NutritionRecommendation { Id = NextRecId(), Title = "Toddler Hydration Habit", AgeGroup = "1-3 Years", FocusArea = "Hydration", RecommendationText = "Offer small sips of plain water regularly between meals rather than fruit juices to protect appetite and dental health.", PriorityLevel = "Essential" },
                new NutritionRecommendation { Id = NextRecId(), Title = "Bone Building Calcium & Sunlight", AgeGroup = "4-8 Years", FocusArea = "Dairy & Bones", RecommendationText = "Pair 2 daily servings of dairy or calcium-fortified foods with 15–20 minutes of morning outdoor play for Vitamin D synthesis.", PriorityLevel = "Recommended" },
                new NutritionRecommendation { Id = NextRecId(), Title = "Adolescent Growth Spurt Protein", AgeGroup = "9-18 Years", FocusArea = "Protein", RecommendationText = "Pre-teens and teens undergo rapid muscle and bone growth; ensure every main meal includes a clear protein anchor.", PriorityLevel = "Essential" }
            });

            var child1 = new Child
            {
                Id = NextChildId(),
                ParentId = parent.Id,
                Parent = parent,
                FullName = "Aarav Verma",
                DateOfBirth = DateTime.Today.AddYears(-5).AddMonths(-3),
                Gender = "Male",
                HeightCm = 111.5,
                WeightKg = 19.2,
                KnownAllergies = "Peanuts",
                DietaryPreference = "Vegetarian"
            };

            var child2 = new Child
            {
                Id = NextChildId(),
                ParentId = parent.Id,
                Parent = parent,
                FullName = "Meera Verma",
                DateOfBirth = DateTime.Today.AddYears(-2).AddMonths(-6),
                Gender = "Female",
                HeightCm = 91.0,
                WeightKg = 13.1,
                KnownAllergies = "None",
                DietaryPreference = "Both"
            };

            Children.AddRange(new[] { child1, child2 });

            var sampleMeasurements = new[]
            {
                (Child: child1, Date: DateTime.Today.AddMonths(-9), H: 106.2, W: 17.5, Note: "Annual pediatric checkup"),
                (Child: child1, Date: DateTime.Today.AddMonths(-6), H: 108.0, W: 18.1, Note: "Steady appetite"),
                (Child: child1, Date: DateTime.Today.AddMonths(-3), H: 109.8, W: 18.7, Note: "Started swimming class"),
                (Child: child1, Date: DateTime.Today,              H: 111.5, W: 19.2, Note: "Latest home measurement"),
                (Child: child2, Date: DateTime.Today.AddMonths(-6), H: 86.5,  W: 11.9, Note: "2-year milestone check"),
                (Child: child2, Date: DateTime.Today.AddMonths(-3), H: 88.8,  W: 12.5, Note: "Healthy growth pace"),
                (Child: child2, Date: DateTime.Today,              H: 91.0,  W: 13.1, Note: "Latest home measurement")
            };

            foreach (var m in sampleMeasurements)
            {
                var eval = whoService.Evaluate(m.Child, m.H, m.W, m.Date);
                GrowthRecords.Add(new GrowthRecord
                {
                    Id = NextGrowthId(),
                    ChildId = m.Child.Id,
                    Child = m.Child,
                    RecordedDate = m.Date,
                    HeightCm = m.H,
                    WeightKg = m.W,
                    Bmi = eval.Bmi,
                    WhoHeightStatus = eval.WhoHeightStatus,
                    WhoWeightStatus = eval.WhoWeightStatus,
                    BmiCategory = eval.BmiCategory,
                    Notes = m.Note
                });
            }

            var n1 = new NutritionRecord
            {
                Id = NextNutritionId(),
                ChildId = child1.Id,
                Child = child1,
                AssessmentDate = DateTime.Today.AddDays(-5),
                MealsPerDay = 4,
                FruitServings = 2,
                VegetableServings = 2,
                FruitVegServings = 4,
                ProteinServings = 2,
                DairyServings = 2,
                WaterGlasses = 6,
                BreakfastNotes = "Oats vegetable chilla & warm milk",
                LunchNotes = "Moong dal, jeera rice & cucumber salad",
                DinnerNotes = "Soft vegetable pulao & beetroot raita",
                JunkFoodFrequency = "1-2 times/week",
                AppetiteLevel = "Good",
                AllergiesNoted = "Peanuts"
            };
            var (s1, g1) = nutritionAdvisor.EvaluateNutrition(n1, child1);
            n1.NutritionScore = s1;
            n1.GuidanceSummary = g1;

            var n2 = new NutritionRecord
            {
                Id = NextNutritionId(),
                ChildId = child2.Id,
                Child = child2,
                AssessmentDate = DateTime.Today.AddDays(-2),
                MealsPerDay = 4,
                FruitServings = 2,
                VegetableServings = 1,
                FruitVegServings = 3,
                ProteinServings = 2,
                DairyServings = 2,
                WaterGlasses = 4,
                BreakfastNotes = "Ragi banana mash",
                LunchNotes = "Khichdi with soft carrots",
                DinnerNotes = "Mashed sweet potato & curd",
                JunkFoodFrequency = "Rarely",
                AppetiteLevel = "Good",
                AllergiesNoted = "None"
            };
            var (s2, g2) = nutritionAdvisor.EvaluateNutrition(n2, child2);
            n2.NutritionScore = s2;
            n2.GuidanceSummary = g2;

            NutritionRecords.AddRange(new[] { n1, n2 });
        }
    }
}
