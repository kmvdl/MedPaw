using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace VetClinicSystem.Models
{
    public class Inventory
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string InventoryId { get; set; }

        public string ItemName { get; set; }

        public string Category { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public string Status { get; set; }


    }
}