using Microsoft.AspNetCore.Mvc;
using RC.Models;
using RC.Services;
using System.Security.Claims;

namespace RC.Controllers
{
    public class HomController : Controller
    {
        private readonly DbS _db;
        public HomController(DbS db) { _db = db; }

        public async Task<IActionResult> Index() => View(await _db.GetAllCars());

        [HttpPost]
        public async Task<IActionResult> Buy(string carId, string name, string phone, string address, string payment)
        {
            if (!User.Identity!.IsAuthenticated) return Json(new { success = false, msg = "يجب تسجيل الدخول أولاً" });

            var car = await _db.GetCar(carId);
            if (car == null) return Json(new { success = false, msg = "السيارة غير موجودة" });

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Json(new { success = false, msg = "خطأ في جلسة المستخدم" });

            var user = await _db.GetUserById(userId);
            if (user == null) return Json(new { success = false, msg = "المستخدم غير موجود" });

            // توليد رقم الفاتورة: 15 رقم
            var now = DateTime.Now;

            // استخراج الرقم التسلسلي بأمان (إذا كان شخصي نضع 000)
            string serial = "000";
            if (!string.IsNullOrEmpty(user.CompanyId) && user.CompanyId.Length >= 13)
            {
                serial = user.CompanyId.Substring(10, 3);
            }

            var invNum = $"{now:yy}{now:MM}{now:dd}{serial}{now:HH}{now:mm}{now:ss}";

            var invoice = new Invoice
            {
                InvoiceNumber = invNum,
                CarId = car.Id,
                CarName = $"{car.Brand} {car.ModelName}",
                BuyerId = user.Id,
                BuyerName = name,
                BuyerPhone = phone,
                Address = address,
                PaymentMethod = payment,
                SellerCompanyId = car.OwnerId, // في حال أردت ربطها بالبائع
                SellerId = car.OwnerId
            };

            await _db.AddInvoice(invoice);
            await _db.DelCar(car.Id); // حذف السيارة فوراً بعد الشراء

            return Json(new { success = true, invoice = invoice });
        }
    }
}