using MongoDB.Driver;
using VetClinicSystem.Database;
using VetClinicSystem.Models;
using System.Collections.Generic;


namespace VetClinicSystem.Services
{
    public class PetService
    {
        private readonly IMongoCollection<Pet> _pets;

        public PetService()
        {
            MongoDBContext context =
                new MongoDBContext();

            _pets = context.Database
                .GetCollection<Pet>("Pets");
        }

        public void AddPet(Pet pet)
        {
            _pets.InsertOne(pet);
        }
        public Pet GetPetById(string petId)
        {
            return _pets.Find(p => p.PetId == petId).FirstOrDefault();
        }

        public List<Pet> GetAllPets()
        {
            if (UserSession.UserType == "Admin")
            {
                return _pets.Find(_ => true).ToList();
            }
            else
            {
                return _pets.Find(p => p.UserId == UserSession.UserId).ToList();
            }
        }

        public List<Pet> SearchPets(string keyword)
        {
            keyword = keyword.ToLower();

            return _pets.Find(p =>
                p.PetId.ToLower().Contains(keyword) ||
                p.Name.ToLower().Contains(keyword)
                //p.OwnerName.ToLower().Contains(keyword)
            ).ToList();
        }
        public void UpdatePet(Pet pet)
        {
            var existingPet =
                _pets.Find(x => x.PetId == pet.PetId)
                     .FirstOrDefault();

            if (existingPet == null)
                return;

            pet.Id = existingPet.Id; // keep MongoDB _id

            var filter =
                Builders<Pet>.Filter.Eq(
                    x => x.PetId,
                    pet.PetId);

            _pets.ReplaceOne(filter, pet);
        }

        public List<Pet> GetAllPetsByUserId(string userId)
        {
            return _pets.Find(p => p.UserId == userId).ToList();
        }

        public void DeletePet(string petId)
        {
            _pets.DeleteOne(
                x => x.PetId == petId);
        }
        public List<Pet> GetPetsByUserId(string userId)
        {
            return _pets
                .Find(p => p.UserId == userId)
                .ToList();
        }

        public Pet GetPetByPetId(string petId)
        {
            return _pets.Find(p => p.PetId == petId).FirstOrDefault();
        }
    }
}