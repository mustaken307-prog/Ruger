using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace RC.Models
{
    [BsonIgnoreExtraElements]
    public class AppUser
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        [BsonIgnore]
        public string? Password { get; set; }

        public string PasswordHash { get; set; } = string.Empty;

        public string Role { get; set; } = "Subscriber";

        public int CarQuota { get; set; } = 4;

        public string AccountType { get; set; } = "Personal";
        public string? CompanyId { get; set; }

        // 👇 الحقول التي كانت ناقصة وسببت الخطأ 👇
        public bool IsEmailVerified { get; set; } = false;
        public string? VerificationCode { get; set; }
        public string? AdminMessage { get; set; }
        public DateTime? MessageExpiry { get; set; }

        // حقل موعد الحذف النهائي للتحذير
        public DateTime? WarningDeadline { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;
    }
}