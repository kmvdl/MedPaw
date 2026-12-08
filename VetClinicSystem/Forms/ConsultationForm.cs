using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using VetClinicSystem.Models;
using VetClinicSystem.Services;

namespace VetClinicSystem.Forms
{
    public partial class ConsultationForm : Form
    {
        public ConsultationForm()
        {
            InitializeComponent();
            LoadAppointments();
            LoadConsultationHistory();
        }

        private void ConsultationForm_Load(object sender, EventArgs e)
        {
            LoadPets();
            dgvConsultationHistory.DefaultCellStyle.ForeColor = Color.White;

            dgvConsultationHistory.DefaultCellStyle.BackColor =
                Color.FromArgb(0, 128, 128);

            dgvConsultationHistory.DefaultCellStyle.SelectionForeColor =
                Color.White;

            dgvConsultationHistory.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(0, 100, 100);

        }

        private void LoadPets()
        {
            UserService userService = new UserService();

            cmbOwner.DataSource = userService.GetAllUserHasPets();

            cmbOwner.DisplayMember = "Name";
            cmbOwner.ValueMember = "UserId";
        }

        private void LoadAppointments()
        {
            LoadPets();

        }


        private void cmbOwner_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbOwner.SelectedValue == null)
                return;

            PetService petService = new PetService();

            cmbPets.DataSource =
                petService.GetAllPetsByUserId(
                    cmbOwner.SelectedValue.ToString());

            cmbPets.DisplayMember = "Name";
            cmbPets.ValueMember = "PetId";
        }

        private void btnSaveConsultation_Click(object sender, EventArgs e)
        {
            if (cmbOwner.SelectedItem == null ||
                txtReasonForVisit.Text == "" )
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            Pet selectedPet =
                (Pet)cmbPets.SelectedItem;
   
            User selectedOwner =
                (User)cmbOwner.SelectedItem;

            if (selectedPet == null)
            {
                MessageBox.Show("Please select a pet.");
                return;
            }

            string PetId = selectedPet.PetId;

            Consultation consultation = new Consultation
            {
                ConsultationId = Guid.NewGuid().ToString(),
                PetId = selectedPet.PetId,
                UserId = selectedOwner.UserId,
                ConsultationDate = dtpConsultationDate.Value,
                OwnerName = cmbOwner.Text,
                PetName = cmbPets.Text,
                Veterinarian = txtVeterinarian.Text,
                ReasonForVisit = txtReasonForVisit.Text,
                Price = 500,
                IsPaid = false
            };

            _consultationService.AddConsultation(consultation);   // NEW: saves to MongoDB

            // ... Sale, MedicalHistory, MessageBox, dashboard code stay the same ...

            ClearFields();
            LoadConsultationHistory();                            // NEW: refreshes the grid

            Sale sale = new Sale()
            {
                SaleId = Guid.NewGuid().ToString(),
                ServiceId = consultation.ConsultationId,
                ServiceType = "Consultation",
                PetName = selectedPet.Name,
                OwnerName = selectedOwner.Name,
                Amount = 500, // consultation fee
                Status = "Pending",
                SaleDate = DateTime.Now
            };

            SalesService salesService = new SalesService();
            salesService.AddSale(sale);

            MedicalHistory history = new MedicalHistory()
            {
                PetId = selectedPet.PetId,
                Type = "Consultation",
                Date = DateTime.Now,
                Reason = txtReasonForVisit.Text,
            };

            MedicalHistoryService medicalHistoryService =
                new MedicalHistoryService();

            medicalHistoryService.AddMedicalHistory(history);

            MessageBox.Show("Consultation Saved Successfully!");
            DashboardForm dashboard =
            Application.OpenForms["DashboardForm"] as DashboardForm;

            if (dashboard != null)
            {
                dashboard.AddRecentActivity(
                    "Consultation completed for " + selectedPet.Name);
            }

            ClearFields();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            cmbOwner.SelectedIndex = -1;
            txtReasonForVisit.Clear();
            cmbPets.SelectedIndex = -1;
        }
        private ConsultationService _consultationService = new ConsultationService();

        private void LoadConsultationHistory()
        {
            dgvConsultationHistory.Rows.Clear();

            var consultations =
                _consultationService.GetAllConsultations();

            foreach (var consultation in consultations)
            {
                dgvConsultationHistory.Rows.Add(
                    consultation.ConsultationDate,
                    consultation.OwnerName,
                    consultation.PetName,
                    consultation.ReasonForVisit,
                    consultation.Diagnosis,
                    consultation.Veterinarian


                );
            }
        }
    }
}