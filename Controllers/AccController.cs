using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using RC.Models;
using RC.Services;
using RC.ViewModels;
using System.Security.Claims;
using System.Linq; // ضروري لعمل SelectMany

namespace RC.Controllers
{
    public class AccController : Controller
    {
        private readonly DbS _db;
        private readonly EmailS _email;
        private readonly PwdS _pwd;

        public AccController(DbS db, EmailS email, PwdS pwd)
        {
            _db = db;
            _email = email;
            _pwd = pwd;
        }

        // ==========================================
        // 1) تسجيل الدخول (Login)
        // ==========================================
        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity!.IsAuthenticated)
            {
                return RedirectUserBasedOnRole(User.FindFirstValue(ClaimTypes.Role)!);
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LogVM model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _db.GetUser(model.Email);
            
            if (user == null || !_pwd.Verify(model.Password, user.PasswordHash))
            {
                ModelState.AddModelError("", "البريد الإلكتروني أو كلمة المرور غير صحيحة.");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            if (!string.IsNullOrEmpty(user.CompanyId))
            {
                claims.Add(new Claim("CompanyId", user.CompanyId));
            }

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties { IsPersistent = model.RememberMe };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            return RedirectUserBasedOnRole(user.Role);
        }

        // ==========================================
        // 2) إنشاء حساب جديد (Register - خطوات متعددة)
        // ==========================================
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // الخطوة الأولى: إرسال كود التحقق للإيميل
        [HttpPost]
        public async Task<IActionResult> SendCode(string email, string phone)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(phone))
                return Json(new { success = false, msg = "الرجاء إدخال البريد ورقم الهاتف." });

            var existingUser = await _db.GetUser(email);
            if (existingUser != null)
                return Json(new { success = false, msg = "هذا البريد الإلكتروني مسجل بالفعل." });

            try
            {
                var code = new Random().Next(100000, 999999).ToString();
                
                HttpContext.Session.SetString("RegCode", code);
                HttpContext.Session.SetString("RegEmail", email);
                HttpContext.Session.SetString("RegPhone", phone);

                await _email.SendVerificationCode(email, code);
                
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, msg = $"فشل إرسال الإيميل: {ex.Message}" });
            }
        }

        // الخطوة الثانية: التحقق من الكود وتوليد رقم الشركة
        [HttpPost]
        public IActionResult VerifyCode(string inputCode)
        {
            var sessionCode = HttpContext.Session.GetString("RegCode");
            var phone = HttpContext.Session.GetString("RegPhone");

            if (sessionCode == null || phone == null)
                return Json(new { success = false, msg = "انتهت الجلسة، أعد المحاولة." });

            if (inputCode == sessionCode)
            {
                // توليد الرقم التسلسلي (3 أرقام) وإضافته لرقم الهاتف (10 أرقام) ليصبح 13 رقم
                var serial = new Random().Next(100, 999).ToString();
                var companyId = $"{phone}{serial}"; 
                
                return Json(new { success = true, companyId = companyId });
            }
            
            return Json(new { success = false });
        }

        // الخطوة الثالثة: حفظ الحساب في قاعدة البيانات
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegVM model, string CompanyId)
        {
            // 🚨 هذا الكود الجديد لطباعة أي خطأ في الـ Logs
            foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
            {
                Console.WriteLine($"VALIDATION ERROR: {error.ErrorMessage}");
            }

            if (!ModelState.IsValid) return View(model);

            try
            {
                var isCommercial = model.AccountType == "Commercial";

                var user = new AppUser
                {
                    FullName = model.FullName!,
                    Email = model.Email!,
                    PhoneNumber = model.PhoneNumber!,
                    PasswordHash = _pwd.Hash(model.Password!),
                    Role = isCommercial ? "Company" : "Personal",
                    CompanyId = isCommercial ? CompanyId : null,
                    CarQuota = isCommercial ? 4 : 0,
                    IsEmailVerified = true
                };

                await _db.AddUser(user);
                
                TempData["SuccessMessage"] = "تم إنشاء الحساب بنجاح! يمكنك تسجيل الدخول الآن.";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"حدث خطأ أثناء الحفظ: {ex.Message}");
                return View(model);
            }
        }

        // ==========================================
        // 3) تسجيل الخروج (Logout)
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Hom");
        }

        // ==========================================
        // 4) صفحة رفض الوصول
        // ==========================================
        [HttpGet]
        public IActionResult Denied()
        {
            return View();
        }

        // ==========================================
        // 5) جلب رسائل الأدمن (للإشعارات المنبثقة)
        // ==========================================
        [HttpGet]
        public async Task<IActionResult> GetMessage()
        {
            if (!User.Identity!.IsAuthenticated) return Json(new { hasMsg = false });
            
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Json(new { hasMsg = false });

            var user = await _db.GetUserById(userId);
            
            if (user != null && !string.IsNullOrEmpty(user.AdminMessage) && user.MessageExpiry > DateTime.UtcNow)
            {
                return Json(new { hasMsg = true, msg = user.AdminMessage });
            }
            return Json(new { hasMsg = false });
        }

        // ==========================================
        // دالة مساعدة للتوجيه حسب الصلاحية
        // ==========================================
        private IActionResult RedirectUserBasedOnRole(string role)
        {
            return role switch
            {
                "Admin" => RedirectToAction("Index", "Adm"),
                "Company" => RedirectToAction("Index", "Sub"),
                _ => RedirectToAction("Index", "Hom") // Personal
            };
        }
    }
}
