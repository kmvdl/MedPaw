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
    public partial class AddUserForm : Form
    {
        public AddUserForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "" ||
              txtUserName.Text == "" ||
              txtPassword.Text == "" ||
              cmbUserType.Text == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            User user = new User()
            {
                UserId = Guid.NewGuid().ToString(),
                Name = txtName.Text,
                Username = txtUserName.Text,
                Password = txtPassword.Text,
                UserType = cmbUserType.Text
            };

            UserService service = new UserService();

            service.AddUser(user);

            MessageBox.Show(user.UserType + " Registered Successfully!");

            DashboardForm dashboard =
                new DashboardForm();

            dashboard.Show();

            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        { 
            this.Close();
        }
    }
}
