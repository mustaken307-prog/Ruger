using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RC.Models;
using RC.Services;

namespace RC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdmController : Controller
    {
        private readonly DbS _db;
        public AdmController(DbS db) { _db = db; }

        public async Task<IActionResult> Index()
        {
            var users = await _db.GetAllSubs();
            var allCars = await _db.GetAllCars();
            ViewBag.AllCars = allCars;
            return View(users);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateUser(string id, string phone, int quota, string accountType, string? companyId)
        {
            var user = await _db.GetUserById(id);
            if (user != null)
            {
                user.PhoneNumber = phone;
                user.AccountType = accountType;
                user.CompanyId = companyId;

                // تطبيق نظام التحذير
                var userCars = await _db.GetCarsByOwner(id);
                if (quota < userCars.Count)
                {
                    user.CarQuota = quota;
                    // إعطاء مهلة ساعتين من الآن
                    user.WarningDeadline = DateTime.UtcNow.AddHours(2);
                }
                else
                {
                    user.CarQuota = quota;
                    user.WarningDeadline = null; // إزالة التحذير إذا كان العدد مناسباً
                }

                await _db.UpdateUser(user);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCar(string id, string brand, string modelName, decimal price, string description)
        {
            var car = await _db.GetCar(id);
            if (car != null)
            {
                car.Brand = brand;
                car.ModelName = modelName;
                car.Price = price;
                car.Description = description;
                await _db.UpdateCar(car);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser(string id)
        {
            await _db.DelUser(id);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteCar(string id)
        {
            await _db.DelCar(id);
            return RedirectToAction("Index");
        }
    }
}