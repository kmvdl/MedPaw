using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using VetClinicSystem.Services;

namespace VetClinicSystem.Models
{
    [BsonIgnoreExtraElements]

    public class Appointment
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public ObjectId Id { get; set; }

        public string AppointmentId { get; set; }

        public string PetId { get; set; }

        public DateTime AppointmentDate { get; set; }

        public string Reason { get; set; }

        public string Status { get; set; }

        public string Time { get; set; }

        public string UserId { get; set; }
        public string OwnerName { get; set; }

        public string Veterinarian { get; set; }

       
        }
}