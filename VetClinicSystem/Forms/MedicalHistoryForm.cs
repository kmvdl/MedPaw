using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using VetClinicSystem.Models;
using VetClinicSystem.Services;

namespace VetClinicSystem.Forms
{
    public partial class MedicalHistoryForm : Form
    {
        private readonly PetService petService = new PetService();
        private readonly MedicalHistoryService medicalHistoryService =
            new MedicalHistoryService();

        private Pet currentPet;

        public MedicalHistoryForm()
        {
            InitializeComponent();
            this.Load += MedicalHistoryForm_Load;
            this.Resize += MedicalHistoryForm_Resize;
        }

        public MedicalHistoryForm(Pet pet)
        {
            InitializeComponent();

            currentPet = pet;

            this.Load += MedicalHistoryForm_Load;
            this.Resize += MedicalHistoryForm_Resize;
        }

        private void MedicalHistoryForm_Load(object sender, EventArgs e)
        {
            LoadPets();
            CenterPanel();
            dgvHistoryRecords.DefaultCellStyle.ForeColor = Color.White;

            dgvHistoryRecords.DefaultCellStyle.BackColor =
                Color.FromArgb(0, 128, 128);

            dgvHistoryRecords.DefaultCellStyle.SelectionForeColor =
                Color.White;

            dgvHistoryRecords.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(0, 100, 100);
        }

        private void MedicalHistoryForm_Resize(object sender, EventArgs e)
        {
            CenterPanel();
        }

        private void CenterPanel()
        {
            panelMedicalHistory.Left =
                (ClientSize.Width - panelMedicalHistory.Width) / 2;

            panelMedicalHistory.Top =
                (ClientSize.Height - panelMedicalHistory.Height) / 2;
        }

        private void LoadPets()
        {
            cboPets.DataSource = petService.GetAllPets();
            cboPets.DisplayMember = "Name";
            cboPets.ValueMember = "PetId";
        }

        private void LoadHistory(string petId)
        {
            dgvHistoryRecords.DataSource = medicalHistoryService
                .GetMedicalHistories()
                .Where(x => x.PetId == petId)
                .ToList();
            if (dgvHistoryRecords.Columns["PetName"] != null)
            {
                dgvHistoryRecords.Columns["PetName"].Visible = false;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (cboPets.SelectedItem == null)
                return;

            Pet pet = (Pet)cboPets.SelectedItem;
            LoadHistory(pet.PetId);
        }

        private void dgvHistoryRecords_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            MedicalHistory history =
                (MedicalHistory)dgvHistoryRecords
                .Rows[e.RowIndex]
                .DataBoundItem;
        }

        private void ApplyFilters()
        {
            if (cboPets.SelectedValue == null)
                return;

            string petId = cboPets.SelectedValue.ToString();

            DateTime fromDate = dtpFrom.Value.Date;
            DateTime toDate = dtpTo.Value.Date;

            var records = medicalHistoryService
                .GetMedicalHistories()
                .Where(x =>
                    x.PetId == petId &&
                    x.Date >= fromDate &&
                    x.Date <= toDate);

            dgvHistoryRecords.DataSource =
                records.ToList();
        }

        private void btnApplyFilter_Click(
            object sender,
            EventArgs e)
        {
            ApplyFilters();
        }
    }
}
