using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;

namespace VetClinicSystem.Models
{
    public class Consultation
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string ConsultationId { get; set; }

        public string UserId { get; set; }

        public string PetId { get; set; }

        public DateTime ConsultationDate { get; set; }

        public string ReasonForVisit { get; set; }

        public string Diagnosis { get; set; }

        public string OwnerName { get; set; }

        public string PetName { get; set; }

        public string Veterinarian { get; set; }
        
        public decimal Price { get; set; }

        public bool IsPaid { get; set; }

    }
}