using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VetClinicSystem.Models;
using VetClinicSystem.Services;

namespace VetClinicSystem.Forms
{
    public partial class VaccinationForm : Form
    {
        public VaccinationForm()
        {
            InitializeComponent();
            LoadPets();
            LoadOwners();
        }
        private void LoadOwners()
        {
            UserService userService = new UserService();

            cmbOwner.DataSource =
                userService.GetAllUserHasPets();

            cmbOwner.DisplayMember = "Name";

            cmbOwner.ValueMember = "UserId";
        }
        private void LoadPets()
        {
            PetService service = new PetService();

            var pets = service.GetAllPets();

            cmbPet.DataSource = pets;
            cmbPet.DisplayMember = "Name";     // Change if your Pet model uses another property
            cmbPet.ValueMember = "PetId";      // Change if your Pet model uses another property
        }
        private void cmbOwner_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbOwner.SelectedValue == null)
                return;

            PetService petService =
                new PetService();

            cmbPet.DataSource =
                petService.GetAllPetsByUserId(
                    cmbOwner.SelectedValue.ToString());

            cmbPet.DisplayMember = "Name";

            cmbPet.ValueMember = "PetId";
        }

        private void cmbPet_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPet.SelectedItem == null)
                return;

            Pet selectedPet = (Pet)cmbPet.SelectedItem;

            //dgvPetInfo.DataSource = new List<Pet>
            {
               // selectedPet
            };
        }
        private void VaccinationForm_Load(object sender, EventArgs e)
        {
            LoadVaccinationHistory();

            cmbVaccineName.Items.Clear();
            cmbVaccineName.Items.AddRange(new string[]
            {
                "Anti-Rabies",
                "5-in-1 Vaccine",
                "6-in-1 Vaccine",
                "Deworming"
            });
            dgvVaccinationHistory.DefaultCellStyle.ForeColor = Color.White;

            dgvVaccinationHistory.DefaultCellStyle.BackColor =
                Color.FromArgb(0, 128, 128);

            dgvVaccinationHistory.DefaultCellStyle.SelectionForeColor =
                Color.White;

            dgvVaccinationHistory.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(0, 100, 100);
        }

        private void cmbPet_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            
            if (cmbPet.SelectedItem == null)
                return;

            Pet selectedPet = (Pet)cmbPet.SelectedItem;

            //dgvPetInfo.DataSource = new List<Pet>
            {
               // selectedPet
            };
        }

        private void btnSaveVaccination_Click(object sender, EventArgs e)
        {
           
            if (cmbPet.SelectedItem == null ||
                cmbVaccineName.Text == "" ||
                dtpVaccDate.Text == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            Pet selectedPet = (Pet)cmbPet.SelectedItem;

            decimal vaccinePrice = 0;

            switch (cmbVaccineName.Text)
            {
                case "Anti-Rabies":
                    vaccinePrice = 300;
                    break;

                case "5-in-1 Vaccine":
                    vaccinePrice = 700;
                    break;

                case "6-in-1 Vaccine":
                    vaccinePrice = 900;
                    break;

                case "Deworming":
                    vaccinePrice = 200;
                    break;
            }
            User selectedOwner = (User)cmbOwner.SelectedItem;

            Vaccination vaccination = new Vaccination()
                {
                    VaccinationId = Guid.NewGuid().ToString(),
                    UserId = selectedOwner.UserId,
                    OwnerName = selectedOwner.Name,
                    PetId = selectedPet.PetId,
                    PetName = selectedPet.Name,
                    VaccineName = cmbVaccineName.Text,
                    VaccinationDate = dtpVaccDate.Value,
                    Veterinarian = txtVeterinarian.Text,
                    Price =
                        vaccinePrice,

                    IsPaid =
                        false
                };

            VaccinationService service = new VaccinationService();

            service.AddVaccination(vaccination);
            Sale sale = new Sale()
            {
                SaleId = Guid.NewGuid().ToString(),
                ServiceId = vaccination.VaccinationId,
                ServiceType = "Vaccination",
                PetName = selectedPet.Name,
                OwnerName = selectedOwner.Name,
                Amount = vaccinePrice,
                Status = "Pending",
                SaleDate = DateTime.Now
            };

            SalesService salesService =
                new SalesService();

            salesService.AddSale(sale);
            MedicalHistory history = new MedicalHistory()
            {
                PetId = selectedPet.PetId,
                Type = "Vaccination",
                Date = dtpVaccDate.Value,
                Reason = cmbVaccineName.Text,
            };

            MedicalHistoryService medicalHistoryService =
                new MedicalHistoryService();

            medicalHistoryService.AddMedicalHistory(history);

            MessageBox.Show("Vaccination Saved Successfully!");
            DashboardForm dashboard = Application.OpenForms["DashboardForm"] as DashboardForm;

            if (dashboard != null)
            {
                dashboard.AddRecentActivity(
                    "Vaccination recorded for " + selectedPet.Name);
            }
            LoadVaccinationHistory();
            ClearFields();
        }
        private VaccinationService _vaccinationService = new VaccinationService();

        private void LoadVaccinationHistory()
        {
            dgvVaccinationHistory.Rows.Clear();

            var vaccinations =
                _vaccinationService.GetAllVaccinations();

            foreach (var vaccination in vaccinations)
            {
                dgvVaccinationHistory.Rows.Add(
                    vaccination.VaccinationDate,
                    vaccination.OwnerName,
                    vaccination.PetName,
                    vaccination.VaccineName,
                    vaccination.Veterinarian
                );
            }
        }
            private void ClearFields()
        {
            cmbOwner.SelectedIndex = -1;

            cmbPet.SelectedIndex = -1;

            cmbVaccineName.SelectedIndex = -1;

            txtVeterinarian.Clear();

            dtpVaccDate.Value = DateTime.Now;
        }
    }
}
