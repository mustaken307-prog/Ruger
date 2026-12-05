using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RC.Models;
using RC.Services;
using RC.ViewModels;
using System.Security.Claims;

namespace RC.Controllers
{
    [Authorize(Roles = "Company")] // تم التقييد بحسابات الشركات فقط
    public class SubController : Controller
    {
        private readonly DbS _db;
        private readonly ImgS _img;

        public SubController(DbS db, ImgS img)
        {
            _db = db;
            _img = img;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return RedirectToAction("Login", "Acc");

            var cars = await _db.GetCarsByOwner(userId);
            var user = await _db.GetUserById(userId);

            ViewBag.Quota = user?.CarQuota ?? 4;

            if (user != null && user.WarningDeadline.HasValue && user.WarningDeadline > DateTime.UtcNow)
            {
                ViewBag.Warning = true;
                ViewBag.Deadline = user.WarningDeadline.Value.ToLocalTime().ToString("HH:mm");
            }
            return View(cars);
        }

        [HttpGet]
        public IActionResult Add() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(CarVM model)
        {
            if (!ModelState.IsValid) return View(model);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return RedirectToAction("Login", "Acc");

            string imgUrl = "";

            if (model.ImageFile != null)
            {
                var uploadedUrl = await _img.Upload(model.ImageFile);
                if (!string.IsNullOrEmpty(uploadedUrl))
                {
                    imgUrl = uploadedUrl;
                }
                else
                {
                    ModelState.AddModelError("ImageFile", "فشل رفع الصورة. يرجى المحاولة لاحقاً.");
                    return View(model);
                }
            }
            else
            {
                ModelState.AddModelError("ImageFile", "يرجى اختيار صورة للسيارة.");
                return View(model);
            }

            try
            {
                var car = new Car
                {
                    OwnerId = userId,
                    Brand = model.Brand,
                    ModelName = model.ModelName,
                    Description = model.Description,
                    Price = model.Price,
                    Location = model.Location,
                    ImageUrl = imgUrl
                };

                await _db.AddCar(car);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var car = await _db.GetCar(id);
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (car != null && car.OwnerId == userId)
            {
                await _db.DelCar(id);
            }
            return RedirectToAction("Index");
        }
    }
}