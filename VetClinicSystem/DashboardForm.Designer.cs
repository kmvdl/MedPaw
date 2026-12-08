namespace VetClinicSystem
{
    partial class DashboardForm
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
            this.components = new System.ComponentModel.Container();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlDashboardHome = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblTotalConsultationsCounts = new System.Windows.Forms.Label();
            this.lblConsultations = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblTotalVaccinationsCounts = new System.Windows.Forms.Label();
            this.lblVaccinations = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTotalAppointmentsCounts = new System.Windows.Forms.Label();
            this.lblAppointments = new System.Windows.Forms.Label();
            this.lstRecentActivity = new System.Windows.Forms.ListBox();
            this.lblRecentActivity = new System.Windows.Forms.Label();
            this.pnlTotalPets = new System.Windows.Forms.Panel();
            this.lblTotalPetsCount = new System.Windows.Forms.Label();
            this.lblTotalPets = new System.Windows.Forms.Label();
            this.lblSubtitle2 = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.btnPetRecords = new System.Windows.Forms.Button();
            this.btnInventory = new System.Windows.Forms.Button();
            this.btnPayments = new System.Windows.Forms.Button();
            this.btnAppointment = new System.Windows.Forms.Button();
            this.btnConsultation = new System.Windows.Forms.Button();
            this.btnVaccination = new System.Windows.Forms.Button();
            this.btnUsers = new System.Windows.Forms.Button();
            this.btnLogOut = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnSales = new System.Windows.Forms.Button();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.pnlHeader.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlDashboardHome.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.pnlTotalPets.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.AutoSize = true;
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.pnlHeader.Controls.Add(this.label1);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlHeader.ForeColor = System.Drawing.Color.White;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1184, 93);
            this.pnlHeader.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Teal;
            this.label1.Location = new System.Drawing.Point(3, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 65);
            this.label1.TabIndex = 2;
            this.label1.Text = "🐾";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitle.Location = new System.Drawing.Point(104, 54);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(207, 15);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Veterinary Clinic Management System";
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(137)))), ((int)(((byte)(123)))));
            this.lblTitle.Location = new System.Drawing.Point(99, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(150, 45);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "MedPaw";
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.Transparent;
            this.pnlContent.Controls.Add(this.pnlDashboardHome);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.pnlContent.ForeColor = System.Drawing.Color.Black;
            this.pnlContent.Location = new System.Drawing.Point(250, 93);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(934, 648);
            this.pnlContent.TabIndex = 2;
            // 
            // pnlDashboardHome
            // 
            this.pnlDashboardHome.BackColor = System.Drawing.Color.White;
            this.pnlDashboardHome.Controls.Add(this.panel3);
            this.pnlDashboardHome.Controls.Add(this.panel2);
            this.pnlDashboardHome.Controls.Add(this.panel1);
            this.pnlDashboardHome.Controls.Add(this.lstRecentActivity);
            this.pnlDashboardHome.Controls.Add(this.lblRecentActivity);
            this.pnlDashboardHome.Controls.Add(this.pnlTotalPets);
            this.pnlDashboardHome.Controls.Add(this.lblSubtitle2);
            this.pnlDashboardHome.Controls.Add(this.lblWelcome);
            this.pnlDashboardHome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDashboardHome.Location = new System.Drawing.Point(0, 0);
            this.pnlDashboardHome.Name = "pnlDashboardHome";
            this.pnlDashboardHome.Size = new System.Drawing.Size(934, 648);
            this.pnlDashboardHome.TabIndex = 0;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.lblTotalConsultationsCounts);
            this.panel3.Controls.Add(this.lblConsultations);
            this.panel3.Location = new System.Drawing.Point(35, 250);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(170, 90);
            this.panel3.TabIndex = 11;
            // 
            // lblTotalConsultationsCounts
            // 
            this.lblTotalConsultationsCounts.AutoSize = true;
            this.lblTotalConsultationsCounts.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalConsultationsCounts.ForeColor = System.Drawing.Color.Teal;
            this.lblTotalConsultationsCounts.Location = new System.Drawing.Point(65, 27);
            this.lblTotalConsultationsCounts.Name = "lblTotalConsultationsCounts";
            this.lblTotalConsultationsCounts.Size = new System.Drawing.Size(38, 45);
            this.lblTotalConsultationsCounts.TabIndex = 1;
            this.lblTotalConsultationsCounts.Text = "0";
            // 
            // lblConsultations
            // 
            this.lblConsultations.AutoSize = true;
            this.lblConsultations.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConsultations.Location = new System.Drawing.Point(25, 3);
            this.lblConsultations.Name = "lblConsultations";
            this.lblConsultations.Size = new System.Drawing.Size(112, 17);
            this.lblConsultations.TabIndex = 0;
            this.lblConsultations.Text = "📋Consultations";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.lblTotalVaccinationsCounts);
            this.panel2.Controls.Add(this.lblVaccinations);
            this.panel2.Location = new System.Drawing.Point(528, 136);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(170, 90);
            this.panel2.TabIndex = 11;
            // 
            // lblTotalVaccinationsCounts
            // 
            this.lblTotalVaccinationsCounts.AutoSize = true;
            this.lblTotalVaccinationsCounts.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalVaccinationsCounts.ForeColor = System.Drawing.Color.Teal;
            this.lblTotalVaccinationsCounts.Location = new System.Drawing.Point(68, 27);
            this.lblTotalVaccinationsCounts.Name = "lblTotalVaccinationsCounts";
            this.lblTotalVaccinationsCounts.Size = new System.Drawing.Size(38, 45);
            this.lblTotalVaccinationsCounts.TabIndex = 1;
            this.lblTotalVaccinationsCounts.Text = "0";
            // 
            // lblVaccinations
            // 
            this.lblVaccinations.AutoSize = true;
            this.lblVaccinations.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVaccinations.Location = new System.Drawing.Point(28, 4);
            this.lblVaccinations.Name = "lblVaccinations";
            this.lblVaccinations.Size = new System.Drawing.Size(104, 17);
            this.lblVaccinations.TabIndex = 0;
            this.lblVaccinations.Text = "💉Vaccinations";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.lblTotalAppointmentsCounts);
            this.panel1.Controls.Add(this.lblAppointments);
            this.panel1.Location = new System.Drawing.Point(275, 136);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(170, 90);
            this.panel1.TabIndex = 11;
            // 
            // lblTotalAppointmentsCounts
            // 
            this.lblTotalAppointmentsCounts.AutoSize = true;
            this.lblTotalAppointmentsCounts.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalAppointmentsCounts.ForeColor = System.Drawing.Color.Teal;
            this.lblTotalAppointmentsCounts.Location = new System.Drawing.Point(65, 27);
            this.lblTotalAppointmentsCounts.Name = "lblTotalAppointmentsCounts";
            this.lblTotalAppointmentsCounts.Size = new System.Drawing.Size(38, 45);
            this.lblTotalAppointmentsCounts.TabIndex = 1;
            this.lblTotalAppointmentsCounts.Text = "0";
            // 
            // lblAppointments
            // 
            this.lblAppointments.AutoSize = true;
            this.lblAppointments.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAppointments.Location = new System.Drawing.Point(29, 4);
            this.lblAppointments.Name = "lblAppointments";
            this.lblAppointments.Size = new System.Drawing.Size(115, 17);
            this.lblAppointments.TabIndex = 0;
            this.lblAppointments.Text = "📅Appointments";
            // 
            // lstRecentActivity
            // 
            this.lstRecentActivity.FormattingEnabled = true;
            this.lstRecentActivity.HorizontalScrollbar = true;
            this.lstRecentActivity.Location = new System.Drawing.Point(35, 397);
            this.lstRecentActivity.Name = "lstRecentActivity";
            this.lstRecentActivity.Size = new System.Drawing.Size(887, 238);
            this.lstRecentActivity.TabIndex = 14;
            // 
            // lblRecentActivity
            // 
            this.lblRecentActivity.AutoSize = true;
            this.lblRecentActivity.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecentActivity.ForeColor = System.Drawing.Color.Teal;
            this.lblRecentActivity.Location = new System.Drawing.Point(30, 363);
            this.lblRecentActivity.Name = "lblRecentActivity";
            this.lblRecentActivity.Size = new System.Drawing.Size(143, 25);
            this.lblRecentActivity.TabIndex = 13;
            this.lblRecentActivity.Text = "Recent Activity";
            // 
            // pnlTotalPets
            // 
            this.pnlTotalPets.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(217)))), ((int)(((byte)(217)))));
            this.pnlTotalPets.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTotalPets.Controls.Add(this.lblTotalPetsCount);
            this.pnlTotalPets.Controls.Add(this.lblTotalPets);
            this.pnlTotalPets.Location = new System.Drawing.Point(35, 136);
            this.pnlTotalPets.Name = "pnlTotalPets";
            this.pnlTotalPets.Size = new System.Drawing.Size(170, 90);
            this.pnlTotalPets.TabIndex = 10;
            // 
            // lblTotalPetsCount
            // 
            this.lblTotalPetsCount.AutoSize = true;
            this.lblTotalPetsCount.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPetsCount.ForeColor = System.Drawing.Color.Teal;
            this.lblTotalPetsCount.Location = new System.Drawing.Point(65, 27);
            this.lblTotalPetsCount.Name = "lblTotalPetsCount";
            this.lblTotalPetsCount.Size = new System.Drawing.Size(38, 45);
            this.lblTotalPetsCount.TabIndex = 1;
            this.lblTotalPetsCount.Text = "0";
            // 
            // lblTotalPets
            // 
            this.lblTotalPets.AutoSize = true;
            this.lblTotalPets.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPets.Location = new System.Drawing.Point(34, 4);
            this.lblTotalPets.Name = "lblTotalPets";
            this.lblTotalPets.Size = new System.Drawing.Size(88, 17);
            this.lblTotalPets.TabIndex = 0;
            this.lblTotalPets.Text = "🐾Total Pets";
            // 
            // lblSubtitle2
            // 
            this.lblSubtitle2.AutoSize = true;
            this.lblSubtitle2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle2.ForeColor = System.Drawing.Color.Gray;
            this.lblSubtitle2.Location = new System.Drawing.Point(32, 67);
            this.lblSubtitle2.Name = "lblSubtitle2";
            this.lblSubtitle2.Size = new System.Drawing.Size(226, 17);
            this.lblSubtitle2.TabIndex = 9;
            this.lblSubtitle2.Text = "Veterinary Clinic Management System";
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(137)))), ((int)(((byte)(123)))));
            this.lblWelcome.Location = new System.Drawing.Point(20, 18);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(391, 50);
            this.lblWelcome.TabIndex = 8;
            this.lblWelcome.Text = "Welcome to MedPaw";
            // 
            // btnPetRecords
            // 
            this.btnPetRecords.BackColor = System.Drawing.Color.Transparent;
            this.btnPetRecords.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPetRecords.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPetRecords.ForeColor = System.Drawing.Color.White;
            this.btnPetRecords.Location = new System.Drawing.Point(0, 50);
            this.btnPetRecords.Name = "btnPetRecords";
            this.btnPetRecords.Size = new System.Drawing.Size(250, 50);
            this.btnPetRecords.TabIndex = 0;
            this.btnPetRecords.Text = "🐾 Pets";
            this.btnPetRecords.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPetRecords.UseVisualStyleBackColor = false;
            this.btnPetRecords.Click += new System.EventHandler(this.btnPetRecords_Click_1);
            // 
            // btnInventory
            // 
            this.btnInventory.BackColor = System.Drawing.Color.Transparent;
            this.btnInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInventory.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInventory.ForeColor = System.Drawing.Color.White;
            this.btnInventory.Location = new System.Drawing.Point(-1, 334);
            this.btnInventory.Name = "btnInventory";
            this.btnInventory.Size = new System.Drawing.Size(250, 50);
            this.btnInventory.TabIndex = 5;
            this.btnInventory.Text = "📦 Inventory";
            this.btnInventory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnInventory.UseVisualStyleBackColor = false;
            this.btnInventory.Click += new System.EventHandler(this.btnInventory_Click);
            // 
            // btnPayments
            // 
            this.btnPayments.BackColor = System.Drawing.Color.Transparent;
            this.btnPayments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPayments.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPayments.ForeColor = System.Drawing.Color.White;
            this.btnPayments.Location = new System.Drawing.Point(-1, 277);
            this.btnPayments.Name = "btnPayments";
            this.btnPayments.Size = new System.Drawing.Size(250, 50);
            this.btnPayments.TabIndex = 6;
            this.btnPayments.Text = "💰 Payments";
            this.btnPayments.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPayments.UseVisualStyleBackColor = false;
            this.btnPayments.Click += new System.EventHandler(this.btnPayments_Click);
            // 
            // btnAppointment
            // 
            this.btnAppointment.BackColor = System.Drawing.Color.Transparent;
            this.btnAppointment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAppointment.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAppointment.ForeColor = System.Drawing.Color.White;
            this.btnAppointment.Location = new System.Drawing.Point(0, 109);
            this.btnAppointment.Name = "btnAppointment";
            this.btnAppointment.Size = new System.Drawing.Size(250, 50);
            this.btnAppointment.TabIndex = 7;
            this.btnAppointment.Text = "📅 Appointment";
            this.btnAppointment.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAppointment.UseVisualStyleBackColor = false;
            this.btnAppointment.Click += new System.EventHandler(this.btnAppointment_Click);
            // 
            // btnConsultation
            // 
            this.btnConsultation.BackColor = System.Drawing.Color.Transparent;
            this.btnConsultation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConsultation.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConsultation.ForeColor = System.Drawing.Color.White;
            this.btnConsultation.Location = new System.Drawing.Point(0, 165);
            this.btnConsultation.Name = "btnConsultation";
            this.btnConsultation.Size = new System.Drawing.Size(250, 50);
            this.btnConsultation.TabIndex = 8;
            this.btnConsultation.Text = "🩺 Consultation";
            this.btnConsultation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnConsultation.UseVisualStyleBackColor = false;
            this.btnConsultation.Click += new System.EventHandler(this.btnConsultation_Click);
            // 
            // btnVaccination
            // 
            this.btnVaccination.BackColor = System.Drawing.Color.Transparent;
            this.btnVaccination.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVaccination.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVaccination.ForeColor = System.Drawing.Color.White;
            this.btnVaccination.Location = new System.Drawing.Point(-1, 221);
            this.btnVaccination.Name = "btnVaccination";
            this.btnVaccination.Size = new System.Drawing.Size(250, 50);
            this.btnVaccination.TabIndex = 9;
            this.btnVaccination.Text = "💉 Vaccination";
            this.btnVaccination.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnVaccination.UseVisualStyleBackColor = false;
            this.btnVaccination.Click += new System.EventHandler(this.btnVaccination_Click);
            // 
            // btnUsers
            // 
            this.btnUsers.BackColor = System.Drawing.Color.Transparent;
            this.btnUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUsers.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUsers.ForeColor = System.Drawing.Color.White;
            this.btnUsers.Location = new System.Drawing.Point(-1, 446);
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Size = new System.Drawing.Size(250, 50);
            this.btnUsers.TabIndex = 10;
            this.btnUsers.Text = "👥 Users";
            this.btnUsers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUsers.UseVisualStyleBackColor = false;
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);
            // 
            // btnLogOut
            // 
            this.btnLogOut.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLogOut.BackColor = System.Drawing.Color.Transparent;
            this.btnLogOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogOut.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogOut.ForeColor = System.Drawing.Color.White;
            this.btnLogOut.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogOut.Location = new System.Drawing.Point(0, 588);
            this.btnLogOut.Name = "btnLogOut";
            this.btnLogOut.Size = new System.Drawing.Size(250, 50);
            this.btnLogOut.TabIndex = 10;
            this.btnLogOut.Text = "🚪 Log Out";
            this.btnLogOut.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogOut.UseVisualStyleBackColor = false;
            this.btnLogOut.Click += new System.EventHandler(this.btnLogOut_Click);
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = System.Drawing.Color.Transparent;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(0, -6);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(250, 50);
            this.btnDashboard.TabIndex = 11;
            this.btnDashboard.Text = "🏠 Dashboard\n";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.Teal;
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.btnLogOut);
            this.pnlSidebar.Controls.Add(this.btnSales);
            this.pnlSidebar.Controls.Add(this.btnUsers);
            this.pnlSidebar.Controls.Add(this.btnVaccination);
            this.pnlSidebar.Controls.Add(this.btnConsultation);
            this.pnlSidebar.Controls.Add(this.btnAppointment);
            this.pnlSidebar.Controls.Add(this.btnPayments);
            this.pnlSidebar.Controls.Add(this.btnInventory);
            this.pnlSidebar.Controls.Add(this.btnPetRecords);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 93);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(250, 648);
            this.pnlSidebar.TabIndex = 1;
            // 
            // btnSales
            // 
            this.btnSales.BackColor = System.Drawing.Color.Transparent;
            this.btnSales.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSales.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSales.ForeColor = System.Drawing.Color.White;
            this.btnSales.Location = new System.Drawing.Point(0, 390);
            this.btnSales.Name = "btnSales";
            this.btnSales.Size = new System.Drawing.Size(250, 50);
            this.btnSales.TabIndex = 10;
            this.btnSales.Text = "$ Sales";
            this.btnSales.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSales.UseVisualStyleBackColor = false;
            this.btnSales.Click += new System.EventHandler(this.btnSales_Click);
            // 
            // DashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1184, 741);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "DashboardForm";
            this.Text = "MedPaw";
            this.Load += new System.EventHandler(this.DashboardForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.pnlDashboardHome.ResumeLayout(false);
            this.pnlDashboardHome.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlTotalPets.ResumeLayout(false);
            this.pnlTotalPets.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.BindingSource bindingSource1;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Button btnPetRecords;
        private System.Windows.Forms.Button btnInventory;
        private System.Windows.Forms.Button btnPayments;
        private System.Windows.Forms.Button btnAppointment;
        private System.Windows.Forms.Button btnConsultation;
        private System.Windows.Forms.Button btnVaccination;
        private System.Windows.Forms.Button btnUsers;
        private System.Windows.Forms.Button btnLogOut;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Button btnSales;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnlDashboardHome;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblTotalConsultationsCounts;
        private System.Windows.Forms.Label lblConsultations;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblTotalVaccinationsCounts;
        private System.Windows.Forms.Label lblVaccinations;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTotalAppointmentsCounts;
        private System.Windows.Forms.Label lblAppointments;
        private System.Windows.Forms.ListBox lstRecentActivity;
        private System.Windows.Forms.Label lblRecentActivity;
        private System.Windows.Forms.Panel pnlTotalPets;
        private System.Windows.Forms.Label lblTotalPetsCount;
        private System.Windows.Forms.Label lblTotalPets;
        private System.Windows.Forms.Label lblSubtitle2;
        private System.Windows.Forms.Label lblWelcome;
    }
}

