namespace PetCarePro
{
    partial class MedicalNotesForm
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
            this.dtpDatum = new System.Windows.Forms.DateTimePicker();
            this.Type = new System.Windows.Forms.Label();
            this.txtType = new System.Windows.Forms.TextBox();
            this.Notitie = new System.Windows.Forms.Label();
            this.txtNotitie = new System.Windows.Forms.TextBox();
            this.Medicatie = new System.Windows.Forms.Label();
            this.Vet = new System.Windows.Forms.Label();
            this.Follow_up = new System.Windows.Forms.Label();
            this.txtMedicatie = new System.Windows.Forms.TextBox();
            this.txtVet = new System.Windows.Forms.TextBox();
            this.txtFollowUp = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // dtpDatum
            // 
            this.dtpDatum.Location = new System.Drawing.Point(7, 127);
            this.dtpDatum.Name = "dtpDatum";
            this.dtpDatum.Size = new System.Drawing.Size(200, 20);
            this.dtpDatum.TabIndex = 1;
            this.dtpDatum.ValueChanged += new System.EventHandler(this.dtpDatum_ValueChanged);
            // 
            // Type
            // 
            this.Type.AutoSize = true;
            this.Type.Location = new System.Drawing.Point(5, 160);
            this.Type.Name = "Type";
            this.Type.Size = new System.Drawing.Size(31, 13);
            this.Type.TabIndex = 2;
            this.Type.Text = "Type";
            this.Type.Click += new System.EventHandler(this.Type_Click);
            // 
            // txtType
            // 
            this.txtType.Location = new System.Drawing.Point(57, 153);
            this.txtType.Name = "txtType";
            this.txtType.Size = new System.Drawing.Size(100, 20);
            this.txtType.TabIndex = 3;
            this.txtType.TextChanged += new System.EventHandler(this.txtType_TextChanged);
            // 
            // Notitie
            // 
            this.Notitie.AutoSize = true;
            this.Notitie.Location = new System.Drawing.Point(4, 265);
            this.Notitie.Name = "Notitie";
            this.Notitie.Size = new System.Drawing.Size(37, 13);
            this.Notitie.TabIndex = 4;
            this.Notitie.Text = "Notitie";
            this.Notitie.Click += new System.EventHandler(this.Notitie_Click);
            // 
            // txtNotitie
            // 
            this.txtNotitie.Location = new System.Drawing.Point(57, 258);
            this.txtNotitie.Multiline = true;
            this.txtNotitie.Name = "txtNotitie";
            this.txtNotitie.Size = new System.Drawing.Size(278, 187);
            this.txtNotitie.TabIndex = 5;
            this.txtNotitie.TextChanged += new System.EventHandler(this.txtNotitie_TextChanged);
            // 
            // Medicatie
            // 
            this.Medicatie.AutoSize = true;
            this.Medicatie.Location = new System.Drawing.Point(4, 212);
            this.Medicatie.Name = "Medicatie";
            this.Medicatie.Size = new System.Drawing.Size(53, 13);
            this.Medicatie.TabIndex = 6;
            this.Medicatie.Text = "Medicatie";
            this.Medicatie.Click += new System.EventHandler(this.Medicatie_Click);
            // 
            // Vet
            // 
            this.Vet.AutoSize = true;
            this.Vet.Location = new System.Drawing.Point(5, 238);
            this.Vet.Name = "Vet";
            this.Vet.Size = new System.Drawing.Size(23, 13);
            this.Vet.TabIndex = 7;
            this.Vet.Text = "Vet";
            this.Vet.Click += new System.EventHandler(this.Vet_Click);
            // 
            // Follow_up
            // 
            this.Follow_up.AutoSize = true;
            this.Follow_up.Location = new System.Drawing.Point(5, 182);
            this.Follow_up.Name = "Follow_up";
            this.Follow_up.Size = new System.Drawing.Size(52, 13);
            this.Follow_up.TabIndex = 8;
            this.Follow_up.Text = "Follow up";
            this.Follow_up.Click += new System.EventHandler(this.Follow_up_Click);
            // 
            // txtMedicatie
            // 
            this.txtMedicatie.Location = new System.Drawing.Point(57, 205);
            this.txtMedicatie.Name = "txtMedicatie";
            this.txtMedicatie.Size = new System.Drawing.Size(100, 20);
            this.txtMedicatie.TabIndex = 9;
            this.txtMedicatie.TextChanged += new System.EventHandler(this.txtMedicatie_TextChanged);
            // 
            // txtVet
            // 
            this.txtVet.Location = new System.Drawing.Point(57, 231);
            this.txtVet.Name = "txtVet";
            this.txtVet.Size = new System.Drawing.Size(100, 20);
            this.txtVet.TabIndex = 10;
            this.txtVet.TextChanged += new System.EventHandler(this.txtVet_TextChanged);
            // 
            // txtFollowUp
            // 
            this.txtFollowUp.Location = new System.Drawing.Point(57, 179);
            this.txtFollowUp.Name = "txtFollowUp";
            this.txtFollowUp.Size = new System.Drawing.Size(100, 20);
            this.txtFollowUp.TabIndex = 11;
            this.txtFollowUp.TextChanged += new System.EventHandler(this.txtFollowUp_TextChanged);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(341, 255);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 12;
            this.btnSave.Text = "Opslaan";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // MedicalNotesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtFollowUp);
            this.Controls.Add(this.txtVet);
            this.Controls.Add(this.txtMedicatie);
            this.Controls.Add(this.Follow_up);
            this.Controls.Add(this.Vet);
            this.Controls.Add(this.Medicatie);
            this.Controls.Add(this.txtNotitie);
            this.Controls.Add(this.Notitie);
            this.Controls.Add(this.txtType);
            this.Controls.Add(this.Type);
            this.Controls.Add(this.dtpDatum);
            this.Name = "MedicalNotesForm";
            this.Text = "MedicalNotesForm";
            this.Load += new System.EventHandler(this.MedicalNotesForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtpDatum;
        private System.Windows.Forms.Label Type;
        private System.Windows.Forms.TextBox txtType;
        private System.Windows.Forms.Label Notitie;
        private System.Windows.Forms.TextBox txtNotitie;
        private System.Windows.Forms.Label Medicatie;
        private System.Windows.Forms.Label Vet;
        private System.Windows.Forms.Label Follow_up;
        private System.Windows.Forms.TextBox txtMedicatie;
        private System.Windows.Forms.TextBox txtVet;
        private System.Windows.Forms.TextBox txtFollowUp;
        private System.Windows.Forms.Button btnSave;
    }
}