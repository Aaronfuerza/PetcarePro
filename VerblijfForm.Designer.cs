namespace PetCarePro
{
    partial class VerblijfForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabInplannen = new System.Windows.Forms.TabPage();
            this.tabKalender = new System.Windows.Forms.TabPage();

            // ── Tab 1 controls ──
            this.lblGekozenDier = new System.Windows.Forms.Label();
            this.btnKiesDier = new System.Windows.Forms.Button();
            this.lblInchecken = new System.Windows.Forms.Label();
            this.dtpInchecken = new System.Windows.Forms.DateTimePicker();
            this.lblUitchecken = new System.Windows.Forms.Label();
            this.dtpUitchecken = new System.Windows.Forms.DateTimePicker();
            this.lblNotitie = new System.Windows.Forms.Label();
            this.txtNotitie = new System.Windows.Forms.TextBox();
            this.btnInplannen = new System.Windows.Forms.Button();
            this.gridVerblijven = new System.Windows.Forms.DataGridView();
            this.btnVerwijder = new System.Windows.Forms.Button();

            // ── Tab 2 controls ──
            this.calendar = new System.Windows.Forms.MonthCalendar();
            this.lblKalenderDatum = new System.Windows.Forms.Label();
            this.lblAantalAanwezig = new System.Windows.Forms.Label();
            this.gridKalender = new System.Windows.Forms.DataGridView();

            this.tabControl.SuspendLayout();
            this.tabInplannen.SuspendLayout();
            this.tabKalender.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridVerblijven)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridKalender)).BeginInit();
            this.SuspendLayout();

            // ── tabControl ──
            this.tabControl.Controls.Add(this.tabInplannen);
            this.tabControl.Controls.Add(this.tabKalender);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(900, 600);
            this.tabControl.TabIndex = 0;

            // ── tabInplannen ──
            this.tabInplannen.Controls.Add(this.gridVerblijven);
            this.tabInplannen.Controls.Add(this.btnVerwijder);
            this.tabInplannen.Controls.Add(this.btnInplannen);
            this.tabInplannen.Controls.Add(this.txtNotitie);
            this.tabInplannen.Controls.Add(this.lblNotitie);
            this.tabInplannen.Controls.Add(this.dtpUitchecken);
            this.tabInplannen.Controls.Add(this.lblUitchecken);
            this.tabInplannen.Controls.Add(this.dtpInchecken);
            this.tabInplannen.Controls.Add(this.lblInchecken);
            this.tabInplannen.Controls.Add(this.btnKiesDier);
            this.tabInplannen.Controls.Add(this.lblGekozenDier);
            this.tabInplannen.Location = new System.Drawing.Point(4, 22);
            this.tabInplannen.Name = "tabInplannen";
            this.tabInplannen.Padding = new System.Windows.Forms.Padding(3);
            this.tabInplannen.Size = new System.Drawing.Size(892, 574);
            this.tabInplannen.TabIndex = 0;
            this.tabInplannen.Text = "Verblijven inplannen";
            this.tabInplannen.UseVisualStyleBackColor = true;

            // ── lblGekozenDier ──
            this.lblGekozenDier.AutoSize = true;
            this.lblGekozenDier.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblGekozenDier.Location = new System.Drawing.Point(10, 15);
            this.lblGekozenDier.Name = "lblGekozenDier";
            this.lblGekozenDier.Size = new System.Drawing.Size(160, 15);
            this.lblGekozenDier.TabIndex = 0;
            this.lblGekozenDier.Text = "Dier: (geen geselecteerd)";

            // ── btnKiesDier ──
            this.btnKiesDier.Location = new System.Drawing.Point(10, 35);
            this.btnKiesDier.Name = "btnKiesDier";
            this.btnKiesDier.Size = new System.Drawing.Size(130, 26);
            this.btnKiesDier.TabIndex = 1;
            this.btnKiesDier.Text = "Kies dier...";
            this.btnKiesDier.UseVisualStyleBackColor = true;
            this.btnKiesDier.Click += new System.EventHandler(this.btnKiesDier_Click);

            // ── lblInchecken ──
            this.lblInchecken.AutoSize = true;
            this.lblInchecken.Location = new System.Drawing.Point(10, 75);
            this.lblInchecken.Name = "lblInchecken";
            this.lblInchecken.Size = new System.Drawing.Size(60, 13);
            this.lblInchecken.TabIndex = 2;
            this.lblInchecken.Text = "Inchecken:";

            // ── dtpInchecken ──
            this.dtpInchecken.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpInchecken.Location = new System.Drawing.Point(90, 72);
            this.dtpInchecken.Name = "dtpInchecken";
            this.dtpInchecken.Size = new System.Drawing.Size(120, 20);
            this.dtpInchecken.TabIndex = 3;
            this.dtpInchecken.Value = System.DateTime.Today;

            // ── lblUitchecken ──
            this.lblUitchecken.AutoSize = true;
            this.lblUitchecken.Location = new System.Drawing.Point(10, 103);
            this.lblUitchecken.Name = "lblUitchecken";
            this.lblUitchecken.Size = new System.Drawing.Size(65, 13);
            this.lblUitchecken.TabIndex = 4;
            this.lblUitchecken.Text = "Uitchecken:";

            // ── dtpUitchecken ──
            this.dtpUitchecken.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpUitchecken.Location = new System.Drawing.Point(90, 100);
            this.dtpUitchecken.Name = "dtpUitchecken";
            this.dtpUitchecken.Size = new System.Drawing.Size(120, 20);
            this.dtpUitchecken.TabIndex = 5;
            this.dtpUitchecken.Value = System.DateTime.Today.AddDays(1);

            // ── lblNotitie ──
            this.lblNotitie.AutoSize = true;
            this.lblNotitie.Location = new System.Drawing.Point(10, 131);
            this.lblNotitie.Name = "lblNotitie";
            this.lblNotitie.Size = new System.Drawing.Size(43, 13);
            this.lblNotitie.TabIndex = 6;
            this.lblNotitie.Text = "Notitie:";

            // ── txtNotitie ──
            this.txtNotitie.Location = new System.Drawing.Point(90, 128);
            this.txtNotitie.Name = "txtNotitie";
            this.txtNotitie.Size = new System.Drawing.Size(250, 20);
            this.txtNotitie.TabIndex = 7;

            // ── btnInplannen ──
            this.btnInplannen.Location = new System.Drawing.Point(10, 160);
            this.btnInplannen.Name = "btnInplannen";
            this.btnInplannen.Size = new System.Drawing.Size(130, 28);
            this.btnInplannen.TabIndex = 8;
            this.btnInplannen.Text = "Inplannen";
            this.btnInplannen.UseVisualStyleBackColor = true;
            this.btnInplannen.Click += new System.EventHandler(this.btnInplannen_Click);

            // ── gridVerblijven ──
            this.gridVerblijven.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridVerblijven.Location = new System.Drawing.Point(10, 205);
            this.gridVerblijven.Name = "gridVerblijven";
            this.gridVerblijven.Size = new System.Drawing.Size(870, 320);
            this.gridVerblijven.TabIndex = 9;

            // ── btnVerwijder ──
            this.btnVerwijder.Location = new System.Drawing.Point(160, 160);
            this.btnVerwijder.Name = "btnVerwijder";
            this.btnVerwijder.Size = new System.Drawing.Size(130, 28);
            this.btnVerwijder.TabIndex = 10;
            this.btnVerwijder.Text = "Verwijderen";
            this.btnVerwijder.UseVisualStyleBackColor = true;
            this.btnVerwijder.Click += new System.EventHandler(this.btnVerwijder_Click);

            // ── tabKalender ──
            this.tabKalender.Controls.Add(this.gridKalender);
            this.tabKalender.Controls.Add(this.lblAantalAanwezig);
            this.tabKalender.Controls.Add(this.lblKalenderDatum);
            this.tabKalender.Controls.Add(this.calendar);
            this.tabKalender.Location = new System.Drawing.Point(4, 22);
            this.tabKalender.Name = "tabKalender";
            this.tabKalender.Padding = new System.Windows.Forms.Padding(3);
            this.tabKalender.Size = new System.Drawing.Size(892, 574);
            this.tabKalender.TabIndex = 1;
            this.tabKalender.Text = "Kalenderweergave";
            this.tabKalender.UseVisualStyleBackColor = true;

            // ── calendar ──
            this.calendar.Location = new System.Drawing.Point(10, 10);
            this.calendar.Name = "calendar";
            this.calendar.TabIndex = 0;

            // ── lblKalenderDatum ──
            this.lblKalenderDatum.AutoSize = true;
            this.lblKalenderDatum.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblKalenderDatum.Location = new System.Drawing.Point(220, 10);
            this.lblKalenderDatum.Name = "lblKalenderDatum";
            this.lblKalenderDatum.Size = new System.Drawing.Size(200, 17);
            this.lblKalenderDatum.TabIndex = 1;
            this.lblKalenderDatum.Text = "Aanwezig op: (selecteer datum)";

            // ── lblAantalAanwezig ──
            this.lblAantalAanwezig.AutoSize = true;
            this.lblAantalAanwezig.Location = new System.Drawing.Point(220, 35);
            this.lblAantalAanwezig.Name = "lblAantalAanwezig";
            this.lblAantalAanwezig.Size = new System.Drawing.Size(100, 13);
            this.lblAantalAanwezig.TabIndex = 2;
            this.lblAantalAanwezig.Text = "";

            // ── gridKalender ──
            this.gridKalender.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridKalender.Location = new System.Drawing.Point(220, 60);
            this.gridKalender.Name = "gridKalender";
            this.gridKalender.Size = new System.Drawing.Size(660, 490);
            this.gridKalender.TabIndex = 3;

            // ── VerblijfForm ──
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.tabControl);
            this.Name = "VerblijfForm";
            this.Text = "Verblijfsplanning";
            this.Load += new System.EventHandler(this.VerblijfForm_Load);

            this.tabControl.ResumeLayout(false);
            this.tabInplannen.ResumeLayout(false);
            this.tabInplannen.PerformLayout();
            this.tabKalender.ResumeLayout(false);
            this.tabKalender.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridVerblijven)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridKalender)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabInplannen;
        private System.Windows.Forms.TabPage tabKalender;

        // Tab 1
        private System.Windows.Forms.Label lblGekozenDier;
        private System.Windows.Forms.Button btnKiesDier;
        private System.Windows.Forms.Label lblInchecken;
        private System.Windows.Forms.DateTimePicker dtpInchecken;
        private System.Windows.Forms.Label lblUitchecken;
        private System.Windows.Forms.DateTimePicker dtpUitchecken;
        private System.Windows.Forms.Label lblNotitie;
        private System.Windows.Forms.TextBox txtNotitie;
        private System.Windows.Forms.Button btnInplannen;
        private System.Windows.Forms.DataGridView gridVerblijven;
        private System.Windows.Forms.Button btnVerwijder;

        // Tab 2
        private System.Windows.Forms.MonthCalendar calendar;
        private System.Windows.Forms.Label lblKalenderDatum;
        private System.Windows.Forms.Label lblAantalAanwezig;
        private System.Windows.Forms.DataGridView gridKalender;
    }
}
