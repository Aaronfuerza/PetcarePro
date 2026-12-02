using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PetCarePro
{
    public partial class AnimalsForm : Form
    {
        
        private int? geselecteerdDierId = null;

        public AnimalsForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            StartPosition = FormStartPosition.CenterScreen;
            BouwScherm();
        }

        private void BouwScherm()
        {
            var inhoud = Theme.Pagina(this, "", "Dieren", "Beheer alle dieren");

            var kaart = new Theme.Kaart();
            Theme.Stapel(kaart, Theme.Titel("Gegevens dier"));
            Theme.Veld(kaart, "Naam", txtNaam);
            Theme.Veld(kaart, "Soort", txtSoort);
            Theme.Veld(kaart, "Ras", txtRas);
            Theme.Veld(kaart, "Leeftijd", txtLeeftijd);
            Theme.Veld(kaart, "Opmerking", txtOpmerking);
            Theme.StijlKnop(btnAdd, Theme.Knop.Primair);
            btnLinkOwner.Text = "Koppel eigenaar";
            Theme.Rij(kaart, btnAdd, btnUpdate);
            Theme.Rij(kaart, btnLinkOwner, btnDelete);

            // smalle tabel: telefoon en e-mail staan al op het eigenarenscherm
            gridAnimals.DataBindingComplete += (s, e) =>
            {
                gridAnimals.Columns["Telefoon"].Visible = false;
                gridAnimals.Columns["Email"].Visible = false;
                gridAnimals.Columns["Naam"].FillWeight = 150;
                gridAnimals.Columns["EigenaarNaam"].FillWeight = 150;
            };
            inhoud.Controls.Add(Theme.GridKaart(gridAnimals));
            inhoud.Controls.Add(Theme.Zijkolom(kaart, 320, DockStyle.Right));
        }

        private void AnimalsForm_Load(object sender, EventArgs e)
        {
      
            LaadDieren();
        }

      
        private void LaadDieren()
        {
            gridAnimals.DataSource = Db.GetAnimalsWithOwner();
            gridAnimals.ReadOnly = true;
            gridAnimals.AllowUserToAddRows = false;
            gridAnimals.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridAnimals.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

    
        private void gridAnimals_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow rij = gridAnimals.Rows[e.RowIndex];

    
            geselecteerdDierId = Convert.ToInt32(rij.Cells["AnimalId"].Value);

  
            txtNaam.Text = rij.Cells["Naam"].Value?.ToString();
            txtSoort.Text = rij.Cells["Soort"].Value?.ToString();
            txtRas.Text = rij.Cells["Ras"].Value?.ToString();
            txtLeeftijd.Text = rij.Cells["Leeftijd"].Value?.ToString();
            txtOpmerking.Text = rij.Cells["Opmerking"].Value?.ToString();
        }

     
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string naam = txtNaam.Text.Trim();
            string soort = txtSoort.Text.Trim();
            string ras = txtRas.Text.Trim();
            string opmerking = txtOpmerking.Text.Trim();

     
            if (naam == "" || soort == "")
            {
                MessageBox.Show("Vul minimaal de naam en soort in.");
                return;
            }

       
            int leeftijd = 0;
            int.TryParse(txtLeeftijd.Text, out leeftijd);

            try
            {
                Db.AddAnimal(naam, soort, ras, leeftijd, opmerking);

                txtNaam.Clear();
                txtSoort.Clear();
                txtRas.Clear();
                txtLeeftijd.Clear();
                txtOpmerking.Clear();

                LaadDieren();
                MessageBox.Show("Dier toegevoegd!");
            }
            catch (Exception fout)
            {
                MessageBox.Show("Er ging iets mis: " + fout.Message);
            }
        }

     
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (geselecteerdDierId == null)
            {
                MessageBox.Show("Klik eerst op een dier in de lijst.");
                return;
            }

            string naam = txtNaam.Text.Trim();
            string soort = txtSoort.Text.Trim();
            string ras = txtRas.Text.Trim();
            string opmerking = txtOpmerking.Text.Trim();

            if (naam == "" || soort == "")
            {
                MessageBox.Show("Vul minimaal de naam en soort in.");
                return;
            }

            int leeftijd = 0;
            int.TryParse(txtLeeftijd.Text, out leeftijd);

            Db.UpdateAnimal(geselecteerdDierId.Value, naam, soort, ras, leeftijd, opmerking);
            LaadDieren();
            MessageBox.Show("Dier bijgewerkt!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (gridAnimals.CurrentRow == null)
            {
                MessageBox.Show("Selecteer eerst een dier in de lijst.");
                return;
            }

            int dierId = Convert.ToInt32(gridAnimals.CurrentRow.Cells["AnimalId"].Value);

          
            DialogResult antwoord = MessageBox.Show(
                "Weet je zeker dat je dit dier wilt verwijderen?",
                "Bevestigen",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (antwoord != DialogResult.Yes)
                return;

            try
            {
                Db.DeleteAnimal(dierId);
                LaadDieren();
            }
            catch (Exception fout)
            {
                MessageBox.Show("Verwijderen mislukt: " + fout.Message);
            }
        }

      
        private void gridAnimals_CellContentClick_2(object sender, DataGridViewCellEventArgs e) { }
        private void panelBottom_Paint(object sender, PaintEventArgs e) { }
        private void btnDelete_Click_1(object sender, EventArgs e) { btnDelete_Click(sender, e); }
        private void btnAdd_Click_1(object sender, EventArgs e) { btnAdd_Click(sender, e); }
        private void lblOpmerking_Click(object sender, EventArgs e) { }
        private void lblLeeftijd_Click(object sender, EventArgs e) { }
        private void lblRas_Click(object sender, EventArgs e) { }
        private void lblSoort_Click(object sender, EventArgs e) { }
        private void lblNaam_Click_1(object sender, EventArgs e) { }
        private void txtOpmerking_TextChanged(object sender, EventArgs e) { }
        private void txtLeeftijd_TextChanged(object sender, EventArgs e) { }
        private void txtRas_TextChanged(object sender, EventArgs e) { }
        private void txtSoort_TextChanged(object sender, EventArgs e) { }
        private void txtNaam_TextChanged(object sender, EventArgs e) { }

      
        private void btnLinkOwner_Click(object sender, EventArgs e)
        {
            if (gridAnimals.CurrentRow == null)
            {
                MessageBox.Show("Selecteer eerst een dier.");
                return;
            }

            int dierId = Convert.ToInt32(gridAnimals.CurrentRow.Cells["AnimalId"].Value);

            SelectOwnerForm kiesEigenaar = new SelectOwnerForm();

            if (kiesEigenaar.ShowDialog() != DialogResult.OK)
                return;

            Db.LinkOwnerToAnimal(dierId, kiesEigenaar.SelectedOwnerId);
            LaadDieren();
            MessageBox.Show("Eigenaar gekoppeld!");
        }
    }
}

