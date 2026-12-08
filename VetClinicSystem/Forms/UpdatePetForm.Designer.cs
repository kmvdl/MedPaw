namespace VetClinicSystem.Forms
{
    partial class UpdatePetForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.nudAge = new System.Windows.Forms.NumericUpDown();
            this.txtContactNum = new System.Windows.Forms.TextBox();
            this.txtOwnerName = new System.Windows.Forms.TextBox();
            this.txtBreed = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnUpdatePet = new System.Windows.Forms.Button();
            this.txtContactNumber = new System.Windows.Forms.Label();
            this.label = new System.Windows.Forms.Label();
            this.lblAge = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtPetName = new System.Windows.Forms.Label();
            this.panelUpdatePet = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.nudAge)).BeginInit();
            this.panelUpdatePet.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(165, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(186, 45);
            this.label1.TabIndex = 30;
            this.label1.Text = "Update Pet";
            // 
            // nudAge
            // 
            this.nudAge.AutoSize = true;
            this.nudAge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.nudAge.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudAge.ForeColor = System.Drawing.Color.White;
            this.nudAge.Location = new System.Drawing.Point(62, 201);
            this.nudAge.Name = "nudAge";
            this.nudAge.Size = new System.Drawing.Size(392, 25);
            this.nudAge.TabIndex = 29;
            // 
            // txtContactNum
            // 
            this.txtContactNum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtContactNum.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtContactNum.ForeColor = System.Drawing.Color.White;
            this.txtContactNum.Location = new System.Drawing.Point(62, 310);
            this.txtContactNum.Multiline = true;
            this.txtContactNum.Name = "txtContactNum";
            this.txtContactNum.Size = new System.Drawing.Size(392, 25);
            this.txtContactNum.TabIndex = 28;
            // 
            // txtOwnerName
            // 
            this.txtOwnerName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtOwnerName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOwnerName.ForeColor = System.Drawing.Color.White;
            this.txtOwnerName.Location = new System.Drawing.Point(62, 254);
            this.txtOwnerName.Multiline = true;
            this.txtOwnerName.Name = "txtOwnerName";
            this.txtOwnerName.Size = new System.Drawing.Size(392, 25);
            this.txtOwnerName.TabIndex = 27;
            // 
            // txtBreed
            // 
            this.txtBreed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtBreed.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBreed.ForeColor = System.Drawing.Color.White;
            this.txtBreed.Location = new System.Drawing.Point(62, 149);
            this.txtBreed.Multiline = true;
            this.txtBreed.Name = "txtBreed";
            this.txtBreed.Size = new System.Drawing.Size(392, 25);
            this.txtBreed.TabIndex = 26;
            // 
            // txtName
            // 
            this.txtName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName.ForeColor = System.Drawing.Color.White;
            this.txtName.Location = new System.Drawing.Point(62, 100);
            this.txtName.Multiline = true;
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(392, 25);
            this.txtName.TabIndex = 25;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Gray;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(251, 341);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(203, 35);
            this.btnCancel.TabIndex = 23;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnUpdatePet
            // 
            this.btnUpdatePet.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnUpdatePet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdatePet.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdatePet.ForeColor = System.Drawing.Color.White;
            this.btnUpdatePet.Location = new System.Drawing.Point(62, 341);
            this.btnUpdatePet.Name = "btnUpdatePet";
            this.btnUpdatePet.Size = new System.Drawing.Size(183, 35);
            this.btnUpdatePet.TabIndex = 22;
            this.btnUpdatePet.Text = "Update Pet\n";
            this.btnUpdatePet.UseVisualStyleBackColor = false;
            this.btnUpdatePet.Click += new System.EventHandler(this.btnUpdatePet_Click);
            // 
            // txtContactNumber
            // 
            this.txtContactNumber.AutoSize = true;
            this.txtContactNumber.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtContactNumber.Location = new System.Drawing.Point(58, 286);
            this.txtContactNumber.Name = "txtContactNumber";
            this.txtContactNumber.Size = new System.Drawing.Size(136, 21);
            this.txtContactNumber.TabIndex = 21;
            this.txtContactNumber.Text = "Contact Number *";
            // 
            // label
            // 
            this.label.AutoSize = true;
            this.label.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label.Location = new System.Drawing.Point(58, 229);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(114, 21);
            this.label.TabIndex = 20;
            this.label.Text = "Owner Name *";
            // 
            // lblAge
            // 
            this.lblAge.AutoSize = true;
            this.lblAge.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAge.Location = new System.Drawing.Point(58, 177);
            this.lblAge.Name = "lblAge";
            this.lblAge.Size = new System.Drawing.Size(48, 21);
            this.lblAge.TabIndex = 19;
            this.lblAge.Text = "Age *";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(58, 128);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 21);
            this.label2.TabIndex = 18;
            this.label2.Text = "Breed *";
            // 
            // txtPetName
            // 
            this.txtPetName.AutoSize = true;
            this.txtPetName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPetName.Location = new System.Drawing.Point(58, 78);
            this.txtPetName.Name = "txtPetName";
            this.txtPetName.Size = new System.Drawing.Size(88, 21);
            this.txtPetName.TabIndex = 17;
            this.txtPetName.Text = "Pet Name *";
            // 
            // panelUpdatePet
            // 
            this.panelUpdatePet.BackColor = System.Drawing.Color.White;
            this.panelUpdatePet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelUpdatePet.Controls.Add(this.txtContactNum);
            this.panelUpdatePet.Controls.Add(this.nudAge);
            this.panelUpdatePet.Controls.Add(this.txtOwnerName);
            this.panelUpdatePet.Controls.Add(this.label1);
            this.panelUpdatePet.Controls.Add(this.txtPetName);
            this.panelUpdatePet.Controls.Add(this.txtBreed);
            this.panelUpdatePet.Controls.Add(this.label2);
            this.panelUpdatePet.Controls.Add(this.txtName);
            this.panelUpdatePet.Controls.Add(this.lblAge);
            this.panelUpdatePet.Controls.Add(this.label);
            this.panelUpdatePet.Controls.Add(this.btnUpdatePet);
            this.panelUpdatePet.Controls.Add(this.btnCancel);
            this.panelUpdatePet.Controls.Add(this.txtContactNumber);
            this.panelUpdatePet.Location = new System.Drawing.Point(166, 21);
            this.panelUpdatePet.Name = "panelUpdatePet";
            this.panelUpdatePet.Size = new System.Drawing.Size(529, 457);
            this.panelUpdatePet.TabIndex = 31;
            // 
            // UpdatePetForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Teal;
            this.ClientSize = new System.Drawing.Size(844, 501);
            this.Controls.Add(this.panelUpdatePet);
            this.Name = "UpdatePetForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UpdatePetForm";
            this.Load += new System.EventHandler(this.UpdatePetForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudAge)).EndInit();
            this.panelUpdatePet.ResumeLayout(false);
            this.panelUpdatePet.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nudAge;
        private System.Windows.Forms.TextBox txtContactNum;
        private System.Windows.Forms.TextBox txtOwnerName;
        private System.Windows.Forms.TextBox txtBreed;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnUpdatePet;
        private System.Windows.Forms.Label txtContactNumber;
        private System.Windows.Forms.Label label;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label txtPetName;
        private System.Windows.Forms.Panel panelUpdatePet;
    }
}