using System;
using System.Drawing;
using System.Windows.Forms;
using VetClinicSystem.Forms;
using VetClinicSystem.Models;
using VetClinicSystem.Services;

namespace VetClinicSystem
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
            ClientSize = new Size(1280, 780);
            MinimumSize = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;
        }
        public void RefreshCounts()
        {
            lblTotalPetsCount.Text =
                new PetService().GetAllPets().Count.ToString();

            lblTotalAppointmentsCounts.Text =
                new AppointmentService().GetAllAppointments().Count.ToString();

            lblTotalVaccinationsCounts.Text =
                new VaccinationService().GetAllVaccinations().Count.ToString();

            lblTotalConsultationsCounts.Text =
                new ConsultationService().GetAllConsultations().Count.ToString();
        }
        private void LoadControl(UserControl control)
        {
            pnlContent.Controls.Clear();

            control.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(control);

            if (UserSession.UserType == "User")
            {
                btnInventory.Visible = false;
                btnUsers.Visible = false;
                btnPayments.Visible = true; // allow payment access
                btnConsultation.Visible = true;
                btnVaccination.Visible = true;
            }
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            if (UserSession.UserType == "User")
            {
                btnPayments.Visible = true; // allow payment access
                btnInventory.Visible = false;
                btnUsers.Visible = false;
                btnConsultation.Visible = true;
                btnVaccination.Visible = true;
                btnSales.Visible = false;
            }

            lblTotalPetsCount.Text =
                new PetService()
                .GetAllPets()
                .Count
                .ToString();
            lblTotalAppointmentsCounts.Text =
                new AppointmentService()
                .GetAllAppointments()
                .Count
                .ToString();

            lblTotalVaccinationsCounts.Text =
                new VaccinationService()
                .GetAllVaccinations()
                .Count
                .ToString();

            lblTotalConsultationsCounts.Text =
                new ConsultationService()
                .GetAllConsultations()
                .Count
                .ToString();

            Button[] buttons =
{
            btnPetRecords,
            btnAppointment,
            btnConsultation,
            btnVaccination,
            btnPayments,
            btnInventory,
            btnUsers,
            btnLogOut
        };
        
        }

        private void btnAppointment_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();

            AppointmentsForm form = new AppointmentsForm();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(form);

            form.Show();
        }

        private void btnConsultation_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();

            ConsultationForm form = new ConsultationForm();

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(form);

            form.Show();
        }

        private void btnVaccination_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();

            VaccinationForm form = new VaccinationForm();

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(form);

            form.Show();
        }

        private void btnPayments_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();

            PaymentForm form = new PaymentForm();

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(form);

            form.Show();
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();

            UsersForm form = new UsersForm();

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(form);

            form.Show();
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();

            LoginForm form = new LoginForm();
            UserService userService = new UserService();
            this.Hide();

            userService.Logout();

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(form);

            form.Show();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();

            pnlContent.Controls.Add(pnlDashboardHome);

            pnlDashboardHome.Dock = DockStyle.Fill;
            RefreshCounts();
        }

        private void btnPetRecords_Click_1(object sender, EventArgs e)
        {
            LoadControl(new PetRecordsControl());
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();

            SalesForm form = new SalesForm();

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(form);

            form.Show();
        }
        public void AddRecentActivity(string activity)
        {
            lstRecentActivity.Items.Insert(0,
                DateTime.Now.ToString("MM/dd/yyyy hh:mm tt") +
                " - " +
                activity);
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();

            InventoryForm form = new InventoryForm();

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(form);

            form.Show();
        }
    }
}