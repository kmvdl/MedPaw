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
    public partial class AppointmentsForm : Form
    {
        public AppointmentsForm()
        {
            InitializeComponent();
            LoadUsers();
            LoadPets();
            LoadAppointments();
        }

        private void btnBookAppointment_Click(object sender, EventArgs e)
        {
            Appointment appointment = new Appointment()
            {
                AppointmentId = Guid.NewGuid().ToString(),
                PetId = cboPets.SelectedValue.ToString(),

                Time = cboTime.Text,
                AppointmentDate = dtpAppointmentDate.Value,
                Reason = txtReason.Text,
                Veterinarian = txtVeterinarian.Text,
                Status = "Scheduled",

                OwnerName = UserSession.UserType == "Admin" ? cmbCustomers.Text : UserSession.UserName,
                UserId = UserSession.UserType == "Admin" ? cmbCustomers.SelectedValue.ToString() : UserSession.UserId
            };

            AppointmentService service = new AppointmentService();

            try
            {
                if (UserSession.UserType == "Admin" && string.IsNullOrWhiteSpace(txtVeterinarian.Text))
                {
                    MessageBox.Show(
                        "Please enter a veterinarian.",
                        "Validation",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
                service.AddAppointment(appointment);
                MessageBox.Show("Appointment saved successfully.");
                DashboardForm dashboard =
                Application.OpenForms["DashboardForm"] as DashboardForm;

                if (dashboard != null)
                {
                    dashboard.AddRecentActivity(
                        "Appointment scheduled for " + lblPetName.Text);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);              
            }
            LoadAppointments();
        }
        private PetService petService = new PetService();
        private void LoadPets()
        {
            if (UserSession.UserType == "User")
            {
                cboPets.DataSource =
                    petService.GetAllPetsByUserId(UserSession.UserId);

                cboPets.DisplayMember = "Name";
                cboPets.ValueMember = "PetId";

                if (dgvAppointments.Columns["Id"] != null)
                    dgvAppointments.Columns["Id"].Visible = false;

                if (dgvAppointments.Columns["PetId"] != null)
                    dgvAppointments.Columns["PetId"].Visible = false;

                if (dgvAppointments.Columns["AppointmentId"] != null)
                    dgvAppointments.Columns["AppointmentId"].Visible = false;

            }
        }
        private void LoadUsers()
        {
            if (UserSession.UserType == "Admin")
            {
                UserService userService = new UserService();
                cmbCustomers.DataSource = userService.GetAllUserHasPets();
                cmbCustomers.DisplayMember = "Name";
                cmbCustomers.ValueMember = "UserId";
            }
            else
            {
                cmbCustomers.Visible = false;
                lblFormOwner.Visible = false;
            }
        }


        private void cboPets_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPets.SelectedItem is Pet pet)
            {
                lblPetName.Text = pet.Name;
                lblBreed.Text = pet.Breed;
                lblAge.Text = pet.Age.ToString();

                if (cmbCustomers.SelectedItem is User selectedUser)
                {
                    lblOwner.Text = selectedUser.Name;
                }
            }
        }
        private AppointmentService appointmentService = new AppointmentService();

        private void LoadAppointments()

        {
            dgvAppointments.DataSource = appointmentService.GetAllAppointments();

            if (dgvAppointments.Columns["Id"] != null)
                dgvAppointments.Columns["Id"].Visible = false;

            if (dgvAppointments.Columns["AppointmentId"] != null)
                dgvAppointments.Columns["AppointmentId"].Visible = false;

            if (dgvAppointments.Columns["PetId"] != null)
                dgvAppointments.Columns["PetId"].Visible = false;

            dgvAppointments.DataSource = UserSession.UserType == "Admin" ? appointmentService.GetAppointments() : appointmentService.GetAppointmentsByUserId(UserSession.UserId);
            dgvAppointments.DefaultCellStyle.ForeColor = Color.White;

            dgvAppointments.DefaultCellStyle.BackColor =
                Color.FromArgb(0, 128, 128);

            dgvAppointments.DefaultCellStyle.SelectionForeColor =
                Color.White;

            dgvAppointments.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(0, 100, 100);

        }

        private void btnClearFields_Click(object sender, EventArgs e)
        {
            if (UserSession.UserType == "Admin")
                cmbCustomers.SelectedIndex = -1;

            cboTime.SelectedIndex = -1;
            dtpAppointmentDate.Value = DateTime.Now;

            //lblPetName.Text = "";
            //lblBreed.Text = "";
            //lblAge.Text = "";
            //lblOwner.Text = "";
        }

        private void btnViewMedicalHistory_Click(object sender, EventArgs e)
        {
            MedicalHistoryForm form = new MedicalHistoryForm();

            form.ShowDialog();
        }

        private void cmbCustomers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (UserSession.UserType == "Admin")
            {
                if (cmbCustomers.SelectedItem == null)
                    return;

                User selectedUser = (User)cmbCustomers.SelectedItem;

                lblOwner.Text = selectedUser.Name;

                cboPets.DataSource =
                    petService.GetAllPetsByUserId(selectedUser.UserId);
            }

            cboPets.DisplayMember = "Name";
            cboPets.ValueMember = "PetId";
        }

        private void AppointmentsForm_Load(object sender, EventArgs e)
        {
            if (UserSession.UserType == "User")
            {
                lblVeterinarian.Visible = false;
                txtVeterinarian.Visible = false;
            }
            if (UserSession.UserType == "Admin")
            {
                lblVeterinarian.Visible = true;
                txtVeterinarian.Visible = true;
            }
        }
    }
}
