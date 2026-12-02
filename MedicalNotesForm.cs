using System;
using System.Data;
using System.Windows.Forms;

namespace PetCarePro
{
    public partial class MedicalNotesForm : Form
    {
  
        private int dierId;

        public MedicalNotesForm(int animalId)
        {
            InitializeComponent();
            Theme.Apply(this);
            dierId = animalId;
            BouwScherm();
        }

        private void BouwScherm()
        {
            string naam = "";
            foreach (DataRow rij in Db.GetAnimals().Select("AnimalId = " + dierId))
                naam = rij["Naam"].ToString();
            var inhoud = Theme.Pagina(this, "", "Medische notitie", "Nieuwe notitie voor " + naam);

            var gegevens = new Theme.Kaart();
            Theme.Stapel(gegevens, Theme.Titel("Gegevens"));
            Theme.Veld(gegevens, "Datum", dtpDatum);
            Theme.Veld(gegevens, "Type", txtType);
            Theme.Veld(gegevens, "Follow-up", txtFollowUp);
            Theme.Veld(gegevens, "Medicatie", txtMedicatie);
            Theme.Veld(gegevens, "Dierenarts", txtVet);

            var notitie = new Theme.Kaart { Dock = DockStyle.Fill };
            var vak = Theme.Invoer(txtNotitie);
            vak.Dock = DockStyle.Fill;
            txtNotitie.AccessibleName = "Notitie";
            var titel = Theme.Titel("Notitie");
            titel.Dock = DockStyle.Top;
            btnSave.Width = 160;
            btnSave.Dock = DockStyle.Right;
            Theme.StijlKnop(btnSave, Theme.Knop.Primair);
            var onder = new Panel { Dock = DockStyle.Bottom, Height = 54, Padding = new Padding(0, 14, 0, 0) };
            onder.Controls.Add(btnSave);
            notitie.Controls.Add(vak);
            notitie.Controls.Add(onder);
            notitie.Controls.Add(titel);

            inhoud.Controls.Add(notitie);
            inhoud.Controls.Add(Theme.Zijkolom(gegevens, 320, DockStyle.Left));
        }

        private void MedicalNotesForm_Load(object sender, EventArgs e)
        {
           
            LaadNotities();
        }

        
        private void LaadNotities()
        {
            
        }

       
        private void btnSave_Click(object sender, EventArgs e)
        {
            string type = txtType.Text.Trim();
            string notitie = txtNotitie.Text.Trim();
            string medicatie = txtMedicatie.Text.Trim();
            string dierenarts = txtVet.Text.Trim();
            string followUp = txtFollowUp.Text.Trim();

            
            if (notitie == "")
            {
                MessageBox.Show("Vul minimaal een notitie in.");
                return;
            }

            try
            {
                Db.AddMedicalNote(dierId, dtpDatum.Value.Date, type, notitie, medicatie, dierenarts, followUp);

           
                txtType.Clear();
                txtNotitie.Clear();
                txtMedicatie.Clear();
                txtVet.Clear();
                txtFollowUp.Clear();

                MessageBox.Show("Notitie opgeslagen!");
            }
            catch (Exception fout)
            {
                MessageBox.Show("Er ging iets mis: " + fout.Message);
            }
        }




















       
        private void dtpDatum_ValueChanged(object sender, EventArgs e) { }
        private void Type_Click(object sender, EventArgs e) { }
        private void txtType_TextChanged(object sender, EventArgs e) { }
        private void Notitie_Click(object sender, EventArgs e) { }
        private void txtNotitie_TextChanged(object sender, EventArgs e) { }
        private void Medicatie_Click(object sender, EventArgs e) { }
        private void Vet_Click(object sender, EventArgs e) { }
        private void Follow_up_Click(object sender, EventArgs e) { }
        private void txtMedicatie_TextChanged(object sender, EventArgs e) { }
        private void txtVet_TextChanged(object sender, EventArgs e) { }
        private void txtFollowUp_TextChanged(object sender, EventArgs e) { }
    }
}
