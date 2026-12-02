using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PetCarePro
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            Theme.Apply(this);
            Text = "PetCarePro - Inloggen";
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BouwScherm();
            AcceptButton = btnLogin;
        }

        // links het logo op een kleurverloop, rechts de velden
        private void BouwScherm()
        {
            Controls.Clear();
            ClientSize = new Size(860, 520);

            var links = new Panel { Dock = DockStyle.Left, Width = 430 };
            links.Paint += (s, e) =>
            {
                using (var verloop = new LinearGradientBrush(links.ClientRectangle, Color.FromArgb(12, 38, 82), Color.FromArgb(234, 108, 40), 35F))
                    e.Graphics.FillRectangle(verloop, links.ClientRectangle);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                using (var pad = Theme.Rond(new Rectangle(55, 100, 320, 320), 24))
                    e.Graphics.FillPath(Brushes.White, pad);
                e.Graphics.DrawImage(pictureBox1.Image, new Rectangle(65, 110, 300, 300));
            };

            var rechts = new Panel { Dock = DockStyle.Fill, Padding = new Padding(60, 100, 60, 0) };
            Theme.Stapel(rechts, new Label { Text = "Welkom terug", Font = new Font("Segoe UI Semibold", 22F), ForeColor = Theme.Tekst, Height = 46 });
            Theme.Stapel(rechts, new Label { Text = "Log in om verder te gaan", ForeColor = Theme.TekstZacht, Height = 26 });
            Theme.Ruimte(rechts, 24);
            txtPassword.UseSystemPasswordChar = true;
            Theme.Veld(rechts, "Gebruikersnaam", txtUsername);
            Theme.Veld(rechts, "Wachtwoord", txtPassword);
            Theme.Ruimte(rechts, 14);
            btnLogin.Text = "Inloggen";
            btnLogin.Height = 44;
            Theme.StijlKnop(btnLogin, Theme.Knop.Primair);
            Theme.Stapel(rechts, btnLogin);

            Controls.Add(rechts);
            Controls.Add(links);
            ActiveControl = rechts;
            txtUsername.Select();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // log in geevens 
            string gebruikersnaam = txtUsername.Text.Trim();
            string wachtwoord = txtPassword.Text;

            // kijkt of alles is ingevult 
            if (gebruikersnaam == "" || wachtwoord == "")
            {
                MessageBox.Show("Vul je gebruikersnaam en wachtwoord in.");
                return;
            }

           
            string rol;
            bool gelukt = Db.TryLogin(gebruikersnaam, wachtwoord, out rol);

            if (gelukt == false)
            {
                MessageBox.Show("Verkeerde gebruikersnaam of wachtwoord. Probeer het opnieuw.");
                return;
            }

            // inlog werkt
            MainForm hoofdscherm = new MainForm();
            // dit scherm blijft verborgen bestaan: bij uitloggen komt het terug, anders stopt de app
            hoofdscherm.FormClosed += (s, a) =>
            {
                if (!hoofdscherm.Uitgelogd) { Close(); return; }
                txtPassword.Clear();
                Show();
                txtPassword.Focus();
            };
            hoofdscherm.Show();
            this.Hide();
        }

     
        private void label1_Click(object sender, EventArgs e) { }
        private void Password_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void txtUsername_TextChanged(object sender, EventArgs e) { }
    }
}
