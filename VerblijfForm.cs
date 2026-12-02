using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PetCarePro
{
    public partial class VerblijfForm : Form
    {
        // Hier bewaren we het gekozen dier
        private int? geselecteerdDierId = null;
        private string geselecteerdDierNaam = "";

        public VerblijfForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            StartPosition = FormStartPosition.CenterScreen;
            BouwScherm();
        }

        // de oude tabbladen zijn vervangen door twee knoppen rechtsboven
        private void BouwScherm()
        {
            var knopInplannen = new Button { Text = "Inplannen", Dock = DockStyle.Left, Width = 126 };
            var knopKalender = new Button { Text = "Kalender", Dock = DockStyle.Fill };
            var keuze = new Theme.Kaart { Width = 260, Padding = new Padding(4), Straal = 10 };
            Theme.StijlKnop(knopInplannen, Theme.Knop.Secundair);
            Theme.StijlKnop(knopKalender, Theme.Knop.Secundair);
            keuze.Controls.Add(knopKalender);
            keuze.Controls.Add(knopInplannen);

            var inhoud = Theme.Pagina(this, "", "Verblijven", "Plan en bekijk verblijven", keuze);

            // weergave 1: inplannen
            var inplannen = new Panel { Dock = DockStyle.Fill };
            var kaart = new Theme.Kaart();
            Theme.Stapel(kaart, Theme.Titel("Nieuw verblijf"));
            lblGekozenDier.AutoSize = false;
            lblGekozenDier.AutoEllipsis = true;
            lblGekozenDier.Height = 28;
            lblGekozenDier.Font = new Font("Segoe UI Semibold", 10F);
            Theme.Stapel(kaart, lblGekozenDier);
            btnKiesDier.Text = "Kies dier...";
            Theme.Rij(kaart, btnKiesDier);
            Theme.Ruimte(kaart, 8);
            Theme.Veld(kaart, "Inchecken", dtpInchecken);
            Theme.Veld(kaart, "Uitchecken", dtpUitchecken);
            Theme.Veld(kaart, "Notitie", txtNotitie);
            Theme.StijlKnop(btnInplannen, Theme.Knop.Primair);
            Theme.Rij(kaart, btnInplannen);
            Theme.Rij(kaart, btnVerwijder);
            inplannen.Controls.Add(Theme.GridKaart(gridVerblijven));
            inplannen.Controls.Add(Theme.Zijkolom(kaart, 320, DockStyle.Right));

            // weergave 2: kalender
            var kalender = new Panel { Dock = DockStyle.Fill, Visible = false };
            var links = new Theme.Kaart();
            Theme.DonkereKalender(calendar);
            calendar.MaxSelectionCount = 1;
            calendar.Location = new Point(16, 16);
            links.Controls.Add(calendar);
            var rechts = new Theme.Kaart { Dock = DockStyle.Fill, Padding = new Padding(1, 12, 1, 12) };
            var kop = new Panel { Dock = DockStyle.Top, Height = 66, Padding = new Padding(15, 0, 15, 0) };
            foreach (var label in new[] { lblKalenderDatum, lblAantalAanwezig })
            {
                label.AutoSize = false;
                label.Height = 26;
                Theme.Stapel(kop, label);
            }
            lblKalenderDatum.Font = new Font("Segoe UI Semibold", 12.5F);
            gridKalender.Dock = DockStyle.Fill;
            rechts.Controls.Add(gridKalender);
            rechts.Controls.Add(kop);
            kalender.Controls.Add(rechts);
            var kolom = Theme.Zijkolom(links, 290, DockStyle.Left);
            kalender.Controls.Add(kolom);
            // de kalender bepaalt zelf zijn grootte (hangt af van lettertype en schaal)
            calendar.SizeChanged += (s, e) => kolom.Width = calendar.Width + 48;

            inhoud.Controls.Add(inplannen);
            inhoud.Controls.Add(kalender);

            Action<bool> toon = toonKalender =>
            {
                kalender.Visible = toonKalender;
                inplannen.Visible = !toonKalender;
                Theme.StijlKnop(knopInplannen, toonKalender ? Theme.Kaartkleur : Theme.Achtergrond, Theme.Achtergrond, Theme.Tekst);
                Theme.StijlKnop(knopKalender, toonKalender ? Theme.Achtergrond : Theme.Kaartkleur, Theme.Achtergrond, Theme.Tekst);
            };
            knopInplannen.Click += (s, e) => toon(false);
            knopKalender.Click += (s, e) => { toon(true); LaadKalender(calendar.SelectionStart); };
            toon(false);
        }

        private void VerblijfForm_Load(object sender, EventArgs e)
        {
            // Laad de verblijven en stel de kalender in
            LaadVerblijven();
            calendar.DateChanged += Calendar_DateChanged;
            LaadKalender(DateTime.Today);
        }

        // Knop: Kies een dier voor het verblijf
        private void btnKiesDier_Click(object sender, EventArgs e)
        {
            SelectAnimalForm kiesDier = new SelectAnimalForm();

            if (kiesDier.ShowDialog() != DialogResult.OK)
                return;

            geselecteerdDierId = kiesDier.SelectedAnimalId;

            // Naam van het dier opzoeken
            DataTable dieren = Db.GetAnimals();
            foreach (DataRow rij in dieren.Rows)
            {
                if (Convert.ToInt32(rij["AnimalId"]) == geselecteerdDierId)
                {
                    geselecteerdDierNaam = rij["Naam"].ToString();
                    break;
                }
            }

            lblGekozenDier.Text = "Dier: " + geselecteerdDierNaam;
        }

        // Knop: Verblijf inplannen
        private void btnInplannen_Click(object sender, EventArgs e)
        {
            if (geselecteerdDierId == null)
            {
                MessageBox.Show("Kies eerst een dier.");
                return;
            }

            DateTime inchecken = dtpInchecken.Value.Date;
            DateTime uitchecken = dtpUitchecken.Value.Date;

            // Uitcheckdatum moet na de incheckdatum zijn
            if (uitchecken < inchecken)
            {
                MessageBox.Show("De uitcheckdatum moet na de incheckdatum liggen.");
                return;
            }

            try
            {
                Db.AddVerblijf(geselecteerdDierId.Value, inchecken, uitchecken, txtNotitie.Text.Trim());

                // Alles resetten
                geselecteerdDierId = null;
                geselecteerdDierNaam = "";
                lblGekozenDier.Text = "Dier: (geen geselecteerd)";
                txtNotitie.Clear();

                LaadVerblijven();
                MessageBox.Show("Verblijf ingepland!");
            }
            catch (Exception fout)
            {
                MessageBox.Show("Er ging iets mis: " + fout.Message);
            }
        }

        // Knop: Verblijf verwijderen
        private void btnVerwijder_Click(object sender, EventArgs e)
        {
            if (gridVerblijven.CurrentRow == null)
            {
                MessageBox.Show("Selecteer eerst een verblijf.");
                return;
            }

            int verblijfId = Convert.ToInt32(gridVerblijven.CurrentRow.Cells["VerblijfId"].Value);

            DialogResult antwoord = MessageBox.Show(
                "Weet je zeker dat je dit verblijf wilt verwijderen?",
                "Bevestigen",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (antwoord != DialogResult.Yes)
                return;

            Db.DeleteVerblijf(verblijfId);
            LaadVerblijven();
        }

        // Laad alle verblijven in het grid
        private void LaadVerblijven()
        {
            DataTable verblijven = Db.GetVerblijven();
            VoegStatusToe(verblijven);
            gridVerblijven.DataSource = verblijven;
            gridVerblijven.ReadOnly = true;
            gridVerblijven.AllowUserToAddRows = false;
            gridVerblijven.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridVerblijven.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // Gepland, Actief of Afgelopen, afgeleid van de in- en uitcheckdatum
        private static void VoegStatusToe(DataTable tabel)
        {
            string vandaag = DateTime.Today.ToString("yyyy-MM-dd");
            tabel.Columns.Add("Status", typeof(string)).SetOrdinal(3);
            foreach (DataRow rij in tabel.Rows)
            {
                if (string.CompareOrdinal(rij["Inchecken"].ToString(), vandaag) > 0)
                    rij["Status"] = "Gepland";
                else if (string.CompareOrdinal(rij["Uitchecken"].ToString(), vandaag) < 0)
                    rij["Status"] = "Afgelopen";
                else
                    rij["Status"] = "Actief";
            }
        }

        // Als de gebruiker een andere datum kiest in de kalender
        private void Calendar_DateChanged(object sender, DateRangeEventArgs e)
        {
            LaadKalender(e.Start);
        }

        // Laad de dieren die aanwezig zijn op de gekozen datum
        private void LaadKalender(DateTime datum)
        {
            lblKalenderDatum.Text = "Aanwezig op: " + datum.ToString("dd-MM-yyyy");

            DataTable aanwezig = Db.GetVerblijvenOpDatum(datum);
            gridKalender.DataSource = aanwezig;
            gridKalender.ReadOnly = true;
            gridKalender.AllowUserToAddRows = false;
            gridKalender.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridKalender.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (aanwezig.Rows.Count == 0)
                lblAantalAanwezig.Text = "Geen dieren aanwezig op deze datum.";
            else
                lblAantalAanwezig.Text = aanwezig.Rows.Count + " dier(en) aanwezig.";
        }
    }
}
