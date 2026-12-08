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
using VetClinicSystem.Models;

namespace VetClinicSystem.Forms
{
    public partial class InventoryForm : Form
    {
        private string selectedInventoryId = "";
        private InventoryService _inventoryService = new InventoryService();

        public InventoryForm()
        {
            InitializeComponent();
        }

        private void LoadInventory()
        {
            dgvInventory.Rows.Clear();

            var items = _inventoryService.GetAllInventory();

            foreach (var item in items)
            {
                   dgvInventory.Rows.Add(
                     item.InventoryId,
                     item.ItemName,
                     item.Category,
                     item.Quantity,
                     item.UnitPrice,
                     item.Status
 );
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Inventory inventory = new Inventory()
                {
                    InventoryId = Guid.NewGuid().ToString(),
                    ItemName = txtItemName.Text,
                    Category = cmbCategory.Text,
                    Quantity = (int)nudQuantity.Value,
                    UnitPrice = nudUnitPrice.Value
                };

            inventory.Status =
                inventory.Quantity <= 10
                ? "Low Stock"
                : "Available";

            InventoryService service =
                new InventoryService();

            service.AddInventory(inventory);

            MessageBox.Show("Item Added Successfully!");

            LoadInventory();
            ClearFields();
        }

        private void InventoryForm_Load(object sender, EventArgs e)
        {
            dgvInventory.Columns[0].Visible = false;
            cmbCategory.Items.Add("Medicine");
            cmbCategory.Items.Add("Vaccine");
            cmbCategory.Items.Add("Medical Supplies");
            cmbCategory.Items.Add("Equipment");
            cmbCategory.Items.Add("Pet Food");
            cmbCategory.Items.Add("Cleaning Supplies");
            LoadInventory();
            dgvInventory.DefaultCellStyle.ForeColor = Color.White;

            dgvInventory.DefaultCellStyle.BackColor =
                Color.FromArgb(0, 128, 128);

            dgvInventory.DefaultCellStyle.SelectionForeColor =
                Color.White;

            dgvInventory.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(0, 100, 100);

        }

        private void ClearFields()
        {
            txtItemName.Clear();

            cmbCategory.SelectedIndex = -1;

            nudQuantity.Value = 0;

            nudUnitPrice.Value = 0;

            selectedInventoryId = "";
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
      
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedInventoryId == "")
            {
                MessageBox.Show("Select an item first.");
                return;
            }

                Inventory inventory = new Inventory()
                {
                    InventoryId = selectedInventoryId,
                    ItemName = txtItemName.Text,
                    Category = cmbCategory.Text,
                    Quantity = (int)nudQuantity.Value,
                    UnitPrice = nudUnitPrice.Value
                };

            inventory.Status =
                inventory.Quantity <= 10
                ? "Low Stock"
                : "Available";

            _inventoryService.UpdateInventory(inventory);

            MessageBox.Show("Updated Successfully!");

            LoadInventory();
            ClearFields();
        }
        
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedInventoryId == "")
            {
                MessageBox.Show("Select an item first.");
                return;
            }

            _inventoryService.DeleteInventory(
                selectedInventoryId);

            MessageBox.Show("Deleted Successfully!");

            LoadInventory();
            ClearFields();
        }

        private string selectedItemId = "";

        private void dgvInventory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvInventory.Rows[e.RowIndex];

            selectedInventoryId = row.Cells[0].Value.ToString();

            txtItemName.Text = row.Cells[1].Value.ToString();
            cmbCategory.Text = row.Cells[2].Value.ToString();
            nudQuantity.Value = Convert.ToDecimal(row.Cells[3].Value);
            nudUnitPrice.Value = Convert.ToDecimal(row.Cells[4].Value);
        }
    }
}
