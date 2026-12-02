using System;
using System.Drawing;
using System.Windows.Forms;

namespace PetCarePro
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            Text = "PetCarePro";
            ClientSize = new Size(1220, 760);
            MinimumSize = new Size(1040, 680);

            // zijbalk met logo bovenaan en knoppen onder elkaar
            panelNav.MaximumSize = Size.Empty;
            panelNav.MinimumSize = Size.Empty;
            panelNav.Width = 220;
            panelNav.BackColor = Theme.Sidebar;
            panelNav.Controls.Add(MaakLogo());
            int y = 92;
            var knoppen = new[] { btnAnimals, btnOwners, btnMedical, btnVerblijven };
            for (int i = 0; i < knoppen.Length; i++)
            {
                knoppen[i].SetBounds(12, y, 196, 44);
                knoppen[i].TabIndex = i;
                StijlNavKnop(knoppen[i], false);
                y += 50;
            }
            btnOwners.Text = "Eigenaren";
            btnLogout.Text = "Uitloggen";
            btnLogout.Height = 52;
            StijlNavKnop(btnLogout, false);
            panelContent.BackColor = Theme.Achtergrond;

            // meteen iets laten zien in plaats van een leeg vlak
            Load += (s, e) => btnAnimals_Click(btnAnimals, EventArgs.Empty);
        }

        private Button actieveKnop;

        private Control MaakLogo()
        {
            var plaatje = (Image)new System.ComponentModel.ComponentResourceManager(typeof(LoginForm)).GetObject("pictureBox1.Image");
            var logo = new Panel { Bounds = new Rectangle(0, 0, 220, 80) };
            logo.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                using (var pad = Theme.Rond(new Rectangle(16, 18, 46, 46), 10))
                    g.FillPath(Brushes.White, pad);
                // alleen het hartje uit het logo (verhoudingen van petje.png)
                var uitsnede = new RectangleF(plaatje.Width * .23F, plaatje.Height * .15F, plaatje.Width * .52F, plaatje.Height * .45F);
                g.DrawImage(plaatje, new RectangleF(18, 22, 42, 37), uitsnede, GraphicsUnit.Pixel);
                using (var font = new Font("Segoe UI Semibold", 13.5F))
                    TextRenderer.DrawText(g, "PetCarePro", font, new Rectangle(70, 18, 148, 46), Theme.Tekst, TextFormatFlags.VerticalCenter);
            };
            return logo;
        }

        private void StijlNavKnop(Button knop, bool actief)
        {
            string icoon = knop == btnAnimals ? "" : knop == btnOwners ? "" : knop == btnMedical ? "" : knop == btnVerblijven ? "" : "";
            Theme.StijlKnop(knop,
                actief ? Theme.Verhoogd : Theme.Sidebar,
                actief ? Theme.Verhoogd : Theme.Kaartkleur,
                actief ? Theme.Tekst : Theme.TekstZacht,
                icoon, true);
        }

        private void ZetActief(Button knop)
        {
            if (actieveKnop != null) StijlNavKnop(actieveKnop, false);
            actieveKnop = knop;
            StijlNavKnop(knop, true);
            panelNav.Invalidate();
        }

        // klik erop voor een form open
        private void OpenFormInPanel(Form form)
        {
            while (panelContent.Controls.Count > 0)
                panelContent.Controls[0].Dispose();

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            panelContent.Controls.Add(form);
            form.Show();
        }

        private void btnOwners_Click(object sender, EventArgs e)
        {
            ZetActief(btnOwners);
            OpenFormInPanel(new OwnersForm());
        }

        // medische notitie
        private void btnMedical_Click(object sender, EventArgs e)
        {
            using (SelectAnimalForm kiesDier = new SelectAnimalForm())
            {
                if (kiesDier.ShowDialog() != DialogResult.OK)
                    return;

                ZetActief(btnMedical);
                OpenFormInPanel(new MedicalNotesForm(kiesDier.SelectedAnimalId));
            }
        }

        // button van verblijf
        private void btnVerblijven_Click(object sender, EventArgs e)
        {
            ZetActief(btnVerblijven);
            OpenFormInPanel(new VerblijfForm());
        }

        // uitlog
        private void btnLogout_Click(object sender, EventArgs e)
        {
            Uitgelogd = true;
            this.Close();
        }

        public bool Uitgelogd { get; private set; }

        
        // teal streepje links naast het actieve menu-item
        private void panelNav_Paint(object sender, PaintEventArgs e)
        {
            if (actieveKnop == null) return;
            using (Brush streep = new SolidBrush(Theme.Accent))
                e.Graphics.FillRectangle(streep, 0, actieveKnop.Top + 8, 4, actieveKnop.Height - 16);
        }
        private void panelContent_Paint(object sender, PaintEventArgs e) { }
        private void btnAnimals_Click(object sender, EventArgs e) { ZetActief(btnAnimals); OpenFormInPanel(new AnimalsForm()); }
    }
}
