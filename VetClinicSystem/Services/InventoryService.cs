using MongoDB.Driver;
using VetClinicSystem.Database;
using VetClinicSystem.Models;
using System.Collections.Generic;

namespace VetClinicSystem.Services
{
    public class InventoryService
    {
        private readonly IMongoCollection<Inventory> _inventoryCollection;

        public InventoryService()
        {
            MongoDBContext context = new MongoDBContext();
            _inventoryCollection = context.Inventory;
        }

        public void AddInventory(Inventory inventory)
        {
            _inventoryCollection.InsertOne(inventory);
        }

        public List<Inventory> GetAllInventory()
        {
            return _inventoryCollection
                .Find(_ => true)
                .ToList();
        }

        public void UpdateInventory(Inventory inventory)
        {
            var update = Builders<Inventory>.Update
                 .Set(x => x.ItemName, inventory.ItemName)
                 .Set(x => x.Category, inventory.Category)
                 .Set(x => x.Quantity, inventory.Quantity)
                 .Set(x => x.UnitPrice, inventory.UnitPrice)
                 .Set(x => x.Status, inventory.Status);

            _inventoryCollection.UpdateOne(
                x => x.InventoryId == inventory.InventoryId,
                update);
        }

        public void DeleteInventory(string id)
        {
            _inventoryCollection.DeleteOne(
                x => x.InventoryId == id);
        }
    }
}