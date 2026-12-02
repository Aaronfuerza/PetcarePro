using System;
using System.Windows.Forms;

namespace PetCarePro
{
    public partial class SelectAnimalForm : Form
    {
        
        public int SelectedAnimalId { get; private set; }

        public SelectAnimalForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            BouwScherm();
        }

        private void BouwScherm()
        {
            Text = "PetCarePro";
            ClientSize = new System.Drawing.Size(760, 500);
            var inhoud = Theme.Pagina(this, "\uEB51", "Kies een dier", "Selecteer een dier uit de lijst");

            btnSelect.Text = "Selecteren";
            btnSelect.Width = 160;
            btnSelect.Dock = DockStyle.Right;
            Theme.StijlKnop(btnSelect, Theme.Knop.Primair);
            var onder = new Panel { Dock = DockStyle.Bottom, Height = 54, Padding = new Padding(0, 14, 0, 0) };
            onder.Controls.Add(btnSelect);

            inhoud.Controls.Add(Theme.GridKaart(gridAnimals));
            inhoud.Controls.Add(onder);
            AcceptButton = btnSelect;
        }

        private void SelectAnimalForm_Load(object sender, EventArgs e)
        {
           
            gridAnimals.DataSource = Db.GetAnimals();
            gridAnimals.ReadOnly = true;
            gridAnimals.AllowUserToAddRows = false;
            gridAnimals.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridAnimals.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

       
        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (gridAnimals.CurrentRow == null)
            {
                MessageBox.Show("Klik eerst op een dier in de lijst.");
                return;
            }

            
            SelectedAnimalId = Convert.ToInt32(gridAnimals.CurrentRow.Cells["AnimalId"].Value);

            DialogResult = DialogResult.OK;
            Close();
        }

        
        private void gridAnimals_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void btnSelect_Click_1(object sender, EventArgs e) { btnSelect_Click(sender, e); }
    }
}
