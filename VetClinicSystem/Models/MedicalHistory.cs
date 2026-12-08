using MongoDB.Bson;
using System;
using MongoDB.Bson.Serialization.Attributes;


namespace VetClinicSystem.Models
{
    [BsonIgnoreExtraElements]
    public class MedicalHistory
    {
        public ObjectId Id { get; set; }

        public string PetId { get; set; }

        public string Type { get; set; }

        public DateTime Date { get; set; }

        public string Reason { get; set; }
    }
}