using MongoDB.Driver;
using VetClinicSystem.Database;
using VetClinicSystem.Models;
using System.Collections.Generic;

namespace VetClinicSystem.Services
{
    public class MedicalHistoryService
    {
        private readonly IMongoCollection<MedicalHistory>
            _medicalHistories;

        public MedicalHistoryService()
        {
            MongoDBContext context =
                new MongoDBContext();

            _medicalHistories =
                context.MedicalHistories;
        }

        public void AddMedicalHistory(
        MedicalHistory history)
        {
            _medicalHistories.InsertOne(history);
        }

        public List<MedicalHistory>
            GetMedicalHistories()
        {
            return _medicalHistories
                .Find(_ => true)
                .ToList();
        }
    }
}