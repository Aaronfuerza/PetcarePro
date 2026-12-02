namespace PetCarePro
{
    partial class AnimalsForm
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
            this.panelTop = new System.Windows.Forms.Panel();
            this.gridAnimals = new System.Windows.Forms.DataGridView();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.lblNaam = new System.Windows.Forms.Label();
            this.txtNaam = new System.Windows.Forms.TextBox();
            this.lblSoort = new System.Windows.Forms.Label();
            this.txtSoort = new System.Windows.Forms.TextBox();
            this.lblRas = new System.Windows.Forms.Label();
            this.txtRas = new System.Windows.Forms.TextBox();
            this.lblLeeftijd = new System.Windows.Forms.Label();
            this.txtLeeftijd = new System.Windows.Forms.TextBox();
            this.lblOpmerking = new System.Windows.Forms.Label();
            this.txtOpmerking = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnLinkOwner = new System.Windows.Forms.Button();
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridAnimals)).BeginInit();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();

            // panelTop - bovenste gedeelte met het grid
            this.panelTop.Controls.Add(this.gridAnimals);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.TabIndex = 15;

            // gridAnimals - vult het hele panelTop
            this.gridAnimals.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridAnimals.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridAnimals.Location = new System.Drawing.Point(0, 0);
            this.gridAnimals.Name = "gridAnimals";
            this.gridAnimals.TabIndex = 15;
            this.gridAnimals.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridAnimals_CellClick_1);
            this.gridAnimals.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridAnimals_CellContentClick_2);

            // panelBottom - onderste gedeelte met de invoervelden
            this.panelBottom.Controls.Add(this.btnLinkOwner);
            this.panelBottom.Controls.Add(this.btnDelete);
            this.panelBottom.Controls.Add(this.btnUpdate);
            this.panelBottom.Controls.Add(this.btnAdd);
            this.panelBottom.Controls.Add(this.lblOpmerking);
            this.panelBottom.Controls.Add(this.txtOpmerking);
            this.panelBottom.Controls.Add(this.lblLeeftijd);
            this.panelBottom.Controls.Add(this.txtLeeftijd);
            this.panelBottom.Controls.Add(this.lblRas);
            this.panelBottom.Controls.Add(this.txtRas);
            this.panelBottom.Controls.Add(this.lblSoort);
            this.panelBottom.Controls.Add(this.txtSoort);
            this.panelBottom.Controls.Add(this.lblNaam);
            this.panelBottom.Controls.Add(this.txtNaam);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Height = 180;
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.TabIndex = 16;
            this.panelBottom.Paint += new System.Windows.Forms.PaintEventHandler(this.panelBottom_Paint);

            // lblNaam
            this.lblNaam.AutoSize = true;
            this.lblNaam.Location = new System.Drawing.Point(12, 15);
            this.lblNaam.Name = "lblNaam";
            this.lblNaam.Text = "Naam:";
            this.lblNaam.TabIndex = 0;
            this.lblNaam.Click += new System.EventHandler(this.lblNaam_Click_1);

            // txtNaam
            this.txtNaam.Location = new System.Drawing.Point(90, 12);
            this.txtNaam.Name = "txtNaam";
            this.txtNaam.Size = new System.Drawing.Size(160, 20);
            this.txtNaam.TabIndex = 1;
            this.txtNaam.TextChanged += new System.EventHandler(this.txtNaam_TextChanged);

            // lblSoort
            this.lblSoort.AutoSize = true;
            this.lblSoort.Location = new System.Drawing.Point(12, 45);
            this.lblSoort.Name = "lblSoort";
            this.lblSoort.Text = "Soort:";
            this.lblSoort.TabIndex = 2;
            this.lblSoort.Click += new System.EventHandler(this.lblSoort_Click);

            // txtSoort
            this.txtSoort.Location = new System.Drawing.Point(90, 42);
            this.txtSoort.Name = "txtSoort";
            this.txtSoort.Size = new System.Drawing.Size(160, 20);
            this.txtSoort.TabIndex = 3;
            this.txtSoort.TextChanged += new System.EventHandler(this.txtSoort_TextChanged);

            // lblRas
            this.lblRas.AutoSize = true;
            this.lblRas.Location = new System.Drawing.Point(12, 75);
            this.lblRas.Name = "lblRas";
            this.lblRas.Text = "Ras:";
            this.lblRas.TabIndex = 4;
            this.lblRas.Click += new System.EventHandler(this.lblRas_Click);

            // txtRas
            this.txtRas.Location = new System.Drawing.Point(90, 72);
            this.txtRas.Name = "txtRas";
            this.txtRas.Size = new System.Drawing.Size(160, 20);
            this.txtRas.TabIndex = 5;
            this.txtRas.TextChanged += new System.EventHandler(this.txtRas_TextChanged);

            // lblLeeftijd
            this.lblLeeftijd.AutoSize = true;
            this.lblLeeftijd.Location = new System.Drawing.Point(12, 105);
            this.lblLeeftijd.Name = "lblLeeftijd";
            this.lblLeeftijd.Text = "Leeftijd:";
            this.lblLeeftijd.TabIndex = 6;
            this.lblLeeftijd.Click += new System.EventHandler(this.lblLeeftijd_Click);

            // txtLeeftijd
            this.txtLeeftijd.Location = new System.Drawing.Point(90, 102);
            this.txtLeeftijd.Name = "txtLeeftijd";
            this.txtLeeftijd.Size = new System.Drawing.Size(80, 20);
            this.txtLeeftijd.TabIndex = 7;
            this.txtLeeftijd.TextChanged += new System.EventHandler(this.txtLeeftijd_TextChanged);

            // lblOpmerking
            this.lblOpmerking.AutoSize = true;
            this.lblOpmerking.Location = new System.Drawing.Point(12, 135);
            this.lblOpmerking.Name = "lblOpmerking";
            this.lblOpmerking.Text = "Opmerking:";
            this.lblOpmerking.TabIndex = 8;
            this.lblOpmerking.Click += new System.EventHandler(this.lblOpmerking_Click);

            // txtOpmerking
            this.txtOpmerking.Location = new System.Drawing.Point(90, 132);
            this.txtOpmerking.Name = "txtOpmerking";
            this.txtOpmerking.Size = new System.Drawing.Size(160, 20);
            this.txtOpmerking.TabIndex = 9;
            this.txtOpmerking.TextChanged += new System.EventHandler(this.txtOpmerking_TextChanged);

            // btnAdd
            this.btnAdd.Location = new System.Drawing.Point(280, 12);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 28);
            this.btnAdd.TabIndex = 10;
            this.btnAdd.Text = "Toevoegen";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click_1);

            // btnUpdate
            this.btnUpdate.Location = new System.Drawing.Point(280, 50);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(100, 28);
            this.btnUpdate.TabIndex = 11;
            this.btnUpdate.Text = "Wijzigen";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            // btnDelete
            this.btnDelete.Location = new System.Drawing.Point(280, 88);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 28);
            this.btnDelete.TabIndex = 12;
            this.btnDelete.Text = "Verwijderen";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click_1);

            // btnLinkOwner
            this.btnLinkOwner.Location = new System.Drawing.Point(280, 126);
            this.btnLinkOwner.Name = "btnLinkOwner";
            this.btnLinkOwner.Size = new System.Drawing.Size(120, 28);
            this.btnLinkOwner.TabIndex = 13;
            this.btnLinkOwner.Text = "Koppel Eigenaar";
            this.btnLinkOwner.UseVisualStyleBackColor = true;
            this.btnLinkOwner.Click += new System.EventHandler(this.btnLinkOwner_Click);

            // AnimalsForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.panelBottom);
            this.Name = "AnimalsForm";
            this.Text = "Dieren";
            this.Load += new System.EventHandler(this.AnimalsForm_Load);
            this.panelTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridAnimals)).EndInit();
            this.panelBottom.ResumeLayout(false);
            this.panelBottom.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.DataGridView gridAnimals;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Label lblNaam;
        private System.Windows.Forms.TextBox txtNaam;
        private System.Windows.Forms.Label lblSoort;
        private System.Windows.Forms.TextBox txtSoort;
        private System.Windows.Forms.Label lblRas;
        private System.Windows.Forms.TextBox txtRas;
        private System.Windows.Forms.Label lblLeeftijd;
        private System.Windows.Forms.TextBox txtLeeftijd;
        private System.Windows.Forms.Label lblOpmerking;
        private System.Windows.Forms.TextBox txtOpmerking;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnLinkOwner;
    }
}
