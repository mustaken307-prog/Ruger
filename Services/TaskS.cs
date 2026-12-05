using MongoDB.Driver;
using RC.Models;
using RC.Services;

namespace RC.Services
{
    public class TaskS : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        public TaskS(IServiceProvider serviceProvider) { _serviceProvider = serviceProvider; }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<DbS>();
                    var users = await db.Users.Find(u => u.WarningDeadline != null && u.WarningDeadline < DateTime.UtcNow).ToListAsync();

                    foreach (var user in users)
                    {
                        var cars = await db.GetCarsByOwner(user.Id);
                        if (cars.Count > user.CarQuota)
                        {
                            // حذف عشوائي
                            var carsToDelete = cars.OrderBy(x => Guid.NewGuid()).Take(cars.Count - user.CarQuota).ToList();
                            foreach (var car in carsToDelete)
                            {
                                await db.DelCar(car.Id);
                            }
                        }
                        // إزالة التحذير
                        user.WarningDeadline = null;
                        await db.UpdateUser(user);
                    }
                }
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken); // يفحص كل 5 دقائق
            }
        }
    }
}