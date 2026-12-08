namespace VetClinicSystem.Forms
{
    partial class AppointmentsForm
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
            this.pnlAppointmentHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlSelectedPet = new System.Windows.Forms.Panel();
            this.lblPetName = new System.Windows.Forms.Label();
            this.lblBreed = new System.Windows.Forms.Label();
            this.lblAge = new System.Windows.Forms.Label();
            this.lblOwner = new System.Windows.Forms.Label();
            this.btnViewMedicalHistory = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.dgvAppointments = new System.Windows.Forms.DataGridView();
            this.pnlBookAppointment = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.lblFormOwner = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.cboPets = new System.Windows.Forms.ComboBox();
            this.cboTime = new System.Windows.Forms.ComboBox();
            this.dtpAppointmentDate = new System.Windows.Forms.DateTimePicker();
            this.btnBookAppointment = new System.Windows.Forms.Button();
            this.btnClearFields = new System.Windows.Forms.Button();
            this.lblBookAppointment = new System.Windows.Forms.Label();
            this.cmbCustomers = new System.Windows.Forms.ComboBox();
            this.lblVeterinarian = new System.Windows.Forms.Label();
            this.txtVeterinarian = new System.Windows.Forms.TextBox();
            this.panelAppointment = new System.Windows.Forms.Panel();
            this.txtReason = new System.Windows.Forms.TextBox();
            this.lblReason = new System.Windows.Forms.Label();
            this.pnlSelectedPet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).BeginInit();
            this.pnlBookAppointment.SuspendLayout();
            this.panelAppointment.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlAppointmentHeader
            // 
            this.pnlAppointmentHeader.BackColor = System.Drawing.Color.White;
            this.pnlAppointmentHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAppointmentHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlAppointmentHeader.Name = "pnlAppointmentHeader";
            this.pnlAppointmentHeader.Size = new System.Drawing.Size(1184, 100);
            this.pnlAppointmentHeader.TabIndex = 3;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.White;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.Teal;
            this.lblTitle.Location = new System.Drawing.Point(3, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(201, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Appointments";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.BackColor = System.Drawing.Color.White;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.Teal;
            this.lblSubtitle.Location = new System.Drawing.Point(6, 37);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(244, 17);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Schedule and manage pet appointments";
            // 
            // pnlSelectedPet
            // 
            this.pnlSelectedPet.BackColor = System.Drawing.Color.White;
            this.pnlSelectedPet.Controls.Add(this.label9);
            this.pnlSelectedPet.Controls.Add(this.label5);
            this.pnlSelectedPet.Controls.Add(this.label3);
            this.pnlSelectedPet.Controls.Add(this.label2);
            this.pnlSelectedPet.Controls.Add(this.label1);
            this.pnlSelectedPet.Controls.Add(this.btnViewMedicalHistory);
            this.pnlSelectedPet.Controls.Add(this.lblOwner);
            this.pnlSelectedPet.Controls.Add(this.lblAge);
            this.pnlSelectedPet.Controls.Add(this.lblBreed);
            this.pnlSelectedPet.Controls.Add(this.lblPetName);
            this.pnlSelectedPet.Location = new System.Drawing.Point(663, 100);
            this.pnlSelectedPet.Name = "pnlSelectedPet";
            this.pnlSelectedPet.Size = new System.Drawing.Size(521, 374);
            this.pnlSelectedPet.TabIndex = 2;
            // 
            // lblPetName
            // 
            this.lblPetName.AutoSize = true;
            this.lblPetName.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPetName.Location = new System.Drawing.Point(154, 78);
            this.lblPetName.Name = "lblPetName";
            this.lblPetName.Size = new System.Drawing.Size(0, 37);
            this.lblPetName.TabIndex = 14;
            // 
            // lblBreed
            // 
            this.lblBreed.AutoSize = true;
            this.lblBreed.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBreed.Location = new System.Drawing.Point(156, 192);
            this.lblBreed.Name = "lblBreed";
            this.lblBreed.Size = new System.Drawing.Size(0, 25);
            this.lblBreed.TabIndex = 16;
            // 
            // lblAge
            // 
            this.lblAge.AutoSize = true;
            this.lblAge.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAge.Location = new System.Drawing.Point(156, 230);
            this.lblAge.Name = "lblAge";
            this.lblAge.Size = new System.Drawing.Size(0, 25);
            this.lblAge.TabIndex = 17;
            // 
            // lblOwner
            // 
            this.lblOwner.AutoSize = true;
            this.lblOwner.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOwner.Location = new System.Drawing.Point(156, 263);
            this.lblOwner.Name = "lblOwner";
            this.lblOwner.Size = new System.Drawing.Size(0, 25);
            this.lblOwner.TabIndex = 18;
            // 
            // btnViewMedicalHistory
            // 
            this.btnViewMedicalHistory.BackColor = System.Drawing.Color.Teal;
            this.btnViewMedicalHistory.ForeColor = System.Drawing.Color.White;
            this.btnViewMedicalHistory.Location = new System.Drawing.Point(74, 316);
            this.btnViewMedicalHistory.Name = "btnViewMedicalHistory";
            this.btnViewMedicalHistory.Size = new System.Drawing.Size(184, 41);
            this.btnViewMedicalHistory.TabIndex = 19;
            this.btnViewMedicalHistory.Text = "View Medical History";
            this.btnViewMedicalHistory.UseVisualStyleBackColor = false;
            this.btnViewMedicalHistory.Click += new System.EventHandler(this.btnViewMedicalHistory_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(60, 78);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 37);
            this.label1.TabIndex = 20;
            this.label1.Text = "Pet:";
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Teal;
            this.label2.Location = new System.Drawing.Point(9, 78);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 40);
            this.label2.TabIndex = 21;
            this.label2.Text = "🐾";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(62, 192);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 25);
            this.label3.TabIndex = 22;
            this.label3.Text = "Breed:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(62, 227);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(49, 25);
            this.label5.TabIndex = 23;
            this.label5.Text = "Age:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(62, 262);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(72, 25);
            this.label9.TabIndex = 24;
            this.label9.Text = "Owner:";
            // 
            // dgvAppointments
            // 
            this.dgvAppointments.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dgvAppointments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAppointments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAppointments.Location = new System.Drawing.Point(0, 474);
            this.dgvAppointments.Name = "dgvAppointments";
            this.dgvAppointments.ReadOnly = true;
            this.dgvAppointments.RowHeadersVisible = false;
            this.dgvAppointments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAppointments.Size = new System.Drawing.Size(1184, 267);
            this.dgvAppointments.TabIndex = 4;
            // 
            // pnlBookAppointment
            // 
            this.pnlBookAppointment.BackColor = System.Drawing.Color.White;
            this.pnlBookAppointment.Controls.Add(this.lblReason);
            this.pnlBookAppointment.Controls.Add(this.txtReason);
            this.pnlBookAppointment.Controls.Add(this.txtVeterinarian);
            this.pnlBookAppointment.Controls.Add(this.lblVeterinarian);
            this.pnlBookAppointment.Controls.Add(this.cmbCustomers);
            this.pnlBookAppointment.Controls.Add(this.lblBookAppointment);
            this.pnlBookAppointment.Controls.Add(this.btnClearFields);
            this.pnlBookAppointment.Controls.Add(this.btnBookAppointment);
            this.pnlBookAppointment.Controls.Add(this.dtpAppointmentDate);
            this.pnlBookAppointment.Controls.Add(this.cboTime);
            this.pnlBookAppointment.Controls.Add(this.cboPets);
            this.pnlBookAppointment.Controls.Add(this.label7);
            this.pnlBookAppointment.Controls.Add(this.label6);
            this.pnlBookAppointment.Controls.Add(this.lblFormOwner);
            this.pnlBookAppointment.Controls.Add(this.label4);
            this.pnlBookAppointment.Location = new System.Drawing.Point(0, 100);
            this.pnlBookAppointment.Name = "pnlBookAppointment";
            this.pnlBookAppointment.Size = new System.Drawing.Size(666, 374);
            this.pnlBookAppointment.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(14, 109);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(39, 20);
            this.label4.TabIndex = 0;
            this.label4.Text = "Pet *";
            // 
            // lblFormOwner
            // 
            this.lblFormOwner.AutoSize = true;
            this.lblFormOwner.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormOwner.ForeColor = System.Drawing.Color.Black;
            this.lblFormOwner.Location = new System.Drawing.Point(14, 78);
            this.lblFormOwner.Name = "lblFormOwner";
            this.lblFormOwner.Size = new System.Drawing.Size(62, 20);
            this.lblFormOwner.TabIndex = 1;
            this.lblFormOwner.Text = "Owner *";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(14, 153);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(51, 20);
            this.label6.TabIndex = 2;
            this.label6.Text = "Date *";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(14, 190);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(52, 20);
            this.label7.TabIndex = 3;
            this.label7.Text = "Time *";
            // 
            // cboPets
            // 
            this.cboPets.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.cboPets.ForeColor = System.Drawing.Color.White;
            this.cboPets.FormattingEnabled = true;
            this.cboPets.Location = new System.Drawing.Point(194, 111);
            this.cboPets.Name = "cboPets";
            this.cboPets.Size = new System.Drawing.Size(413, 21);
            this.cboPets.TabIndex = 5;
            this.cboPets.SelectedIndexChanged += new System.EventHandler(this.cboPets_SelectedIndexChanged);
            // 
            // cboTime
            // 
            this.cboTime.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.cboTime.ForeColor = System.Drawing.Color.White;
            this.cboTime.FormattingEnabled = true;
            this.cboTime.Items.AddRange(new object[] {
            "08:00 AM",
            "09:00 AM",
            "10:00 AM",
            "11:00 AM",
            "01:00 PM",
            "02:00 PM",
            "03:00 PM",
            "04:00 PM"});
            this.cboTime.Location = new System.Drawing.Point(194, 192);
            this.cboTime.Name = "cboTime";
            this.cboTime.Size = new System.Drawing.Size(413, 21);
            this.cboTime.TabIndex = 8;
            // 
            // dtpAppointmentDate
            // 
            this.dtpAppointmentDate.CalendarFont = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpAppointmentDate.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpAppointmentDate.Location = new System.Drawing.Point(194, 149);
            this.dtpAppointmentDate.Name = "dtpAppointmentDate";
            this.dtpAppointmentDate.Size = new System.Drawing.Size(240, 25);
            this.dtpAppointmentDate.TabIndex = 11;
            // 
            // btnBookAppointment
            // 
            this.btnBookAppointment.BackColor = System.Drawing.Color.Teal;
            this.btnBookAppointment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBookAppointment.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBookAppointment.ForeColor = System.Drawing.Color.White;
            this.btnBookAppointment.Location = new System.Drawing.Point(194, 318);
            this.btnBookAppointment.Name = "btnBookAppointment";
            this.btnBookAppointment.Size = new System.Drawing.Size(160, 40);
            this.btnBookAppointment.TabIndex = 12;
            this.btnBookAppointment.Text = "Book Appointment";
            this.btnBookAppointment.UseVisualStyleBackColor = false;
            this.btnBookAppointment.Click += new System.EventHandler(this.btnBookAppointment_Click);
            // 
            // btnClearFields
            // 
            this.btnClearFields.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnClearFields.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearFields.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearFields.ForeColor = System.Drawing.Color.White;
            this.btnClearFields.Location = new System.Drawing.Point(373, 319);
            this.btnClearFields.Name = "btnClearFields";
            this.btnClearFields.Size = new System.Drawing.Size(157, 39);
            this.btnClearFields.TabIndex = 13;
            this.btnClearFields.Text = "Clear Fields";
            this.btnClearFields.UseVisualStyleBackColor = false;
            this.btnClearFields.Click += new System.EventHandler(this.btnClearFields_Click);
            // 
            // lblBookAppointment
            // 
            this.lblBookAppointment.AutoSize = true;
            this.lblBookAppointment.BackColor = System.Drawing.Color.Transparent;
            this.lblBookAppointment.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBookAppointment.ForeColor = System.Drawing.Color.Teal;
            this.lblBookAppointment.Location = new System.Drawing.Point(12, 8);
            this.lblBookAppointment.Name = "lblBookAppointment";
            this.lblBookAppointment.Size = new System.Drawing.Size(242, 32);
            this.lblBookAppointment.TabIndex = 2;
            this.lblBookAppointment.Text = "Book Appointments";
            // 
            // cmbCustomers
            // 
            this.cmbCustomers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.cmbCustomers.ForeColor = System.Drawing.Color.White;
            this.cmbCustomers.FormattingEnabled = true;
            this.cmbCustomers.Location = new System.Drawing.Point(194, 80);
            this.cmbCustomers.Name = "cmbCustomers";
            this.cmbCustomers.Size = new System.Drawing.Size(413, 21);
            this.cmbCustomers.TabIndex = 14;
            this.cmbCustomers.SelectedIndexChanged += new System.EventHandler(this.cmbCustomers_SelectedIndexChanged);
            // 
            // lblVeterinarian
            // 
            this.lblVeterinarian.AutoSize = true;
            this.lblVeterinarian.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVeterinarian.ForeColor = System.Drawing.Color.Black;
            this.lblVeterinarian.Location = new System.Drawing.Point(14, 268);
            this.lblVeterinarian.Name = "lblVeterinarian";
            this.lblVeterinarian.Size = new System.Drawing.Size(98, 20);
            this.lblVeterinarian.TabIndex = 15;
            this.lblVeterinarian.Text = "Veterinarian *";
            // 
            // txtVeterinarian
            // 
            this.txtVeterinarian.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtVeterinarian.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtVeterinarian.ForeColor = System.Drawing.Color.White;
            this.txtVeterinarian.Location = new System.Drawing.Point(194, 270);
            this.txtVeterinarian.Name = "txtVeterinarian";
            this.txtVeterinarian.Size = new System.Drawing.Size(413, 22);
            this.txtVeterinarian.TabIndex = 16;
            // 
            // panelAppointment
            // 
            this.panelAppointment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(245)))), ((int)(((byte)(248)))));
            this.panelAppointment.Controls.Add(this.dgvAppointments);
            this.panelAppointment.Controls.Add(this.pnlBookAppointment);
            this.panelAppointment.Controls.Add(this.pnlSelectedPet);
            this.panelAppointment.Controls.Add(this.lblSubtitle);
            this.panelAppointment.Controls.Add(this.lblTitle);
            this.panelAppointment.Controls.Add(this.pnlAppointmentHeader);
            this.panelAppointment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelAppointment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(47)))), ((int)(((byte)(90)))));
            this.panelAppointment.Location = new System.Drawing.Point(0, 0);
            this.panelAppointment.Name = "panelAppointment";
            this.panelAppointment.Size = new System.Drawing.Size(1184, 741);
            this.panelAppointment.TabIndex = 0;
            // 
            // txtReason
            // 
            this.txtReason.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtReason.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReason.ForeColor = System.Drawing.Color.White;
            this.txtReason.Location = new System.Drawing.Point(194, 230);
            this.txtReason.Name = "txtReason";
            this.txtReason.Size = new System.Drawing.Size(413, 22);
            this.txtReason.TabIndex = 17;
            // 
            // lblReason
            // 
            this.lblReason.AutoSize = true;
            this.lblReason.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReason.ForeColor = System.Drawing.Color.Black;
            this.lblReason.Location = new System.Drawing.Point(14, 228);
            this.lblReason.Name = "lblReason";
            this.lblReason.Size = new System.Drawing.Size(67, 20);
            this.lblReason.TabIndex = 18;
            this.lblReason.Text = "Reason *";
            // 
            // AppointmentsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 741);
            this.Controls.Add(this.panelAppointment);
            this.Name = "AppointmentsForm";
            this.Text = "AppointmentsForm";
            this.Load += new System.EventHandler(this.AppointmentsForm_Load);
            this.pnlSelectedPet.ResumeLayout(false);
            this.pnlSelectedPet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).EndInit();
            this.pnlBookAppointment.ResumeLayout(false);
            this.pnlBookAppointment.PerformLayout();
            this.panelAppointment.ResumeLayout(false);
            this.panelAppointment.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlAppointmentHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlSelectedPet;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnViewMedicalHistory;
        private System.Windows.Forms.Label lblOwner;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.Label lblBreed;
        private System.Windows.Forms.Label lblPetName;
        private System.Windows.Forms.DataGridView dgvAppointments;
        private System.Windows.Forms.Panel pnlBookAppointment;
        private System.Windows.Forms.TextBox txtVeterinarian;
        private System.Windows.Forms.Label lblVeterinarian;
        private System.Windows.Forms.ComboBox cmbCustomers;
        private System.Windows.Forms.Label lblBookAppointment;
        private System.Windows.Forms.Button btnClearFields;
        private System.Windows.Forms.Button btnBookAppointment;
        private System.Windows.Forms.DateTimePicker dtpAppointmentDate;
        private System.Windows.Forms.ComboBox cboTime;
        private System.Windows.Forms.ComboBox cboPets;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblFormOwner;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panelAppointment;
        private System.Windows.Forms.Label lblReason;
        private System.Windows.Forms.TextBox txtReason;
    }
}