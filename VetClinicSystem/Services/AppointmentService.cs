using MongoDB.Driver;
using VetClinicSystem.Database;
using VetClinicSystem.Models;
using System.Collections.Generic;

namespace VetClinicSystem.Services
{
    public class AppointmentService
    {
        private readonly IMongoCollection<Appointment>
            _appointments;

        public AppointmentService()
        {
            MongoDBContext context =
                new MongoDBContext();

            _appointments =
                context.Appointments;
        }

        public void AddAppointment(
            Appointment appointment)
        {
            _appointments.InsertOne(
                appointment);
        }

        public List<Appointment>
            GetAppointments()
        {
            return _appointments
                .Find(_ => true)
                .ToList();
        }
        public List<Appointment> GetAllAppointments()
        {
            return _appointments
                .Find(_ => true)
                .ToList();
        }

        public List<Appointment> GetAllScheduledAppointments()
        {
            return _appointments
                .Find(a => a.Status == "Scheduled")
                .ToList();
        }


        public List<Appointment>
            GetAppointmentsByUserId(string userId)
        { 
            return _appointments
                .Find(a => a.UserId == userId)
                .ToList();
        }

        public Appointment GetAppointmentDetailsById(string appointmentId)
        {
            return _appointments
                .Find(a => a.AppointmentId == appointmentId)
                .FirstOrDefault();
        }
    }
}