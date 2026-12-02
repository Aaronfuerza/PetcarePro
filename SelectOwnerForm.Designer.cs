namespace PetCarePro
{
    partial class SelectOwnerForm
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

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.gridOwners = new System.Windows.Forms.DataGridView();
            this.btnSelect = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gridOwners)).BeginInit();
            this.SuspendLayout();
            // 
            // gridOwners
            // 
            this.gridOwners.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridOwners.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridOwners.Location = new System.Drawing.Point(0, 0);
            this.gridOwners.Name = "gridOwners";
            this.gridOwners.Size = new System.Drawing.Size(584, 361);
            this.gridOwners.TabIndex = 0;
            // 
            // btnSelect
            // 
            this.btnSelect.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnSelect.Location = new System.Drawing.Point(0, 361);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(584, 30);
            this.btnSelect.TabIndex = 1;
            this.btnSelect.Text = "Selecteren";
            this.btnSelect.UseVisualStyleBackColor = true;
            this.btnSelect.Click += new System.EventHandler(this.button1_Click);
            // 
            // SelectOwnerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 391);
            this.Controls.Add(this.btnSelect);
            this.Controls.Add(this.gridOwners);
            this.Name = "SelectOwnerForm";
            this.Text = "Selecteer Eigenaar";
            this.Load += new System.EventHandler(this.SelectOwnerForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridOwners)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView gridOwners;
        private System.Windows.Forms.Button btnSelect;
    }
}