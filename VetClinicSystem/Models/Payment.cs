using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using VetClinicSystem.Services;

namespace VetClinicSystem.Models
{
    [BsonIgnoreExtraElements]
    public class Payment
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public ObjectId Id { get; set; }

        public string PaymentId { get; set; }

        public string SaleId { get; set; }

        public decimal TotalAmount { get; set; }

        public string PaymentMethod { get; set; }

        public DateTime PaymentDate { get; set; }

        public string PetId { get; set; }

        public decimal AmountPaid { get; set; }

        public decimal Balance { get; set; }
        [BsonIgnore]
        public string PetName
        {
            get
            {
                PetService petService =
                    new PetService();

                Pet pet =
                    petService.GetPetByPetId(PetId);

                return pet != null
                    ? pet.Name
                    : "";
            }
        }

        [BsonIgnore]
        public string OwnerName
        {
            get
            {
                PetService petService =
                    new PetService();

                Pet pet =
                    petService.GetPetByPetId(PetId);

                return pet != null
                    ? pet.Owner
                    : "";
            }
        }
    }
}