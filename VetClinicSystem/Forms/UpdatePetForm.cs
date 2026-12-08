using System;
using System.Drawing;
using System.Windows.Forms;
using VetClinicSystem.Models;
using VetClinicSystem.Services;

namespace VetClinicSystem.Forms
{
    public partial class UpdatePetForm : Form
    {
        private Pet currentPet;
        public UpdatePetForm(Pet pet)
        {
            InitializeComponent();

            currentPet = pet;

            txtName.Text = pet.Name;
            txtBreed.Text = pet.Breed;
            nudAge.Value = pet.Age;
            txtContactNum.Text = pet.ContactNumber;
        }
        public UpdatePetForm()
        {
            InitializeComponent();

            this.WindowState = FormWindowState.Maximized;

            this.Load += UpdatePetForm_Load;
            this.Resize += UpdatePetForm_Resize;
        }

        private void btnUpdatePet_Click(object sender, EventArgs e)
        {
            PetService petService = new PetService();


            if (txtPetName == null)
            {
                MessageBox.Show("Pet Name not found.");
                return;
            }

            currentPet.Name = txtName.Text;
            currentPet.Breed = txtBreed.Text;
            currentPet.Age = (int)nudAge.Value;
            //currentPet.OwnerName = txtOwnerName.Text;
            currentPet.ContactNumber = txtContactNum.Text;

            petService.UpdatePet(currentPet);

            MessageBox.Show("Pet updated successfully!");

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void UpdatePetForm_Load(object sender, EventArgs e)
        {
            txtName.Clear();
            txtBreed.Clear();
            txtOwnerName.Clear();
            txtContactNum.Clear();

            nudAge.Value = 0;

            CenterPanel();
        }
        private void UpdatePetForm_Resize(object sender, EventArgs e)
        {
            CenterPanel();
        }
        private void CenterPanel()
        {
            panelUpdatePet.Location = new Point(
                (this.ClientSize.Width - panelUpdatePet.Width) / 2,
                (this.ClientSize.Height - panelUpdatePet.Height) / 2
            );
        }
    }
}