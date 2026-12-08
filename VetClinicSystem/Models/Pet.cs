using MongoDB.Bson;
using System.Collections.Generic;
using VetClinicSystem.Services;

namespace VetClinicSystem.Models
{
    public class Pet
    {
        public ObjectId Id { get; set; }

        public string PetId { get; set; }

        public string Name { get; set; }

        public string OwnerName { get; set; }


        public string Breed { get; set; }

        public int Age { get; set; }

        public string ContactNumber { get; set; }
        public string DisplayInfo
        {
            get
            {
                return $"{PetId} - {Name}";
            }
        }

        public string Owner
        {
            get
            {
                UserService userService =
                    new UserService();

                User user =
                    userService.GetUserById(UserId);

                return user != null
                    ? user.Name
                    : "";
            }
        }

        public string PetOwnerDisplay
        {
            get
            {
                return Name + " (" + Owner + ")";
            }
        }

        public string UserId { get; set; }

    }
}