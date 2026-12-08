using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace VetClinicSystem.Models
{
    [BsonIgnoreExtraElements]
    public class Sale
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string SaleId { get; set; }

        public string ServiceId { get; set; }

        public string ServiceType { get; set; }

        public string PetName { get; set; }

        public string OwnerName { get; set; }

        [BsonElement("TotalAmount")]
        public decimal Amount { get; set; }

        public DateTime SaleDate { get; set; }

        public string Status { get; set; }
    }
}