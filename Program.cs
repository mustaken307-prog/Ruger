using Microsoft.AspNetCore.Authentication.Cookies;
using RC.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. تجهيز الذاكرة الموزعة (مهم جداً لعمل الجلسات على Render)
builder.Services.AddDistributedMemoryCache();

// 2. إضافة خدمة الجلسات (Session) لحفظ كود التحقق
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // مدة بقاء الكود صالحاً
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// 3. إضافة خدمة MVC
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

// 4. تسجيل الخدمات (Dependency Injection)
builder.Services.AddSingleton<DbS>();
builder.Services.AddSingleton<ImgS>();
builder.Services.AddSingleton<PwdS>();
builder.Services.AddSingleton<EmailS>();
builder.Services.AddHostedService<TaskS>();

// 5. إعداد المصادقة (تسجيل الدخول)
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Acc/Login";
        options.AccessDeniedPath = "/Acc/Denied";
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
        options.Cookie.Name = "RC.Auth";
        options.Cookie.HttpOnly = true;
    });

var app = builder.Build();

// 6. إعداد البيئة (إظهار الأخطاء في وضع التطوير فقط)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// 🛑 هذا السطر هو الأهم: يجب أن يأتي بعد UseRouting وقبل UseAuthentication
app.UseSession(); 

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Hom}/{action=Index}/{id?}");

app.Run();
