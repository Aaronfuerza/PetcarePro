using System;
using System.Windows.Forms;

namespace PetCarePro
{
    public partial class OwnersForm : Form
    {
        public OwnersForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            BouwScherm();
        }

        private void BouwScherm()
        {
            var inhoud = Theme.Pagina(this, "", "Eigenaren", "Beheer alle eigenaren");

            var kaart = new Theme.Kaart();
            Theme.Stapel(kaart, Theme.Titel("Nieuwe eigenaar"));
            Theme.Veld(kaart, "Naam", txtNaam);
            Theme.Veld(kaart, "Telefoon", txtTel);
            Theme.Veld(kaart, "E-mail", txtEmail);
            Theme.Veld(kaart, "Adres", txtAdres);
            Theme.StijlKnop(btnAddOwner, Theme.Knop.Primair);
            Theme.Rij(kaart, btnAddOwner);
            var btnDeleteOwner = new Button { Text = "Verwijderen" };
            Theme.StijlKnop(btnDeleteOwner, Theme.Knop.Gevaar);
            btnDeleteOwner.Click += btnDeleteOwner_Click;
            Theme.Rij(kaart, btnDeleteOwner);

            inhoud.Controls.Add(Theme.GridKaart(gridOwners));
            inhoud.Controls.Add(Theme.Zijkolom(kaart, 320, DockStyle.Right));
        }

        private void OwnersForm_Load(object sender, EventArgs e)
        {
           
            LaadEigenaren();
        }

        
        private void LaadEigenaren()
        {
            gridOwners.DataSource = Db.GetOwners();
            gridOwners.ReadOnly = true;
            gridOwners.AllowUserToAddRows = false;
            gridOwners.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridOwners.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnAddOwner_Click(object sender, EventArgs e)
        {
            string naam = txtNaam.Text.Trim();
            string telefoon = txtTel.Text.Trim();
            string email = txtEmail.Text.Trim();
            string adres = txtAdres.Text.Trim();

     
            if (naam == "")
            {
                MessageBox.Show("Vul de naam van de eigenaar in.");
                return;
            }

            try
            {
                Db.AddOwner(naam, telefoon, email, adres);

                txtNaam.Clear();
                txtTel.Clear();
                txtEmail.Clear();
                txtAdres.Clear();

                LaadEigenaren();
                MessageBox.Show("Eigenaar toegevoegd!");
            }
            catch (Exception fout)
            {
                MessageBox.Show("Er ging iets mis: " + fout.Message);
            }
        }

   
        private void btnDeleteOwner_Click(object sender, EventArgs e)
        {
            if (gridOwners.CurrentRow == null)
            {
                MessageBox.Show("Selecteer eerst een eigenaar in de lijst.");
                return;
            }

            int eigenaarId = Convert.ToInt32(gridOwners.CurrentRow.Cells["OwnerId"].Value);
            string naam = gridOwners.CurrentRow.Cells["Naam"].Value.ToString();

            DialogResult antwoord = MessageBox.Show(
                "Weet je zeker dat je " + naam + " wilt verwijderen? Gekoppelde dieren blijven bestaan, zonder eigenaar.",
                "Bevestigen",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (antwoord != DialogResult.Yes)
                return;

            try
            {
                Db.DeleteOwner(eigenaarId);
                LaadEigenaren();
            }
            catch (Exception fout)
            {
                MessageBox.Show("Verwijderen mislukt: " + fout.Message);
            }
        }

        private void gridOwners_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
    }
}
