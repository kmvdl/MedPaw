namespace VetClinicSystem.Forms
{
    partial class RegisterPetForm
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
            this.txtPetName = new System.Windows.Forms.Label();
            this.txtBreed = new System.Windows.Forms.Label();
            this.lblAge = new System.Windows.Forms.Label();
            this.lblOwner = new System.Windows.Forms.Label();
            this.txtContactNumber = new System.Windows.Forms.Label();
            this.btnRegisterPet = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.nudAge = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.panelRegisterPet = new System.Windows.Forms.Panel();
            this.cmbOwners = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.nudAge)).BeginInit();
            this.panelRegisterPet.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtPetName
            // 
            this.txtPetName.AutoSize = true;
            this.txtPetName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPetName.Location = new System.Drawing.Point(49, 80);
            this.txtPetName.Name = "txtPetName";
            this.txtPetName.Size = new System.Drawing.Size(80, 21);
            this.txtPetName.TabIndex = 1;
            this.txtPetName.Text = "Pet Name:";
            // 
            // txtBreed
            // 
            this.txtBreed.AutoSize = true;
            this.txtBreed.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBreed.Location = new System.Drawing.Point(49, 140);
            this.txtBreed.Name = "txtBreed";
            this.txtBreed.Size = new System.Drawing.Size(53, 21);
            this.txtBreed.TabIndex = 2;
            this.txtBreed.Text = "Breed:";
            // 
            // lblAge
            // 
            this.lblAge.AutoSize = true;
            this.lblAge.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAge.Location = new System.Drawing.Point(49, 200);
            this.lblAge.Name = "lblAge";
            this.lblAge.Size = new System.Drawing.Size(40, 21);
            this.lblAge.TabIndex = 3;
            this.lblAge.Text = "Age:";
            // 
            // lblOwner
            // 
            this.lblOwner.AutoSize = true;
            this.lblOwner.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOwner.Location = new System.Drawing.Point(49, 260);
            this.lblOwner.Name = "lblOwner";
            this.lblOwner.Size = new System.Drawing.Size(60, 21);
            this.lblOwner.TabIndex = 4;
            this.lblOwner.Text = "Owner:";
            // 
            // txtContactNumber
            // 
            this.txtContactNumber.AutoSize = true;
            this.txtContactNumber.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtContactNumber.Location = new System.Drawing.Point(49, 320);
            this.txtContactNumber.Name = "txtContactNumber";
            this.txtContactNumber.Size = new System.Drawing.Size(128, 21);
            this.txtContactNumber.TabIndex = 5;
            this.txtContactNumber.Text = "Contact Number:";
            // 
            // btnRegisterPet
            // 
            this.btnRegisterPet.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnRegisterPet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegisterPet.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegisterPet.ForeColor = System.Drawing.Color.White;
            this.btnRegisterPet.Location = new System.Drawing.Point(52, 390);
            this.btnRegisterPet.Name = "btnRegisterPet";
            this.btnRegisterPet.Size = new System.Drawing.Size(185, 42);
            this.btnRegisterPet.TabIndex = 6;
            this.btnRegisterPet.Text = "Register Pet\n";
            this.btnRegisterPet.UseVisualStyleBackColor = false;
            this.btnRegisterPet.Click += new System.EventHandler(this.btnRegisterPet_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(253, 390);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(191, 42);
            this.btnCancel.TabIndex = 7;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // textBox2
            // 
            this.textBox2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.textBox2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox2.ForeColor = System.Drawing.Color.White;
            this.textBox2.Location = new System.Drawing.Point(52, 108);
            this.textBox2.Multiline = true;
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(392, 25);
            this.textBox2.TabIndex = 9;
            // 
            // textBox3
            // 
            this.textBox3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.textBox3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox3.ForeColor = System.Drawing.Color.White;
            this.textBox3.Location = new System.Drawing.Point(52, 168);
            this.textBox3.Multiline = true;
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(392, 25);
            this.textBox3.TabIndex = 10;
            // 
            // textBox5
            // 
            this.textBox5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.textBox5.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox5.ForeColor = System.Drawing.Color.White;
            this.textBox5.Location = new System.Drawing.Point(54, 348);
            this.textBox5.Multiline = true;
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(392, 25);
            this.textBox5.TabIndex = 12;
            // 
            // nudAge
            // 
            this.nudAge.AutoSize = true;
            this.nudAge.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudAge.Location = new System.Drawing.Point(54, 228);
            this.nudAge.Name = "nudAge";
            this.nudAge.Size = new System.Drawing.Size(392, 25);
            this.nudAge.TabIndex = 14;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(136, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(237, 37);
            this.label1.TabIndex = 15;
            this.label1.Text = "Register New Pet";
            // 
            // panelRegisterPet
            // 
            this.panelRegisterPet.BackColor = System.Drawing.Color.White;
            this.panelRegisterPet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelRegisterPet.Controls.Add(this.cmbOwners);
            this.panelRegisterPet.Controls.Add(this.nudAge);
            this.panelRegisterPet.Controls.Add(this.btnCancel);
            this.panelRegisterPet.Controls.Add(this.textBox5);
            this.panelRegisterPet.Controls.Add(this.btnRegisterPet);
            this.panelRegisterPet.Controls.Add(this.label1);
            this.panelRegisterPet.Controls.Add(this.txtContactNumber);
            this.panelRegisterPet.Controls.Add(this.textBox3);
            this.panelRegisterPet.Controls.Add(this.lblOwner);
            this.panelRegisterPet.Controls.Add(this.txtPetName);
            this.panelRegisterPet.Controls.Add(this.textBox2);
            this.panelRegisterPet.Controls.Add(this.txtBreed);
            this.panelRegisterPet.Controls.Add(this.lblAge);
            this.panelRegisterPet.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panelRegisterPet.Location = new System.Drawing.Point(165, 25);
            this.panelRegisterPet.Name = "panelRegisterPet";
            this.panelRegisterPet.Size = new System.Drawing.Size(516, 464);
            this.panelRegisterPet.TabIndex = 16;
            // 
            // cmbOwners
            // 
            this.cmbOwners.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.cmbOwners.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbOwners.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbOwners.ForeColor = System.Drawing.Color.White;
            this.cmbOwners.FormattingEnabled = true;
            this.cmbOwners.Location = new System.Drawing.Point(54, 288);
            this.cmbOwners.Name = "cmbOwners";
            this.cmbOwners.Size = new System.Drawing.Size(392, 25);
            this.cmbOwners.TabIndex = 16;
            // 
            // RegisterPetForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Teal;
            this.ClientSize = new System.Drawing.Size(844, 501);
            this.Controls.Add(this.panelRegisterPet);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RegisterPetForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RegisterPetForm";
            this.Load += new System.EventHandler(this.RegisterPetForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudAge)).EndInit();
            this.panelRegisterPet.ResumeLayout(false);
            this.panelRegisterPet.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label txtPetName;
        private System.Windows.Forms.Label txtBreed;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.Label lblOwner;
        private System.Windows.Forms.Label txtContactNumber;
        private System.Windows.Forms.Button btnRegisterPet;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.NumericUpDown nudAge;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panelRegisterPet;
        private System.Windows.Forms.ComboBox cmbOwners;
    }
}