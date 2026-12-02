namespace PetCarePro
{
    partial class OwnersForm
    {
       
        private System.ComponentModel.IContainer components = null;

       
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

      
        private void InitializeComponent()
        {
            this.txtNaam = new System.Windows.Forms.TextBox();
            this.txtTel = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtAdres = new System.Windows.Forms.TextBox();
            this.btnAddOwner = new System.Windows.Forms.Button();
            this.gridOwners = new System.Windows.Forms.DataGridView();
            this.lblNaam = new System.Windows.Forms.Label();
            this.lblTel = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblAdres = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridOwners)).BeginInit();
            this.SuspendLayout();
           
            this.gridOwners.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridOwners.Location = new System.Drawing.Point(12, 12);
            this.gridOwners.Name = "gridOwners";
            this.gridOwners.Size = new System.Drawing.Size(760, 270);
            this.gridOwners.TabIndex = 6;
            this.gridOwners.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridOwners_CellContentClick);
           
            this.lblNaam.AutoSize = true;
            this.lblNaam.Location = new System.Drawing.Point(12, 300);
            this.lblNaam.Name = "lblNaam";
            this.lblNaam.Size = new System.Drawing.Size(35, 13);
            this.lblNaam.TabIndex = 10;
            this.lblNaam.Text = "Naam:";
            
            this.txtNaam.Location = new System.Drawing.Point(80, 297);
            this.txtNaam.Name = "txtNaam";
            this.txtNaam.Size = new System.Drawing.Size(180, 20);
            this.txtNaam.TabIndex = 1;
            this.txtNaam.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            
            this.lblTel.AutoSize = true;
            this.lblTel.Location = new System.Drawing.Point(12, 326);
            this.lblTel.Name = "lblTel";
            this.lblTel.Size = new System.Drawing.Size(55, 13);
            this.lblTel.TabIndex = 11;
            this.lblTel.Text = "Telefoon:";
          
            this.txtTel.Location = new System.Drawing.Point(80, 323);
            this.txtTel.Name = "txtTel";
            this.txtTel.Size = new System.Drawing.Size(180, 20);
            this.txtTel.TabIndex = 2;
          
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(12, 352);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(35, 13);
            this.lblEmail.TabIndex = 12;
            this.lblEmail.Text = "Email:";
         
            this.txtEmail.Location = new System.Drawing.Point(80, 349);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(180, 20);
            this.txtEmail.TabIndex = 3;
          
            this.lblAdres.AutoSize = true;
            this.lblAdres.Location = new System.Drawing.Point(12, 378);
            this.lblAdres.Name = "lblAdres";
            this.lblAdres.Size = new System.Drawing.Size(35, 13);
            this.lblAdres.TabIndex = 13;
            this.lblAdres.Text = "Adres:";
           
            this.txtAdres.Location = new System.Drawing.Point(80, 375);
            this.txtAdres.Name = "txtAdres";
            this.txtAdres.Size = new System.Drawing.Size(180, 20);
            this.txtAdres.TabIndex = 4;
           
            this.btnAddOwner.Location = new System.Drawing.Point(280, 335);
            this.btnAddOwner.Name = "btnAddOwner";
            this.btnAddOwner.Size = new System.Drawing.Size(110, 30);
            this.btnAddOwner.TabIndex = 5;
            this.btnAddOwner.Text = "Toevoegen";
            this.btnAddOwner.UseVisualStyleBackColor = true;
            this.btnAddOwner.Click += new System.EventHandler(this.btnAddOwner_Click);
            
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 420);
            this.Controls.Add(this.lblAdres);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.lblTel);
            this.Controls.Add(this.lblNaam);
            this.Controls.Add(this.gridOwners);
            this.Controls.Add(this.btnAddOwner);
            this.Controls.Add(this.txtAdres);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtTel);
            this.Controls.Add(this.txtNaam);
            this.Name = "OwnersForm";
            this.Text = "Eigenaren";
            this.Load += new System.EventHandler(this.OwnersForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridOwners)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtNaam;
        private System.Windows.Forms.TextBox txtTel;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtAdres;
        private System.Windows.Forms.Button btnAddOwner;
        private System.Windows.Forms.DataGridView gridOwners;
        private System.Windows.Forms.Label lblNaam;
        private System.Windows.Forms.Label lblTel;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblAdres;
    }
}
