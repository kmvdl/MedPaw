namespace VetClinicSystem
{
    partial class PetRecordsControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.button1 = new System.Windows.Forms.Button();
            this.pnlGrid = new System.Windows.Forms.Panel();
            this.dgvPets = new System.Windows.Forms.DataGridView();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.btnDel = new System.Windows.Forms.Button();
            this.btnUpdatePet = new System.Windows.Forms.Button();
            this.btnMedicalHistory = new System.Windows.Forms.Button();
            this.txtSearchPet = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.lblTittle = new System.Windows.Forms.Label();
            this.btnRegisterPet = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPets)).BeginInit();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(299, 418);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(8, 10);
            this.button1.TabIndex = 4;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // pnlGrid
            // 
            this.pnlGrid.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlGrid.Controls.Add(this.dgvPets);
            this.pnlGrid.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGrid.Location = new System.Drawing.Point(0, 107);
            this.pnlGrid.Name = "pnlGrid";
            this.pnlGrid.Size = new System.Drawing.Size(1200, 320);
            this.pnlGrid.TabIndex = 5;
            // 
            // dgvPets
            // 
            this.dgvPets.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.dgvPets.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPets.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvPets.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.Teal;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvPets.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvPets.EnableHeadersVisualStyles = false;
            this.dgvPets.GridColor = System.Drawing.Color.Gray;
            this.dgvPets.Location = new System.Drawing.Point(0, 0);
            this.dgvPets.MultiSelect = false;
            this.dgvPets.Name = "dgvPets";
            this.dgvPets.ReadOnly = true;
            this.dgvPets.RowHeadersVisible = false;
            this.dgvPets.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPets.Size = new System.Drawing.Size(1200, 320);
            this.dgvPets.TabIndex = 7;
            this.dgvPets.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPets_RowEnter);
            // 
            // btnDel
            // 
            this.btnDel.BackColor = System.Drawing.Color.Teal;
            this.btnDel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDel.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDel.ForeColor = System.Drawing.Color.White;
            this.btnDel.Location = new System.Drawing.Point(372, 443);
            this.btnDel.Name = "btnDel";
            this.btnDel.Size = new System.Drawing.Size(180, 45);
            this.btnDel.TabIndex = 28;
            this.btnDel.Text = "Delete";
            this.btnDel.UseVisualStyleBackColor = false;
            this.btnDel.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdatePet
            // 
            this.btnUpdatePet.BackColor = System.Drawing.Color.Teal;
            this.btnUpdatePet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdatePet.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdatePet.ForeColor = System.Drawing.Color.White;
            this.btnUpdatePet.Location = new System.Drawing.Point(0, 443);
            this.btnUpdatePet.Name = "btnUpdatePet";
            this.btnUpdatePet.Size = new System.Drawing.Size(180, 45);
            this.btnUpdatePet.TabIndex = 26;
            this.btnUpdatePet.Text = "Update Pet Information\n";
            this.btnUpdatePet.UseVisualStyleBackColor = false;
            this.btnUpdatePet.Click += new System.EventHandler(this.btnUpdatePetInformation_Click);
            // 
            // btnMedicalHistory
            // 
            this.btnMedicalHistory.BackColor = System.Drawing.Color.Teal;
            this.btnMedicalHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMedicalHistory.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMedicalHistory.ForeColor = System.Drawing.Color.White;
            this.btnMedicalHistory.Location = new System.Drawing.Point(186, 443);
            this.btnMedicalHistory.Name = "btnMedicalHistory";
            this.btnMedicalHistory.Size = new System.Drawing.Size(180, 45);
            this.btnMedicalHistory.TabIndex = 27;
            this.btnMedicalHistory.Text = "View Medical History\n";
            this.btnMedicalHistory.UseVisualStyleBackColor = false;
            this.btnMedicalHistory.Click += new System.EventHandler(this.btnMedicalHistory_Click);
            // 
            // txtSearchPet
            // 
            this.txtSearchPet.AccessibleDescription = "";
            this.txtSearchPet.AccessibleName = "";
            this.txtSearchPet.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchPet.Location = new System.Drawing.Point(10, 66);
            this.txtSearchPet.Multiline = true;
            this.txtSearchPet.Name = "txtSearchPet";
            this.txtSearchPet.Size = new System.Drawing.Size(400, 35);
            this.txtSearchPet.TabIndex = 1;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.Teal;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(419, 66);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(90, 35);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(6, 37);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(191, 21);
            this.label2.TabIndex = 12;
            this.label2.Text = "Search Pet Name or Pet ID";
            // 
            // lblTittle
            // 
            this.lblTittle.AutoSize = true;
            this.lblTittle.BackColor = System.Drawing.Color.Transparent;
            this.lblTittle.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTittle.ForeColor = System.Drawing.Color.Teal;
            this.lblTittle.Location = new System.Drawing.Point(3, 0);
            this.lblTittle.Name = "lblTittle";
            this.lblTittle.Size = new System.Drawing.Size(168, 37);
            this.lblTittle.TabIndex = 0;
            this.lblTittle.Text = "Pet Records";
            // 
            // btnRegisterPet
            // 
            this.btnRegisterPet.BackColor = System.Drawing.Color.Teal;
            this.btnRegisterPet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegisterPet.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegisterPet.ForeColor = System.Drawing.Color.White;
            this.btnRegisterPet.Location = new System.Drawing.Point(515, 66);
            this.btnRegisterPet.Name = "btnRegisterPet";
            this.btnRegisterPet.Size = new System.Drawing.Size(180, 35);
            this.btnRegisterPet.TabIndex = 11;
            this.btnRegisterPet.Text = "Register new Pet";
            this.btnRegisterPet.UseVisualStyleBackColor = false;
            this.btnRegisterPet.Click += new System.EventHandler(this.btnRegisterPet_Click);
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.btnRegisterPet);
            this.pnlHeader.Controls.Add(this.lblTittle);
            this.pnlHeader.Controls.Add(this.label2);
            this.pnlHeader.Controls.Add(this.btnSearch);
            this.pnlHeader.Controls.Add(this.txtSearchPet);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1200, 107);
            this.pnlHeader.TabIndex = 13;
            // 
            // PetRecordsControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.btnDel);
            this.Controls.Add(this.btnUpdatePet);
            this.Controls.Add(this.btnMedicalHistory);
            this.Controls.Add(this.pnlGrid);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.pnlHeader);
            this.Location = new System.Drawing.Point(210, 0);
            this.Name = "PetRecordsControl";
            this.Size = new System.Drawing.Size(1200, 780);
            this.Load += new System.EventHandler(this.PetRecordsControl_Load);
            this.pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPets)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Panel pnlGrid;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.DataGridView dgvPets;
        private System.Windows.Forms.Button btnDel;
        private System.Windows.Forms.Button btnUpdatePet;
        private System.Windows.Forms.Button btnMedicalHistory;
        private System.Windows.Forms.TextBox txtSearchPet;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblTittle;
        private System.Windows.Forms.Button btnRegisterPet;
        private System.Windows.Forms.Panel pnlHeader;
    }
}
