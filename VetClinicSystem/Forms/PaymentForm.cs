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
    public partial class PaymentForm : Form
    {
        private string selectedPaymentId = "";
        private PaymentService paymentService = new PaymentService();
        private PetService petService = new PetService();

        public PaymentForm()
        {
            InitializeComponent();
            LoadPets();
        }
        private void LoadPets()
        {
            ConsultationService consultationService =
                new ConsultationService();

            VaccinationService vaccinationService =
                new VaccinationService();

            List<Pet> payablePets = new List<Pet>();

            var pets = UserSession.UserType == "User"
                ? petService.GetAllPetsByUserId(UserSession.UserId)
                : petService.GetAllPets();

            foreach (Pet pet in pets)
            {
                bool hasUnpaidConsultation =
                    consultationService.GetAllConsultations()
                    .Any(c => c.PetId == pet.PetId &&
                              c.IsPaid == false);

                bool hasUnpaidVaccination =
                    vaccinationService.GetAllVaccinations()
                    .Any(v => v.PetId == pet.PetId &&
                              v.IsPaid == false);

                if (hasUnpaidConsultation || hasUnpaidVaccination)
                {
                    payablePets.Add(pet);
                }
            }

            cmbPet.DataSource = null;
            cmbPet.DataSource = payablePets;
            cmbPet.DisplayMember = "PetOwnerDisplay";
            cmbPet.ValueMember = "PetId";
        }

        private void LoadPayments(string keyword = "")
        {
            var payments = paymentService.GetPayments().ToList();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim().ToLower();

                payments = payments.Where(x =>
                    (x.PetName ?? "").ToLower().Contains(keyword) ||
                    (x.OwnerName ?? "").ToLower().Contains(keyword) ||
                    (x.PaymentMethod ?? "").ToLower().Contains(keyword))
                    .ToList();
            }

            dgvPayments.DataSource = payments;

            if (dgvPayments.Columns["PetName"] != null)
                dgvPayments.Columns["PetName"].HeaderText = "Pet";

            if (dgvPayments.Columns["OwnerName"] != null)
                dgvPayments.Columns["OwnerName"].HeaderText = "Owner";

            if (dgvPayments.Columns["PetId"] != null)
                dgvPayments.Columns["PetId"].Visible = false;

            if (dgvPayments.Columns["Id"] != null)
                dgvPayments.Columns["Id"].Visible = false;

            if (dgvPayments.Columns["SaleId"] != null)
                dgvPayments.Columns["SaleId"].Visible = false;

            if (dgvPayments.Columns["PaymentId"] != null)
                dgvPayments.Columns["PaymentId"].Visible = false;
        }

        private void LoadServices(string petId)
        {
            List<dynamic> services = new List<dynamic>();

            ConsultationService consultationService = new ConsultationService();

            VaccinationService vaccinationService = new VaccinationService();

            var consultations = consultationService.GetAllConsultations()
                .Where(x => x.PetId == petId &&
                x.IsPaid == false);

            foreach (var consultation in consultations)
            {
                services.Add(new
                {
                    ServiceType = "Consultation",
                    Description = consultation.ReasonForVisit,
                    Price = consultation.Price
                });
            }

            var vaccinations =
            vaccinationService.GetAllVaccinations()
            .Where(x => x.PetId == petId && x.IsPaid == false);

            foreach (var vaccination in vaccinations)
            {
                services.Add(new
                {
                    ServiceType = "Vaccination",
                    Description = vaccination.VaccineName,
                    Price = vaccination.Price
                });
            }

            decimal total = services.Sum(x => (decimal)x.Price);

            txtTotalAmount.Text = total.ToString("0.00");
            CalculateBalance();
        }

        private void cmbPet_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPet.SelectedItem == null)
                return;

            Pet selectedPet = (Pet)cmbPet.SelectedItem;

            LoadServices(selectedPet.PetId);
        }

        private void PaymentForm_Load(object sender, EventArgs e)
        {
            LoadPets();
            LoadPayments();
            dgvPayments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            cmbPaymentMethod.Items.Clear();

            cmbPaymentMethod.Items.Add("Cash");
            cmbPaymentMethod.Items.Add("Credit/Debit Card");
            cmbPaymentMethod.Items.Add("GCash");
            cmbPaymentMethod.Items.Add("Maya");
            cmbPaymentMethod.Items.Add("Bank Transfer");
            dgvPayments.DefaultCellStyle.ForeColor = Color.White;

            dgvPayments.DefaultCellStyle.BackColor =
                Color.FromArgb(0, 128, 128);

            dgvPayments.DefaultCellStyle.SelectionForeColor =
                Color.White;

            dgvPayments.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(0, 100, 100);
        }

        private void btnConfirmPayment_Click(object sender, EventArgs e)
        {
            if (cmbPet.SelectedItem == null)
            {
                MessageBox.Show("Please select a pet.");
                return;
            }

            if (cmbPaymentMethod.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a payment method.");
                return;
            }
            if (nudAmountPaid.Value < GetTotalAmount())
            {
                MessageBox.Show(
                    "Full payment is required.");
                return;
            }

            Pet selectedPet = (Pet)cmbPet.SelectedItem;
            if (nudAmountPaid.Value <= 0)
            {
                MessageBox.Show(
                    "Please enter a payment amount.");
                return;
            }

            Payment payment = new Payment()
            {
                PaymentId = Guid.NewGuid().ToString(),
                SaleId = Guid.NewGuid().ToString(),
                PetId = selectedPet.PetId,
                TotalAmount = GetTotalAmount(),
                AmountPaid = nudAmountPaid.Value,
                Balance = GetTotalAmount() - nudAmountPaid.Value,

                PaymentMethod = cmbPaymentMethod.Text,

                PaymentDate = dtpPaymentDate.Value
            };

            PaymentService service = new PaymentService();

            service.AddPayment(payment);

            ConsultationService consultationService = new ConsultationService();
            consultationService.MarkPaid(selectedPet.PetId);

            VaccinationService vaccinationService = new VaccinationService();
            vaccinationService.MarkPaid(selectedPet.PetId);
            SalesService salesService = new SalesService();

            salesService.MarkPaid(selectedPet.PetId,
            nudAmountPaid.Value);


            MessageBox.Show("Payment saved successfully!");

            LoadPayments();
            LoadPets();

            cmbPet.SelectedIndex = -1;

            txtTotalAmount.Clear();
            nudAmountPaid.Value = 0;

            txtBalance.Clear();

            cmbPaymentMethod.SelectedIndex = -1;

            selectedPaymentId = "";
            txtTotalAmount.Clear();
            nudAmountPaid.Value = 0;
            CalculateBalance();
        }

        private void dgvPayments_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            selectedPaymentId = dgvPayments.Rows[e.RowIndex]
                .Cells["PaymentId"].Value.ToString();

            txtTotalAmount.Text = Convert.ToDecimal( dgvPayments.Rows[e.RowIndex]
          .Cells["TotalAmount"].Value).ToString("0.00");

            cmbPaymentMethod.Text = dgvPayments.Rows[e.RowIndex]
                .Cells["PaymentMethod"].Value
                .ToString();

            dtpPaymentDate.Value = Convert.ToDateTime(
                    dgvPayments.Rows[e.RowIndex]
                    .Cells["PaymentDate"].Value);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedPaymentId == "")
            {
                MessageBox.Show(
                    "Please select a payment.");

                return;
            }

            DialogResult result = MessageBox.Show("Delete this payment?", "Confirm Delete", MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                paymentService.DeletePayment(selectedPaymentId);

                MessageBox.Show("Payment Deleted!");

                LoadPayments();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadPayments(txtSearch.Text);
        }
        private void clearFields()
        {
            cmbPet.SelectedIndex = -1;

            txtTotalAmount.Clear();
            nudAmountPaid.Value = 0;
            CalculateBalance();          // shows 0.00
            cmbPaymentMethod.SelectedIndex = -1;
            dtpPaymentDate.Value = DateTime.Now;
            selectedPaymentId = "";
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            clearFields();
        }
        private void CalculateBalance()
        {
            decimal total = GetTotalAmount();
            decimal paid = nudAmountPaid.Value;

            decimal balance = total - paid;

            txtBalance.Text = balance.ToString("0.00");
        }

        private void txtTotalAmount_TextChanged(object sender, EventArgs e)
        {
            CalculateBalance();
        }

        private void nudAmountPaid_ValueChanged(object sender, EventArgs e)
        {
            CalculateBalance();
        }
        private decimal GetTotalAmount()
        {
            decimal value;
            return decimal.TryParse(txtTotalAmount.Text, out value) ? value : 0m;
        }
    }
}
