using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VetClinicSystem.Database;
using VetClinicSystem.Forms;
using VetClinicSystem.Models;

namespace VetClinicSystem.Services
{
    public class UserService
    {
        private readonly IMongoCollection<User> _users;

        public UserService()
        {
            MongoDBContext context =
                new MongoDBContext();

            _users = context.Database
                .GetCollection<User>("Users");
        }


        public bool loginUser(string username, string password)
        {
            var filter = Builders<User>.Filter.Eq(x => x.Username, username) &
                         Builders<User>.Filter.Eq(x => x.Password, password);

            var user = _users.Find(filter).FirstOrDefault();

            if (user != null)
            {
                UserSession.UserId = user.UserId;
                UserSession.UserType = user.UserType;
                UserSession.UserName = user.Name;
                DashboardForm dashboardForm = new DashboardForm();

                dashboardForm.Show();

                return true;
            }
            else
            {
                MessageBox.Show("Invalid username or password.");
                return false;
            }
        }

        public void AddUser(User user)
        {
            _users.InsertOne(user);
        }

        public List<User> GetAllUsers()
        {
            return _users
                .Find(_ => true)
                .ToList();
        }

        public List<User> GetAllUserHasPets()
        {
            var userService = new UserService();
            var petService = new PetService();
            var usersWithPets = userService.GetAllUsers()
                .Where(user => petService.GetAllPets().Any(pet => pet.UserId == user.UserId))
                .ToList();
            return usersWithPets;
        }

        public List<User> GetAllCustomers()
        {
            return _users
                .Find(x => x.UserType == "User")
                .ToList();
        }

        public User GetUserById(string userId)
        {
            return _users
                .Find(x => x.UserId == userId)
                .FirstOrDefault();
        }

        public void UpdateUser(User user)
        {
            var filter =
                Builders<User>.Filter.Eq(
                    x => x.Id,
                    user.Id);

            _users.ReplaceOne(
                filter,
                user);
        }
        public void DeleteUser(string userId)
        {
            _users.DeleteOne(
                x => x.UserId == userId);
        }

        public void Logout()
        {
            UserSession.UserId = null;
            UserSession.UserType = null;
        }

    }
}
