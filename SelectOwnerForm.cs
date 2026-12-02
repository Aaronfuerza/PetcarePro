using System;
using System.Windows.Forms;

namespace PetCarePro
{
    public partial class SelectOwnerForm : Form
    {
      
        public int SelectedOwnerId { get; private set; }

        public SelectOwnerForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            BouwScherm();
        }

        private void BouwScherm()
        {
            Text = "PetCarePro";
            ClientSize = new System.Drawing.Size(760, 500);
            var inhoud = Theme.Pagina(this, "\uE716", "Kies een eigenaar", "Selecteer een eigenaar uit de lijst");

            btnSelect.Text = "Selecteren";
            btnSelect.Width = 160;
            btnSelect.Dock = DockStyle.Right;
            Theme.StijlKnop(btnSelect, Theme.Knop.Primair);
            var onder = new Panel { Dock = DockStyle.Bottom, Height = 54, Padding = new Padding(0, 14, 0, 0) };
            onder.Controls.Add(btnSelect);

            inhoud.Controls.Add(Theme.GridKaart(gridOwners));
            inhoud.Controls.Add(onder);
            AcceptButton = btnSelect;
        }

        private void SelectOwnerForm_Load(object sender, EventArgs e)
        {
       
            gridOwners.DataSource = Db.GetOwners();
            gridOwners.ReadOnly = true;
            gridOwners.AllowUserToAddRows = false;
            gridOwners.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridOwners.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

    
        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (gridOwners.CurrentRow == null)
            {
                MessageBox.Show("Klik eerst op een eigenaar in de lijst.");
                return;
            }

            SelectedOwnerId = Convert.ToInt32(gridOwners.CurrentRow.Cells["OwnerId"].Value);

            DialogResult = DialogResult.OK;
            Close();
        }


        private void button1_Click(object sender, EventArgs e) { btnSelect_Click(sender, e); }
    }
}
