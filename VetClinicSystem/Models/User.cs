using MongoDB.Bson;

namespace VetClinicSystem.Models
{
    public class User
    {
        public ObjectId Id { get; set; }

        public string UserId { get; set; }

        public string Name { get; set; }

        public string Username { get; set; }

        public string Password { get; set; }

        public string UserType { get; set; } // Admin, User

    }
}