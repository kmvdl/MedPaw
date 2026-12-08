namespace VetClinicSystem.Forms
{
    partial class ConsultationForm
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
            this.lblConsultation = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtReasonForVisit = new System.Windows.Forms.TextBox();
            this.btnSaveConsultation = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.OwnerName = new System.Windows.Forms.Label();
            this.cmbOwner = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbPets = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblVeterinarian = new System.Windows.Forms.Label();
            this.txtVeterinarian = new System.Windows.Forms.TextBox();
            this.dtpConsultationDate = new System.Windows.Forms.DateTimePicker();
            this.lblDate = new System.Windows.Forms.Label();
            this.dgvConsultationHistory = new System.Windows.Forms.DataGridView();
            this.Date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Owner = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Pet = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Reason = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Diagnosis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Veterinarian = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConsultationHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // lblConsultation
            // 
            this.lblConsultation.AutoSize = true;
            this.lblConsultation.BackColor = System.Drawing.Color.Teal;
            this.lblConsultation.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConsultation.ForeColor = System.Drawing.Color.White;
            this.lblConsultation.Location = new System.Drawing.Point(12, 18);
            this.lblConsultation.Name = "lblConsultation";
            this.lblConsultation.Size = new System.Drawing.Size(219, 45);
            this.lblConsultation.TabIndex = 0;
            this.lblConsultation.Text = "Consultation ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Teal;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Silver;
            this.label2.Location = new System.Drawing.Point(16, 251);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(122, 20);
            this.label2.TabIndex = 5;
            this.label2.Text = "Reason for Visit *";
            // 
            // txtReasonForVisit
            // 
            this.txtReasonForVisit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtReasonForVisit.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReasonForVisit.ForeColor = System.Drawing.Color.White;
            this.txtReasonForVisit.Location = new System.Drawing.Point(175, 248);
            this.txtReasonForVisit.Multiline = true;
            this.txtReasonForVisit.Name = "txtReasonForVisit";
            this.txtReasonForVisit.Size = new System.Drawing.Size(236, 25);
            this.txtReasonForVisit.TabIndex = 11;
            // 
            // btnSaveConsultation
            // 
            this.btnSaveConsultation.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnSaveConsultation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveConsultation.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveConsultation.ForeColor = System.Drawing.Color.White;
            this.btnSaveConsultation.Location = new System.Drawing.Point(175, 330);
            this.btnSaveConsultation.Name = "btnSaveConsultation";
            this.btnSaveConsultation.Size = new System.Drawing.Size(132, 43);
            this.btnSaveConsultation.TabIndex = 14;
            this.btnSaveConsultation.Text = "Save Consultation";
            this.btnSaveConsultation.UseVisualStyleBackColor = false;
            this.btnSaveConsultation.Click += new System.EventHandler(this.btnSaveConsultation_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(313, 330);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(98, 43);
            this.btnClear.TabIndex = 15;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // OwnerName
            // 
            this.OwnerName.AutoSize = true;
            this.OwnerName.BackColor = System.Drawing.Color.Teal;
            this.OwnerName.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OwnerName.ForeColor = System.Drawing.Color.Silver;
            this.OwnerName.Location = new System.Drawing.Point(15, 120);
            this.OwnerName.Name = "OwnerName";
            this.OwnerName.Size = new System.Drawing.Size(62, 20);
            this.OwnerName.TabIndex = 16;
            this.OwnerName.Text = "Owner *";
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
            this.cmbOwner.TabIndex = 17;
            this.cmbOwner.SelectedIndexChanged += new System.EventHandler(this.cmbOwner_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Teal;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Silver;
            this.label5.Location = new System.Drawing.Point(16, 164);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(39, 20);
            this.label5.TabIndex = 16;
            this.label5.Text = "Pet *";
            // 
            // cmbPets
            // 
            this.cmbPets.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.cmbPets.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbPets.ForeColor = System.Drawing.Color.White;
            this.cmbPets.FormattingEnabled = true;
            this.cmbPets.Location = new System.Drawing.Point(175, 160);
            this.cmbPets.Name = "cmbPets";
            this.cmbPets.Size = new System.Drawing.Size(236, 25);
            this.cmbPets.TabIndex = 17;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Teal;
            this.panel1.Controls.Add(this.lblVeterinarian);
            this.panel1.Controls.Add(this.txtVeterinarian);
            this.panel1.Controls.Add(this.dtpConsultationDate);
            this.panel1.Controls.Add(this.OwnerName);
            this.panel1.Controls.Add(this.cmbOwner);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.cmbPets);
            this.panel1.Controls.Add(this.lblDate);
            this.panel1.Controls.Add(this.btnClear);
            this.panel1.Controls.Add(this.btnSaveConsultation);
            this.panel1.Controls.Add(this.txtReasonForVisit);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(467, 741);
            this.panel1.TabIndex = 18;
            // 
            // lblVeterinarian
            // 
            this.lblVeterinarian.AutoSize = true;
            this.lblVeterinarian.BackColor = System.Drawing.Color.Teal;
            this.lblVeterinarian.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVeterinarian.ForeColor = System.Drawing.Color.Silver;
            this.lblVeterinarian.Location = new System.Drawing.Point(15, 290);
            this.lblVeterinarian.Name = "lblVeterinarian";
            this.lblVeterinarian.Size = new System.Drawing.Size(98, 20);
            this.lblVeterinarian.TabIndex = 23;
            this.lblVeterinarian.Text = "Veterinarian *";
            // 
            // txtVeterinarian
            // 
            this.txtVeterinarian.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtVeterinarian.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtVeterinarian.ForeColor = System.Drawing.Color.White;
            this.txtVeterinarian.Location = new System.Drawing.Point(175, 289);
            this.txtVeterinarian.Multiline = true;
            this.txtVeterinarian.Name = "txtVeterinarian";
            this.txtVeterinarian.Size = new System.Drawing.Size(236, 25);
            this.txtVeterinarian.TabIndex = 22;
            // 
            // dtpConsultationDate
            // 
            this.dtpConsultationDate.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpConsultationDate.Location = new System.Drawing.Point(175, 206);
            this.dtpConsultationDate.Name = "dtpConsultationDate";
            this.dtpConsultationDate.Size = new System.Drawing.Size(236, 25);
            this.dtpConsultationDate.TabIndex = 21;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.BackColor = System.Drawing.Color.Teal;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDate.ForeColor = System.Drawing.Color.Silver;
            this.lblDate.Location = new System.Drawing.Point(16, 210);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(51, 20);
            this.lblDate.TabIndex = 20;
            this.lblDate.Text = "Date *";
            // 
            // dgvConsultationHistory
            // 
            this.dgvConsultationHistory.AllowUserToAddRows = false;
            this.dgvConsultationHistory.AllowUserToDeleteRows = false;
            this.dgvConsultationHistory.AllowUserToResizeColumns = false;
            this.dgvConsultationHistory.AllowUserToResizeRows = false;
            this.dgvConsultationHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvConsultationHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvConsultationHistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Date,
            this.Owner,
            this.Pet,
            this.Reason,
            this.Diagnosis,
            this.Veterinarian});
            this.dgvConsultationHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvConsultationHistory.Location = new System.Drawing.Point(467, 0);
            this.dgvConsultationHistory.Name = "dgvConsultationHistory";
            this.dgvConsultationHistory.ReadOnly = true;
            this.dgvConsultationHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvConsultationHistory.Size = new System.Drawing.Size(717, 741);
            this.dgvConsultationHistory.TabIndex = 19;
            // 
            // Date
            // 
            this.Date.HeaderText = "Date";
            this.Date.Name = "Date";
            this.Date.ReadOnly = true;
            // 
            // Owner
            // 
            this.Owner.HeaderText = "Owner";
            this.Owner.Name = "Owner";
            this.Owner.ReadOnly = true;
            // 
            // Pet
            // 
            this.Pet.HeaderText = "Pet";
            this.Pet.Name = "Pet";
            this.Pet.ReadOnly = true;
            // 
            // Reason
            // 
            this.Reason.HeaderText = "Reason";
            this.Reason.Name = "Reason";
            this.Reason.ReadOnly = true;
            // 
            // Diagnosis
            // 
            this.Diagnosis.HeaderText = "Diagnosis";
            this.Diagnosis.Name = "Diagnosis";
            this.Diagnosis.ReadOnly = true;
            // 
            // Veterinarian
            // 
            this.Veterinarian.HeaderText = "Veterinarian";
            this.Veterinarian.Name = "Veterinarian";
            this.Veterinarian.ReadOnly = true;
            // 
            // ConsultationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 741);
            this.Controls.Add(this.dgvConsultationHistory);
            this.Controls.Add(this.lblConsultation);
            this.Controls.Add(this.panel1);
            this.Name = "ConsultationForm";
            this.Text = "ConsultationForm";
            this.Load += new System.EventHandler(this.ConsultationForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConsultationHistory)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblConsultation;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtReasonForVisit;
        private System.Windows.Forms.Button btnSaveConsultation;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label OwnerName;
        private System.Windows.Forms.ComboBox cmbOwner;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbPets;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dgvConsultationHistory;
        private System.Windows.Forms.DateTimePicker dtpConsultationDate;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Date;
        private System.Windows.Forms.DataGridViewTextBoxColumn Owner;
        private System.Windows.Forms.DataGridViewTextBoxColumn Pet;
        private System.Windows.Forms.DataGridViewTextBoxColumn Reason;
        private System.Windows.Forms.DataGridViewTextBoxColumn Diagnosis;
        private System.Windows.Forms.DataGridViewTextBoxColumn Veterinarian;
        private System.Windows.Forms.Label lblVeterinarian;
        private System.Windows.Forms.TextBox txtVeterinarian;
    }
}