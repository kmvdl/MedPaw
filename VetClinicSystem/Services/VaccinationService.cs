using MongoDB.Driver;
using System.Collections.Generic;
using VetClinicSystem.Database;
using VetClinicSystem.Models;

namespace VetClinicSystem.Services
{
    public class VaccinationService
    {
        private readonly IMongoCollection<Vaccination> _vaccinations;

        public VaccinationService()
        {
            MongoDBContext context = new MongoDBContext();
            _vaccinations = context.Vaccinations;
        }

        public void AddVaccination(Vaccination vaccination)
        {
            _vaccinations.InsertOne(vaccination);
        }
        public List<Vaccination> GetAllVaccinations()
        {
            return _vaccinations.Find(_ => true).ToList();
        }
        public void MarkPaid(string petId)
        {
            var vaccinations =
                _vaccinations
                .Find(x =>
                    x.PetId == petId &&
                    x.IsPaid == false)
                .ToList();

            foreach (var vaccination in vaccinations)
            {
                vaccination.IsPaid = true;

                _vaccinations.ReplaceOne(
                    x => x.Id == vaccination.Id,
                    vaccination);
            }
        }
    }
}