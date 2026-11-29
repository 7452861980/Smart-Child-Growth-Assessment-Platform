using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartChildGrowth.Data;
using SmartChildGrowth.Models;
using SmartChildGrowth.Services;

namespace SmartChildGrowth.Controllers
{
    [Authorize]
    public class ChildrenController : Controller
    {
        private readonly InMemoryDataStore _store;
        private readonly WhoGrowthService _whoService;

        public ChildrenController(InMemoryDataStore store, WhoGrowthService whoService)
        {
            _store = store;
            _whoService = whoService;
        }

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        public IActionResult Index()
        {
            var children = _store.Children
                .Where(c => c.ParentId == CurrentUserId)
                .OrderByDescending(c => c.CreatedAt)
                .ToList();

            return View(children);
        }

        public IActionResult Details(int id)
        {
            var child = _store.Children
                .FirstOrDefault(c => c.Id == id && c.ParentId == CurrentUserId);

            if (child == null) return NotFound();

            child.Parent ??= _store.Users.FirstOrDefault(u => u.Id == child.ParentId);
            child.GrowthRecords = _store.GrowthRecords
                .Where(g => g.ChildId == child.Id)
                .OrderByDescending(g => g.RecordedDate)
                .ToList();

            child.NutritionRecords = _store.NutritionRecords
                .Where(n => n.ChildId == child.Id)
                .OrderByDescending(n => n.AssessmentDate)
                .ToList();

            return View(child);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Child { DateOfBirth = DateTime.Today.AddYears(-4) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Child model)
        {
            model.ParentId = CurrentUserId;
            ModelState.Remove(nameof(Child.ParentId));

            if (!ModelState.IsValid)
                return View(model);

            model.Id = _store.NextChildId();
            model.Parent = _store.Users.FirstOrDefault(u => u.Id == CurrentUserId);
            model.CreatedAt = DateTime.UtcNow;
            _store.Children.Add(model);

            var eval = _whoService.Evaluate(model, model.HeightCm, model.WeightKg, DateTime.Today);
            _store.GrowthRecords.Add(new GrowthRecord
            {
                Id = _store.NextGrowthId(),
                ChildId = model.Id,
                Child = model,
                RecordedDate = DateTime.Today,
                HeightCm = model.HeightCm,
                WeightKg = model.WeightKg,
                Bmi = eval.Bmi,
                WhoHeightStatus = eval.WhoHeightStatus,
                WhoWeightStatus = eval.WhoWeightStatus,
                BmiCategory = eval.BmiCategory,
                Notes = "Initial profile baseline measurement"
            });

            TempData["Success"] = $"Profile created for {model.FullName} with baseline growth assessment!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var child = _store.Children.FirstOrDefault(c => c.Id == id && c.ParentId == CurrentUserId);
            if (child == null) return NotFound();
            return View(child);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Child model)
        {
            if (id != model.Id) return BadRequest();

            var existing = _store.Children.FirstOrDefault(c => c.Id == id && c.ParentId == CurrentUserId);
            if (existing == null) return NotFound();

            ModelState.Remove(nameof(Child.ParentId));
            if (!ModelState.IsValid)
                return View(model);

            existing.FullName = model.FullName;
            existing.DateOfBirth = model.DateOfBirth;
            existing.Gender = model.Gender;
            existing.HeightCm = model.HeightCm;
            existing.WeightKg = model.WeightKg;
            existing.KnownAllergies = model.KnownAllergies;
            existing.DietaryPreference = model.DietaryPreference;

            TempData["Success"] = $"{existing.FullName}'s profile has been updated.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var child = _store.Children.FirstOrDefault(c => c.Id == id && c.ParentId == CurrentUserId);
            if (child == null) return NotFound();
            return View(child);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var child = _store.Children.FirstOrDefault(c => c.Id == id && c.ParentId == CurrentUserId);
            if (child == null) return NotFound();

            _store.GrowthRecords.RemoveAll(g => g.ChildId == child.Id);
            _store.NutritionRecords.RemoveAll(n => n.ChildId == child.Id);
            _store.Children.Remove(child);

            TempData["Success"] = $"Child profile '{child.FullName}' and its history were deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}
