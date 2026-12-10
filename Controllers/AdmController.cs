
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RC.Models;
using RC.Services;
using MongoDB.Driver; // ضروري لعملية ToListAsync

namespace RC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdmController : Controller
    {
        private readonly DbS _db;
        public AdmController(DbS db) { _db = db; }

        // 1) لوحة التحكم الرئيسية (عرض الشركات والإحصائيات)
        public async Task<IActionResult> Index()
        {
            var companies = await _db.GetAllCompanies();
            var allCars = await _db.GetAllCars();
            var visitorsCount = await _db.GetVisitorsCount();
            var recentInvoices = await _db.GetRecentInvoices();

            ViewBag.CompaniesCount = companies.Count;
            ViewBag.CarsCount = allCars.Count;
            ViewBag.VisitorsCount = visitorsCount;
            ViewBag.RecentInvoices = recentInvoices;

            return View(companies);
        }

        // 2) صفحة تفاصيل الشركة (المعروضات والمراسلة)
        [HttpGet]
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var company = await _db.GetUserById(id);
            if (company == null || company.Role != "Company") return NotFound();

            var cars = await _db.GetCarsByOwner(id);
            ViewBag.Cars = cars;
            
            // تحديد المسار الكامل والصريح لمنع خطأ عدم العثور على الصفحة
            return View("~/Views/Adm/Details.cshtml", company); 
        }

        // 3) تحديث بيانات الشركة (التحذير فقط عند تقليص المساحة)
        [HttpPost]
        public async Task<IActionResult> UpdateCompany(string id, string phone, int quota)
        {
            var user = await _db.GetUserById(id);
            if (user != null)
            {
                user.PhoneNumber = phone;
                
                // التحذير يعمل فقط إذا كانت المساحة الجديدة أقل من القديمة
                if (quota < user.CarQuota) 
                {
                    user.WarningDeadline = DateTime.UtcNow.AddHours(2);
                }
                else if (quota >= user.CarQuota)
                {
                    user.WarningDeadline = null; // إزالة التحذير إذا زادت المساحة
                }

                user.CarQuota = quota;
                await _db.UpdateUser(user);
            }
            return RedirectToAction("Details", new { id = id });
        }

        // 4) إرسال رسالة للشركة
        [HttpPost]
        public async Task<IActionResult> SendMessage(string id, string message)
        {
            var user = await _db.GetUserById(id);
            if (user != null && !string.IsNullOrEmpty(message))
            {
                user.AdminMessage = message;
                user.MessageExpiry = DateTime.UtcNow.AddHours(48); // الرسالة تظهر لمدة 48 ساعة
                await _db.UpdateUser(user);
            }
            return RedirectToAction("Details", new { id = id });
        }

        // 5) حفظ تعديلات السيارة من لوحة الأدمن
        [HttpPost]
        public async Task<IActionResult> UpdateCar(string id, string brand, string modelName, decimal price, string description, string companyId)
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
            return RedirectToAction("Details", new { id = companyId });
        }
        
        // 6) حذف سيارة من لوحة الأدمن
        [HttpPost]
        public async Task<IActionResult> DeleteCar(string id, string companyId)
        {
            await _db.DelCar(id);
            return RedirectToAction("Details", new { id = companyId });
        }

        // 7) صفحة الأرشيف (جميع الفواتير)
        [HttpGet]
        public async Task<IActionResult> Archive()
        {
            var invoices = await _db.GetAllInvoices();
            return View(invoices);
        }

        // 8) البحث عن فاتورة برقمها
        [HttpGet]
        public async Task<IActionResult> SearchInvoice(string number)
        {
            var inv = await _db.GetInvoice(number);
            if (inv == null) return Json(new { success = false });
            return Json(new { success = true, data = inv });
        }
    }
}
