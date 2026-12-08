using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VetClinicSystem.Services;

namespace VetClinicSystem.Forms
{
    public partial class SalesForm : Form
    {
        private SalesService _salesService = new SalesService();
        public SalesForm()
        {
            InitializeComponent();
        }
        private void LoadSales()
        {
            dgvSales.Rows.Clear();

            var sales = _salesService.GetAllSales();

            decimal totalSales = 0;

            foreach (var sale in sales)
            {
                dgvSales.Rows.Add(
                    sale.ServiceType,
                    sale.PetName,
                    sale.OwnerName,
                    "₱ " + sale.Amount.ToString("N2"),
                    sale.SaleDate.ToString("MM/dd/yyyy"),
                    sale.Status
                );

                totalSales += sale.Amount;
            }

            lblTotalSales.Text =
                "₱ " + totalSales.ToString("N2");

            lblTotalTransaction.Text =
                sales.Count.ToString();
        }
        private void SalesForm_Load( object sender, EventArgs e)
        {
            dgvSales.AllowUserToAddRows = false;

            dgvSales.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            LoadSales();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadSales();
        }
    }
}
