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

        // 2) دالة حفظ المساحة مباشرة (بدلاً من صفحة التفاصيل)
        [HttpPost]
        public async Task<IActionResult> UpdateQuota(string id, int quota)
        {
            var user = await _db.GetUserById(id);
            if (user != null)
            {
                // إذا تم تقليص المساحة، نفعّل التحذير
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
                TempData["SuccessMessage"] = "تم تحديث مساحة الشركة بنجاح!";
            }
            return RedirectToAction("Index");
        }

        // 3) صفحة الأرشيف (جميع الفواتير)
        [HttpGet]
        public async Task<IActionResult> Archive()
        {
            var invoices = await _db.GetAllInvoices();
            return View(invoices);
        }

        // 4) البحث عن فاتورة برقمها
        [HttpGet]
        public async Task<IActionResult> SearchInvoice(string number)
        {
            var inv = await _db.GetInvoice(number);
            if (inv == null) return Json(new { success = false });
            return Json(new { success = true, data = inv });
        }
    }
}
