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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;

            // Disable maximize
            this.MaximizeBox = false;

            // Fixed size
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            // Optional: prevent resize
            this.MinimumSize = this.Size;
            this.MaximumSize = this.Size;
            this.txtLoginPassword.UseSystemPasswordChar = false;
        }


        private void btnRegisterUser_Click(object sender, EventArgs e)
        {
            RegisterUserForm form = new RegisterUserForm();
            form.ShowDialog();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {

            string username = txtLoginUsername.Text;
            string password = txtLoginPassword.Text;

            UserService userService = new UserService();

            bool result = userService.loginUser(username, password);

            if (result) {
                txtLoginUsername.Text = "";
                txtLoginPassword.Text = "";
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            UserService userService = new UserService();

            if (userService.GetAllUsers().Count == 0)
            {
                User admin = new User()
                {
                    UserId = Guid.NewGuid().ToString(),
                    Name = "System Administrator",
                    Username = "admin",
                    Password = "admin123",
                    UserType = "Admin"
                };

                userService.AddUser(admin);

                MessageBox.Show(
                    "Default admin account created.\n\n" +
                    "Username: admin\n" +
                    "Password: admin123");
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked)
            {
                txtLoginPassword.UseSystemPasswordChar = true;
            }
            else
            {
                txtLoginPassword.UseSystemPasswordChar = false;
            }
        }
    }
}