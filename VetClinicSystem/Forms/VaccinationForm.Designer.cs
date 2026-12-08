namespace VetClinicSystem.Forms
{
    partial class VaccinationForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblPet = new System.Windows.Forms.Label();
            this.lblVaccination = new System.Windows.Forms.Label();
            this.dtpVaccDate = new System.Windows.Forms.DateTimePicker();
            this.cmbVaccineName = new System.Windows.Forms.ComboBox();
            this.cmbPet = new System.Windows.Forms.ComboBox();
            this.pnlVaccinations = new System.Windows.Forms.Panel();
            this.cmbOwner = new System.Windows.Forms.ComboBox();
            this.lblOwner = new System.Windows.Forms.Label();
            this.dgvVaccinationHistory = new System.Windows.Forms.DataGridView();
            this.lblVeterinarian = new System.Windows.Forms.Label();
            this.txtVeterinarian = new System.Windows.Forms.TextBox();
            this.Date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Owner = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Pet = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Vaccine = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Veterinarian = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlVaccinations.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVaccinationHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(314, 331);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(97, 43);
            this.btnClear.TabIndex = 30;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(175, 331);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(133, 43);
            this.btnSave.TabIndex = 29;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSaveVaccination_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Teal;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Silver;
            this.label2.Location = new System.Drawing.Point(16, 251);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(131, 20);
            this.label2.TabIndex = 21;
            this.label2.Text = "Vaccination Date *";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Teal;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Silver;
            this.label1.Location = new System.Drawing.Point(16, 205);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 20);
            this.label1.TabIndex = 20;
            this.label1.Text = "Vaccine Name *";
            // 
            // lblPet
            // 
            this.lblPet.AutoSize = true;
            this.lblPet.BackColor = System.Drawing.Color.Teal;
            this.lblPet.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPet.ForeColor = System.Drawing.Color.Silver;
            this.lblPet.Location = new System.Drawing.Point(16, 161);
            this.lblPet.Name = "lblPet";
            this.lblPet.Size = new System.Drawing.Size(39, 20);
            this.lblPet.TabIndex = 17;
            this.lblPet.Text = "Pet *";
            // 
            // lblVaccination
            // 
            this.lblVaccination.AutoSize = true;
            this.lblVaccination.BackColor = System.Drawing.Color.Teal;
            this.lblVaccination.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVaccination.ForeColor = System.Drawing.Color.White;
            this.lblVaccination.Location = new System.Drawing.Point(12, 18);
            this.lblVaccination.Name = "lblVaccination";
            this.lblVaccination.Size = new System.Drawing.Size(191, 45);
            this.lblVaccination.TabIndex = 16;
            this.lblVaccination.Text = "Vaccination";
            // 
            // dtpVaccDate
            // 
            this.dtpVaccDate.CalendarFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpVaccDate.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpVaccDate.Location = new System.Drawing.Point(175, 247);
            this.dtpVaccDate.Name = "dtpVaccDate";
            this.dtpVaccDate.Size = new System.Drawing.Size(236, 25);
            this.dtpVaccDate.TabIndex = 32;
            // 
            // cmbVaccineName
            // 
            this.cmbVaccineName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.cmbVaccineName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbVaccineName.ForeColor = System.Drawing.Color.White;
            this.cmbVaccineName.FormattingEnabled = true;
            this.cmbVaccineName.Location = new System.Drawing.Point(175, 204);
            this.cmbVaccineName.Name = "cmbVaccineName";
            this.cmbVaccineName.Size = new System.Drawing.Size(236, 25);
            this.cmbVaccineName.TabIndex = 33;
            // 
            // cmbPet
            // 
            this.cmbPet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.cmbPet.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbPet.ForeColor = System.Drawing.Color.White;
            this.cmbPet.FormattingEnabled = true;
            this.cmbPet.Location = new System.Drawing.Point(175, 160);
            this.cmbPet.Name = "cmbPet";
            this.cmbPet.Size = new System.Drawing.Size(236, 25);
            this.cmbPet.TabIndex = 34;
            this.cmbPet.SelectedIndexChanged += new System.EventHandler(this.cmbPet_SelectedIndexChanged_1);
            // 
            // pnlVaccinations
            // 
            this.pnlVaccinations.BackColor = System.Drawing.Color.Teal;
            this.pnlVaccinations.Controls.Add(this.txtVeterinarian);
            this.pnlVaccinations.Controls.Add(this.lblVeterinarian);
            this.pnlVaccinations.Controls.Add(this.cmbOwner);
            this.pnlVaccinations.Controls.Add(this.lblOwner);
            this.pnlVaccinations.Controls.Add(this.btnClear);
            this.pnlVaccinations.Controls.Add(this.dtpVaccDate);
            this.pnlVaccinations.Controls.Add(this.btnSave);
            this.pnlVaccinations.Controls.Add(this.cmbVaccineName);
            this.pnlVaccinations.Controls.Add(this.cmbPet);
            this.pnlVaccinations.Controls.Add(this.lblPet);
            this.pnlVaccinations.Controls.Add(this.label2);
            this.pnlVaccinations.Controls.Add(this.label1);
            this.pnlVaccinations.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlVaccinations.ForeColor = System.Drawing.Color.White;
            this.pnlVaccinations.Location = new System.Drawing.Point(0, 0);
            this.pnlVaccinations.Name = "pnlVaccinations";
            this.pnlVaccinations.Size = new System.Drawing.Size(467, 741);
            this.pnlVaccinations.TabIndex = 35;
            // 
            // cmbOwner
            // 
            this.cmbOwner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.cmbOwner.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbOwner.ForeColor = System.Drawing.Color.White;
            this.cmbOwner.FormattingEnabled = true;
            this.cmbOwner.Location = new System.Drawing.Point(175, 116);
            this.cmbOwner.Name = "cmbOwner";
            this.cmbOwner.Size = new System.Drawing.Size(236, 25);
            this.cmbOwner.TabIndex = 36;
            // 
            // lblOwner
            // 
            this.lblOwner.AutoSize = true;
            this.lblOwner.BackColor = System.Drawing.Color.Teal;
            this.lblOwner.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOwner.ForeColor = System.Drawing.Color.Silver;
            this.lblOwner.Location = new System.Drawing.Point(16, 117);
            this.lblOwner.Name = "lblOwner";
            this.lblOwner.Size = new System.Drawing.Size(62, 20);
            this.lblOwner.TabIndex = 35;
            this.lblOwner.Text = "Owner *";
            // 
            // dgvVaccinationHistory
            // 
            this.dgvVaccinationHistory.AllowUserToAddRows = false;
            this.dgvVaccinationHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvVaccinationHistory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvVaccinationHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVaccinationHistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Date,
            this.Owner,
            this.Pet,
            this.Vaccine,
            this.Veterinarian});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.Teal;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvVaccinationHistory.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvVaccinationHistory.Location = new System.Drawing.Point(467, 0);
            this.dgvVaccinationHistory.Name = "dgvVaccinationHistory";
            this.dgvVaccinationHistory.Size = new System.Drawing.Size(752, 741);
            this.dgvVaccinationHistory.TabIndex = 36;
            // 
            // lblVeterinarian
            // 
            this.lblVeterinarian.AutoSize = true;
            this.lblVeterinarian.BackColor = System.Drawing.Color.Teal;
            this.lblVeterinarian.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVeterinarian.ForeColor = System.Drawing.Color.Silver;
            this.lblVeterinarian.Location = new System.Drawing.Point(16, 292);
            this.lblVeterinarian.Name = "lblVeterinarian";
            this.lblVeterinarian.Size = new System.Drawing.Size(98, 20);
            this.lblVeterinarian.TabIndex = 37;
            this.lblVeterinarian.Text = "Veterinarian *";
            // 
            // txtVeterinarian
            // 
            this.txtVeterinarian.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtVeterinarian.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtVeterinarian.ForeColor = System.Drawing.Color.White;
            this.txtVeterinarian.Location = new System.Drawing.Point(175, 292);
            this.txtVeterinarian.Name = "txtVeterinarian";
            this.txtVeterinarian.Size = new System.Drawing.Size(236, 25);
            this.txtVeterinarian.TabIndex = 38;
            // 
            // Date
            // 
            this.Date.HeaderText = "Date";
            this.Date.Name = "Date";
            // 
            // Owner
            // 
            this.Owner.HeaderText = "Owner";
            this.Owner.Name = "Owner";
            // 
            // Pet
            // 
            this.Pet.HeaderText = "Pet";
            this.Pet.Name = "Pet";
            // 
            // Vaccine
            // 
            this.Vaccine.HeaderText = "Vaccine";
            this.Vaccine.Name = "Vaccine";
            // 
            // Veterinarian
            // 
            this.Veterinarian.HeaderText = "Veterinarian";
            this.Veterinarian.Name = "Veterinarian";
            // 
            // VaccinationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1219, 741);
            this.Controls.Add(this.dgvVaccinationHistory);
            this.Controls.Add(this.lblVaccination);
            this.Controls.Add(this.pnlVaccinations);
            this.Name = "VaccinationForm";
            this.Text = "VaccinationForm";
            this.Load += new System.EventHandler(this.VaccinationForm_Load);
            this.pnlVaccinations.ResumeLayout(false);
            this.pnlVaccinations.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVaccinationHistory)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblPet;
        private System.Windows.Forms.Label lblVaccination;
        private System.Windows.Forms.DateTimePicker dtpVaccDate;
        private System.Windows.Forms.ComboBox cmbVaccineName;
        private System.Windows.Forms.ComboBox cmbPet;
        private System.Windows.Forms.Panel pnlVaccinations;
        private System.Windows.Forms.DataGridView dgvVaccinationHistory;
        private System.Windows.Forms.ComboBox cmbOwner;
        private System.Windows.Forms.Label lblOwner;
        private System.Windows.Forms.TextBox txtVeterinarian;
        private System.Windows.Forms.Label lblVeterinarian;
        private System.Windows.Forms.DataGridViewTextBoxColumn Date;
        private System.Windows.Forms.DataGridViewTextBoxColumn Owner;
        private System.Windows.Forms.DataGridViewTextBoxColumn Pet;
        private System.Windows.Forms.DataGridViewTextBoxColumn Vaccine;
        private System.Windows.Forms.DataGridViewTextBoxColumn Veterinarian;
    }
}