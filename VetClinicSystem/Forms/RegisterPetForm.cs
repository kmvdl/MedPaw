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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace VetClinicSystem.Forms
{
    public partial class RegisterPetForm : Form
    {
        public RegisterPetForm()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(860, 540);

            this.MinimumSize = this.Size;
            this.MaximumSize = this.Size;

            this.MaximizeBox = false;

            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            if (UserSession.UserType == "Admin")
            {
                LoadUsers();
            }
            else {
                cmbOwners.Visible = false;
                lblOwner.Visible = false;
            }   
        }

        private void LoadUsers()
        {
            UserService userService = new UserService();

            if (UserSession.UserType == "Admin")
            {
                cmbOwners.DataSource = userService.GetAllCustomers();

                cmbOwners.DisplayMember = "Name";
                cmbOwners.ValueMember = "UserId";

                cmbOwners.Enabled = true;
            }
            else
            {
                cmbOwners.DataSource = null;
                cmbOwners.Items.Clear();

                cmbOwners.Items.Add(UserSession.UserName);

                cmbOwners.SelectedIndex = 0;
                cmbOwners.Enabled = false;
            }
        }

        private void btnRegisterPet_Click(object sender, EventArgs e)
        {
            if (textBox2.Text == "" ||
                textBox3.Text == "" ||
                textBox5.Text == "" ||
                textBox5.Text == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            Pet pet = new Pet()
            {
                PetId = Guid.NewGuid().ToString(),
                Name = textBox2.Text,
                Breed = textBox3.Text,
                Age = (int)nudAge.Value,
                ContactNumber = textBox5.Text,
                UserId = UserSession.UserType == "Admin" ? cmbOwners.SelectedValue.ToString() : UserSession.UserId
            };

            PetService service = new PetService();

            service.AddPet(pet);

            MessageBox.Show("Pet Registered Successfully!");
            DashboardForm dashboard =
            Application.OpenForms["DashboardForm"] as DashboardForm;

            if (dashboard != null)
            {
                dashboard.AddRecentActivity(
                    "New pet registered: " + txtPetName.Text);
            }

            DialogResult = DialogResult.OK;
            Close();

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CenterPanel()
        {
            panelRegisterPet.Left =
                (this.ClientSize.Width - panelRegisterPet.Width) / 2;

            panelRegisterPet.Top =
                (this.ClientSize.Height - panelRegisterPet.Height) / 2;
        }

        private void RegisterPetForm_Load(object sender, EventArgs e)
        {

        }
    }
}