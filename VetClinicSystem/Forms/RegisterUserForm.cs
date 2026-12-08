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
    public partial class RegisterUserForm : Form
    {
        public RegisterUserForm()
        {
            InitializeComponent();

            this.Load += RegisterUserForm_Load;
            this.Resize += RegisterUserForm_Resize;
        }

        private void RegisterUserForm_Load(object sender, EventArgs e)
        {
            CenterPanel();
        }

        private void RegisterUserForm_Resize(object sender, EventArgs e)
        {
            CenterPanel();
        }

        private void CenterPanel()
        {
            pnlRegister.Left =
                (this.ClientSize.Width - pnlRegister.Width) / 2;

            pnlRegister.Top =
                (this.ClientSize.Height - pnlRegister.Height) / 2;
        }


       

        private void btnRegisterSave_Click(object sender, EventArgs e)
        {
            if (registerNameField.Text == "" ||
               registerUsername.Text == "" ||
               registerPassword.Text == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            User user = new User()
            {   
                UserId = Guid.NewGuid().ToString(),
                Name = registerNameField.Text,
                Username = registerUsername.Text,
                Password = registerPassword.Text,
                UserType = "User"
            };
               
            UserService service = new UserService();

            service.AddUser(user);

            MessageBox.Show("User Registered Successfully!");

            LoginForm login =
                new LoginForm();

            login.Show();

            this.Close();
        }

        private void btnRegisterBack_Click(object sender, EventArgs e)
        {
            pnlRegister.Controls.Clear();

            LoginForm form = new LoginForm();
            UserService userService = new UserService();
            this.Hide();
        }
    }
}
