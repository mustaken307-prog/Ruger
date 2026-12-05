using MongoDB.Driver;
using RC.Models;

namespace RC.Services
{
    public class DbS
    {
        private readonly IMongoDatabase _db;
        public DbS(IConfiguration config)
        {
            var client = new MongoClient(config["MongoDB:ConnectionString"]);
            _db = client.GetDatabase(config["MongoDB:DatabaseName"]);
        }

        public IMongoCollection<AppUser> Users => _db.GetCollection<AppUser>("Users");
        public IMongoCollection<Car> Cars => _db.GetCollection<Car>("Cars");
        public IMongoCollection<Invoice> Invoices => _db.GetCollection<Invoice>("Invoices");

        public async Task<AppUser?> GetUser(string email) => await Users.Find(u => u.Email == email).FirstOrDefaultAsync();
        public async Task<AppUser?> GetUserById(string id) => await Users.Find(u => u.Id == id).FirstOrDefaultAsync();

        // جلب الشركات فقط
        public async Task<List<AppUser>> GetAllCompanies() => await Users.Find(u => u.Role == "Company").ToListAsync();

        // جلب عدد الزوار (الحسابات الشخصية)
        public async Task<long> GetVisitorsCount() => await Users.CountDocumentsAsync(u => u.Role == "Personal");

        public async Task AddUser(AppUser u) => await Users.InsertOneAsync(u);
        public async Task UpdateUser(AppUser user) => await Users.ReplaceOneAsync(u => u.Id == user.Id, user);
        public async Task DelUser(string id) => await Users.DeleteOneAsync(u => u.Id == id);

        public async Task<List<Car>> GetAllCars() => await Cars.Find(_ => true).ToListAsync();
        public async Task<List<Car>> GetCarsByOwner(string ownerId) => await Cars.Find(c => c.OwnerId == ownerId).ToListAsync();
        public async Task<Car?> GetCar(string id) => await Cars.Find(c => c.Id == id).FirstOrDefaultAsync();
        public async Task AddCar(Car c) => await Cars.InsertOneAsync(c);
        public async Task UpdateCar(Car car) => await Cars.ReplaceOneAsync(c => c.Id == car.Id, car);
        public async Task DelCar(string id) => await Cars.DeleteOneAsync(c => c.Id == id);

        public async Task AddInvoice(Invoice inv) => await Invoices.InsertOneAsync(inv);
        public async Task<Invoice?> GetInvoice(string number) => await Invoices.Find(i => i.InvoiceNumber == number).FirstOrDefaultAsync();

        // جلب أحدث 10 فواتير
        public async Task<List<Invoice>> GetRecentInvoices() => await Invoices.Find(_ => true).SortByDescending(i => i.CreatedAt).Limit(10).ToListAsync();
        public async Task<List<Invoice>> GetAllInvoices() => await Invoices.Find(_ => true).SortByDescending(i => i.CreatedAt).ToListAsync();
    }
}