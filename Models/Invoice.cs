using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace RC.Models
{
    public class Invoice
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

        public string InvoiceNumber { get; set; } = string.Empty; // 15 رقم
        public string CarId { get; set; } = string.Empty;
        public string CarName { get; set; } = string.Empty;
        public string BuyerId { get; set; } = string.Empty;
        public string BuyerName { get; set; } = string.Empty;
        public string BuyerPhone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;

        public string SellerCompanyId { get; set; } = string.Empty; // لربط الفاتورة بالشركة
        public string SellerId { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsArchived { get; set; } = false;
    }
}