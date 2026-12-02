namespace PetCarePro
{
    partial class MainForm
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
            this.panelNav = new System.Windows.Forms.Panel();
            this.btnMedical = new System.Windows.Forms.Button();
            this.btnAnimals = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.panelContent = new System.Windows.Forms.Panel();
            this.btnOwners = new System.Windows.Forms.Button();
            this.btnVerblijven = new System.Windows.Forms.Button();
            this.panelNav.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelNav
            // 
            this.panelNav.BackColor = System.Drawing.Color.Gray;
            this.panelNav.Controls.Add(this.btnVerblijven);
            this.panelNav.Controls.Add(this.btnOwners);
            this.panelNav.Controls.Add(this.btnMedical);
            this.panelNav.Controls.Add(this.btnAnimals);
            this.panelNav.Controls.Add(this.btnLogout);
            this.panelNav.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelNav.Location = new System.Drawing.Point(0, 0);
            this.panelNav.MaximumSize = new System.Drawing.Size(180, 0);
            this.panelNav.MinimumSize = new System.Drawing.Size(180, 0);
            this.panelNav.Name = "panelNav";
            this.panelNav.Size = new System.Drawing.Size(180, 450);
            this.panelNav.TabIndex = 1;
            this.panelNav.Paint += new System.Windows.Forms.PaintEventHandler(this.panelNav_Paint);
            // 
            // btnMedical
            // 
            this.btnMedical.Location = new System.Drawing.Point(0, 41);
            this.btnMedical.Name = "btnMedical";
            this.btnMedical.Size = new System.Drawing.Size(180, 23);
            this.btnMedical.TabIndex = 10;
            this.btnMedical.Text = "Medisch";
            this.btnMedical.UseVisualStyleBackColor = true;
            this.btnMedical.Click += new System.EventHandler(this.btnMedical_Click);
            // 
            // btnAnimals
            // 
            this.btnAnimals.Location = new System.Drawing.Point(0, 12);
            this.btnAnimals.Name = "btnAnimals";
            this.btnAnimals.Size = new System.Drawing.Size(180, 23);
            this.btnAnimals.TabIndex = 9;
            this.btnAnimals.Text = "Dieren";
            this.btnAnimals.UseVisualStyleBackColor = true;
            this.btnAnimals.Click += new System.EventHandler(this.btnAnimals_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLogout.Location = new System.Drawing.Point(0, 427);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(180, 23);
            this.btnLogout.TabIndex = 1;
            this.btnLogout.Text = "Log out";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // panelContent - vult de rest van het scherm naast de navigatie
            // 
            this.panelContent.BackColor = System.Drawing.Color.White;
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(180, 0);
            this.panelContent.Name = "panelContent";
            this.panelContent.TabIndex = 2;
            this.panelContent.Paint += new System.Windows.Forms.PaintEventHandler(this.panelContent_Paint);
            // 
            // btnOwners
            // 
            this.btnOwners.Location = new System.Drawing.Point(0, 70);
            this.btnOwners.Name = "btnOwners";
            this.btnOwners.Size = new System.Drawing.Size(180, 23);
            this.btnOwners.TabIndex = 11;
            this.btnOwners.Text = "Eigenaar";
            this.btnOwners.UseVisualStyleBackColor = true;
            this.btnOwners.Click += new System.EventHandler(this.btnOwners_Click);
            // 
            // btnVerblijven
            // 
            this.btnVerblijven.Location = new System.Drawing.Point(0, 99);
            this.btnVerblijven.Name = "btnVerblijven";
            this.btnVerblijven.Size = new System.Drawing.Size(180, 23);
            this.btnVerblijven.TabIndex = 12;
            this.btnVerblijven.Text = "Verblijven";
            this.btnVerblijven.UseVisualStyleBackColor = true;
            this.btnVerblijven.Click += new System.EventHandler(this.btnVerblijven_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelNav);
            this.Name = "MainForm";
            this.Text = "Form1";
            this.panelNav.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panelNav;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnAnimals;
        private System.Windows.Forms.Button btnMedical;
        private System.Windows.Forms.Button btnOwners;
        private System.Windows.Forms.Button btnVerblijven;
    }
}

