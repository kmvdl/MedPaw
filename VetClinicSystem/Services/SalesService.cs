using MongoDB.Driver;
using System.Collections.Generic;
using VetClinicSystem.Database;
using VetClinicSystem.Models;

namespace VetClinicSystem.Services
{
    public class SalesService
    {
        private readonly IMongoCollection<Sale> _salesCollection;

        public SalesService()
        {
            MongoDBContext context = new MongoDBContext();

            _salesCollection = context.Sales;
        }

        public List<Sale> GetAllSales()
        {
            return _salesCollection
                .Find(_ => true)
                .ToList();
        }

        public void AddSale(Sale sale)
        {
            _salesCollection.InsertOne(sale);
        }
        public void MarkPaid(string petId, decimal amountPaid)
        {
            var sales = _salesCollection
                .Find(x => x.Status == "Pending")
                .ToList();

            foreach (var sale in sales)
            {
                sale.Status = "Paid";
                sale.Amount = amountPaid;

                _salesCollection.ReplaceOne(
                    x => x.Id == sale.Id,
                    sale);
            }
        }
    }
}