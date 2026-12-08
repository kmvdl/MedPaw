using MongoDB.Driver;
using VetClinicSystem.Models;


namespace VetClinicSystem.Database
{
    public class MongoDBContext
    {
        private readonly IMongoDatabase _database;

        public MongoDBContext()
        {
            var client =
                new MongoClient(
                    "mongodb://localhost:27017");

            _database =
                client.GetDatabase("VetClinicDB");
        }

        public IMongoDatabase Database
        {
            get { return _database; }
        }

        public IMongoCollection<Pet> Pets =>
              _database.GetCollection<Pet>("Pets");
        public IMongoCollection<User> Users =>
              _database.GetCollection<User>("Users");

        public IMongoCollection<Appointment> Appointments =>
            _database.GetCollection<Appointment>( "Appointments");

        public IMongoCollection<Vaccination> Vaccinations =>
              _database.GetCollection<Vaccination>("Vaccinations");
        public IMongoCollection<Consultation> Consultations =>
            _database.GetCollection<Consultation>("Consultations");

        public IMongoCollection<Inventory> Inventory =>
            _database.GetCollection<Inventory>("Inventory");

        public IMongoCollection<Payment> Payments =>
            _database.GetCollection<Payment>("Payments");

        public IMongoCollection<Sale> Sales =>
            _database.GetCollection<Sale>("Sales");

        public IMongoCollection<MedicalHistory>  MedicalHistories =>
        _database.GetCollection<MedicalHistory>("MedicalHistories");


    }
}