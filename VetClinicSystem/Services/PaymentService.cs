using MongoDB.Driver;
using VetClinicSystem.Database;
using VetClinicSystem.Models;
using System.Collections.Generic;

namespace VetClinicSystem.Services
{
    public class PaymentService
    {
        private readonly IMongoCollection<Payment> _payments;

        public PaymentService()
        {
            MongoDBContext context = new MongoDBContext();
            _payments = context.Payments;
        }

        // ADD
        public void AddPayment(Payment payment)
        {
            _payments.InsertOne(payment);
        }

        // GET ALL
        public List<Payment> GetPayments()
        {
            return _payments.Find(_ => true).ToList();
        }

        // UPDATE
        public void UpdatePayment(Payment payment)
        {
            var update = Builders<Payment>.Update
                .Set(x => x.TotalAmount, payment.TotalAmount)
                .Set(x => x.PaymentMethod, payment.PaymentMethod)
                .Set(x => x.PaymentDate, payment.PaymentDate);

            _payments.UpdateOne(
                x => x.PaymentId == payment.PaymentId,
                update);
        }

        // DELETE
        public void DeletePayment(string paymentId)
        {
            _payments.DeleteOne(
                x => x.PaymentId == paymentId);
        }
    }
}