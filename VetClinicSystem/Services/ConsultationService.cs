using MongoDB.Driver;
using System.Collections.Generic;
using VetClinicSystem.Database;
using VetClinicSystem.Models;

namespace VetClinicSystem.Services
{
    public class ConsultationService
    {
        private readonly IMongoCollection<Consultation> _consultations;

        public ConsultationService()
        {
            MongoDBContext context = new MongoDBContext();

            _consultations = context.Consultations;
        }

        public void AddConsultation(Consultation consultation)
        {
            _consultations.InsertOne(consultation);
        }
        public List<Consultation> GetAllConsultations()
        {
            return _consultations.Find(_ => true).ToList();
        }
        public void MarkPaid(string petId)
        {
            var consultations =
                _consultations
                .Find(x =>
                    x.PetId == petId &&
                    x.IsPaid == false)
                .ToList();

            foreach (var consultation in consultations)
            {
                consultation.IsPaid = true;

                _consultations.ReplaceOne(
                    x => x.Id == consultation.Id,
                    consultation);
            }
        }
    }
}