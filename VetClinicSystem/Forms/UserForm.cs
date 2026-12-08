using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using VetClinicSystem.Services;

namespace VetClinicSystem.Forms
{
    public partial class UsersForm : Form
    {
        private UserService userService = new UserService();
        private string selectedUserId = "";
        private string selectedUsername = "";

        public UsersForm()
        {
            InitializeComponent();
        }

        private void UsersForm_Load(
            object sender,
            EventArgs e)
        {
            LoadUsers();

            dgvUsers.ReadOnly = false;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.MultiSelect = false;

            dgvUsers.Enabled = false;
            dgvUsers.DefaultCellStyle.ForeColor = Color.White;

            dgvUsers.DefaultCellStyle.BackColor =
                Color.FromArgb(0, 128, 128);

            dgvUsers.DefaultCellStyle.SelectionForeColor =
                Color.White;

            dgvUsers.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(0, 100, 100);
        }

        private void LoadUsers()
        {
            dgvUsers.DataSource =
                userService.GetAllUsers();

            lblUserCount.Text =
                "Total Users: " +
                dgvUsers.Rows.Count;
        }

        private void btnAddUser_Click(
            object sender,
            EventArgs e)
        {
            AddUserForm form = new AddUserForm();

            form.ShowDialog();

            LoadUsers();
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (selectedUserId == "")
            {
                MessageBox.Show(
                    "Please select a user first.");
                return;
            }

            if (selectedUsername.ToLower() == "admin")
            {
                MessageBox.Show(
                    "Default admin account cannot be deleted.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this user?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                userService.DeleteUser(selectedUserId);

                MessageBox.Show(
                    "User deleted successfully!");

                LoadUsers();

                selectedUserId = "";
                selectedUsername = "";
            }
        }

        private void dgvUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row =dgvUsers.Rows[e.RowIndex];

            selectedUserId =
                row.Cells["UserId"].Value.ToString();

            selectedUsername =
                row.Cells["Username"].Value.ToString();
        }
    }
}