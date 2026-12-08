using System;
using System.Drawing;
using System.Windows.Forms;
using VetClinicSystem.Forms;
using VetClinicSystem.Models;
using VetClinicSystem.Services;
using System.Linq;


namespace VetClinicSystem
{
    public partial class PetRecordsControl : UserControl
    {
        private PetService petService =
            new PetService();

        private Pet selectedPet;

        public PetRecordsControl()
        {
            InitializeComponent();
        }

        private void LoadPets()
        {
            dgvPets.DataSource = petService.GetAllPets();

            if (dgvPets.Columns["Id"] != null)
                dgvPets.Columns["Id"].Visible = false;

            if (dgvPets.Columns["PetId"] != null)
                dgvPets.Columns["PetId"].Visible = false;

            if (dgvPets.Columns["DisplayInfo"] != null)
                dgvPets.Columns["DisplayInfo"].Visible = false;

            if (dgvPets.Columns["OwnerName"] != null)
                dgvPets.Columns["OwnerName"].Visible = false;

            if (dgvPets.Columns["UserId"] != null)
                dgvPets.Columns["UserId"].Visible = false;

            if (dgvPets.Columns["PetOwnerDisplay"] != null)
                dgvPets.Columns["PetOwnerDisplay"].Visible = false;

            if (dgvPets.Columns["Name"] != null)
                dgvPets.Columns["Name"].HeaderText = "Pet Name";

            if (dgvPets.Columns["ContactNumber"] != null)
                dgvPets.Columns["ContactNumber"].HeaderText = "Contact Number";

            if (dgvPets.Columns["Owner"] != null)
                dgvPets.Columns["Owner"].HeaderText = "Owner";

            dgvPets.ClearSelection();
        }


        private void PetRecordsControl_Load(object sender, EventArgs e)
        {
            dgvPets.DefaultCellStyle.ForeColor = Color.White;

            dgvPets.DefaultCellStyle.BackColor =
                Color.FromArgb(0, 128, 128);

            dgvPets.DefaultCellStyle.SelectionForeColor =
                Color.White;

            dgvPets.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(0, 100, 100);
            LoadPets();

            this.BeginInvoke(new Action(() =>
            {
                dgvPets.ClearSelection();

            }));
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedPet == null)
            {
                MessageBox.Show(
                    "Please select a pet first.");

                return;
            }

            DialogResult result =
                MessageBox.Show(
                    "Delete this pet?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                petService.DeletePet(
                    selectedPet.PetId);

                LoadPets();

                MessageBox.Show(
                    "Pet deleted successfully.");
            }
        }


        private void dgvPets_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            Pet pet =
                   (Pet)dgvPets.Rows[e.RowIndex]
                   .DataBoundItem;
            selectedPet = pet;
        }
        private void btnRegisterPet_Click(object sender, EventArgs e)
        {
            RegisterPetForm form = new RegisterPetForm();

            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadPets();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearchPet.Text.Trim().ToLower();

            if (UserSession.UserType == "Admin")
            {
                dgvPets.DataSource =
                    petService.GetAllPets()
                    .Where(p =>
                        p.Name.ToLower().Contains(keyword) ||
                        p.PetId.ToLower().Contains(keyword))
                    .ToList();
            }
            else
            {
                dgvPets.DataSource =
                    petService.GetPetsByUserId(UserSession.UserId)
                    .Where(p =>
                        p.Name.ToLower().Contains(keyword) ||
                        p.PetId.ToLower().Contains(keyword))
                    .ToList();
            }
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearchPet.Text == "Search pet name or record ID")
            {
                txtSearchPet.Text = "";
            }
        }
        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearchPet.Text))
            {
                txtSearchPet.Text = "Search pet name or record ID";
            }
        }

        private void btnUpdatePetInformation_Click(object sender, EventArgs e)
        {
            if (selectedPet == null)
            {
                MessageBox.Show("Please select a pet first.");
                return;
            }

            UpdatePetForm form = new UpdatePetForm(selectedPet);

            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadPets();
            }
        }

        private void btnMedicalHistory_Click(object sender, EventArgs e)
        {
            if (selectedPet == null)
            {
                MessageBox.Show(
                    "Please select a pet first.");

                return;
            }

            MedicalHistoryForm form =
                new MedicalHistoryForm(selectedPet);

            form.ShowDialog();
        }
    }
}