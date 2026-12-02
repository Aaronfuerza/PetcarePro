namespace PetCarePro
{
    partial class SelectAnimalForm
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
            this.gridAnimals = new System.Windows.Forms.DataGridView();
            this.btnSelect = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridAnimals)).BeginInit();
            this.SuspendLayout();
            // 
            // gridAnimals
            // 
            this.gridAnimals.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridAnimals.Location = new System.Drawing.Point(196, 12);
            this.gridAnimals.Name = "gridAnimals";
            this.gridAnimals.Size = new System.Drawing.Size(592, 150);
            this.gridAnimals.TabIndex = 0;
            this.gridAnimals.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridAnimals_CellContentClick);
            // 
            // btnSelect
            // 
            this.btnSelect.Location = new System.Drawing.Point(713, 168);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(75, 23);
            this.btnSelect.TabIndex = 1;
            this.btnSelect.Text = "Selecteer";
            this.btnSelect.UseVisualStyleBackColor = true;
            this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click_1);
            // 
            // SelectAnimalForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnSelect);
            this.Controls.Add(this.gridAnimals);
            this.Name = "SelectAnimalForm";
            this.Text = "SelectAnimalForm";
            this.Load += new System.EventHandler(this.SelectAnimalForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridAnimals)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView gridAnimals;
        private System.Windows.Forms.Button btnSelect;
    }
}