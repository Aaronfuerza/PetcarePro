using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace PetCarePro
{
    // zelfde kleuren, lettertype en bouwstenen voor alle schermen (donker thema)
    public static class Theme
    {
        public static readonly Color Achtergrond = Color.FromArgb(15, 23, 42);
        public static readonly Color Sidebar = Color.FromArgb(19, 29, 49);
        public static readonly Color Kaartkleur = Color.FromArgb(30, 41, 59);
        public static readonly Color Verhoogd = Color.FromArgb(44, 58, 79);
        public static readonly Color Hover = Color.FromArgb(58, 74, 98);
        public static readonly Color Rand = Color.FromArgb(51, 65, 85);
        public static readonly Color Tekst = Color.FromArgb(241, 245, 249);
        public static readonly Color TekstZacht = Color.FromArgb(148, 163, 184);
        public static readonly Color Accent = Color.FromArgb(45, 212, 191);       // teal
        public static readonly Color Selectie = Color.FromArgb(24, 78, 88);

        public const string Icoonfont = "Segoe MDL2 Assets";

        public enum Knop { Primair, Secundair, Gevaar }

        public static void Apply(Form form)
        {
            form.Font = new Font("Segoe UI", 10F);
            form.BackColor = Achtergrond;
            form.ForeColor = Tekst;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.HandleCreated += (s, e) => DonkereTitelbalk(form);
            Style(form);
        }

        private static void Style(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Button b)
                {
                    // verwijder-knoppen rood, de rest grijsblauw (hoofdknop zet het scherm zelf)
                    bool gevaarlijk = b.Name.Contains("Delete") || b.Name.Contains("Verwijder");
                    StijlKnop(b, gevaarlijk ? Knop.Gevaar : Knop.Secundair);
                }
                else if (c is DataGridView g)
                {
                    StijlGrid(g);
                }
                else if (c is Label l)
                {
                    l.ForeColor = l.Font.Bold ? Tekst : TekstZacht;
                }
                Style(c);
            }
        }

        // ───────────── knoppen ─────────────

        public class KnopStijl
        {
            public Color Vlak, HoverVlak, TekstKleur;
            public string Icoon;
            public bool Links;
            public bool Zweeft;
        }

        public static void StijlKnop(Button b, Knop soort)
        {
            if (soort == Knop.Primair)
                StijlKnop(b, Color.White, Color.FromArgb(214, 222, 233), Achtergrond);
            else if (soort == Knop.Gevaar)
                StijlKnop(b, Color.FromArgb(127, 29, 29), Color.FromArgb(159, 35, 35), Color.FromArgb(254, 226, 226));
            else
                StijlKnop(b, Verhoogd, Hover, Tekst);
        }

        public static void StijlKnop(Button b, Color vlak, Color hover, Color tekst, string icoon = null, bool links = false)
        {
            var stijl = b.Tag as KnopStijl;
            if (stijl == null)
            {
                stijl = new KnopStijl();
                b.Tag = stijl;
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.Cursor = Cursors.Hand;
                b.Font = new Font("Segoe UI Semibold", 10F);
                b.MouseEnter += (s, e) => { stijl.Zweeft = true; b.Invalidate(); };
                b.MouseLeave += (s, e) => { stijl.Zweeft = false; b.Invalidate(); };
                b.Paint += TekenKnop;
            }
            stijl.Vlak = vlak;
            stijl.HoverVlak = hover;
            stijl.TekstKleur = tekst;
            stijl.Icoon = icoon;
            stijl.Links = links;
            b.Invalidate();
        }

        private static void TekenKnop(object sender, PaintEventArgs e)
        {
            var b = (Button)sender;
            var s = (KnopStijl)b.Tag;
            var g = e.Graphics;
            g.Clear(b.Parent.BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var vlak = new Rectangle(0, 0, b.Width - 1, b.Height - 1);
            using (var pad = Rond(vlak, 8))
            {
                using (var kwast = new SolidBrush(s.Zweeft ? s.HoverVlak : s.Vlak))
                    g.FillPath(kwast, pad);
                // zichtbare focus voor wie met het toetsenbord werkt
                if (b.Focused)
                    using (var pen = new Pen(Accent, 1.5F))
                        g.DrawPath(pen, pad);
            }

            var opties = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
            var tekstVlak = b.ClientRectangle;
            if (s.Icoon != null)
            {
                using (var font = new Font(Icoonfont, 12F))
                    TextRenderer.DrawText(g, s.Icoon, font, new Rectangle(14, 0, 28, b.Height), s.TekstKleur, opties);
                tekstVlak = new Rectangle(50, 0, b.Width - 54, b.Height);
            }
            else if (!s.Links)
                opties |= TextFormatFlags.HorizontalCenter;
            TextRenderer.DrawText(g, b.Text, b.Font, tekstVlak, s.TekstKleur, opties);
        }

        // ───────────── tabellen ─────────────

        private static void StijlGrid(DataGridView g)
        {
            g.BorderStyle = BorderStyle.None;
            g.BackgroundColor = Kaartkleur;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 42;
            g.ColumnHeadersDefaultCellStyle.BackColor = Verhoogd;
            g.ColumnHeadersDefaultCellStyle.ForeColor = TekstZacht;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Verhoogd;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F);
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            g.DefaultCellStyle.BackColor = Achtergrond;
            g.DefaultCellStyle.ForeColor = Tekst;
            g.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            g.DefaultCellStyle.SelectionBackColor = Selectie;
            g.DefaultCellStyle.SelectionForeColor = Color.White;
            g.AlternatingRowsDefaultCellStyle.BackColor = Kaartkleur;
            g.RowHeadersVisible = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.AllowUserToResizeRows = false;
            g.RowTemplate.Height = 50;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.GridColor = Rand;
            g.DataBindingComplete += (s, e) =>
            {
                foreach (DataGridViewColumn kolom in g.Columns)
                {
                    // technische ID's hoeft de gebruiker niet te zien
                    if (kolom.Name.EndsWith("Id")) kolom.Visible = false;
                    if (kolom.Name == "EigenaarNaam") kolom.HeaderText = "Eigenaar";
                }
            };
            g.CellPainting += TekenCel;
            g.HandleCreated += (s, e) =>
            {
                foreach (Control balk in g.Controls)
                    if (balk is ScrollBar) DonkereScrollbalk(balk);
            };
        }

        // pills voor soort/status en een rondje met de eerste letter voor namen
        private static void TekenCel(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            var grid = (DataGridView)sender;
            string kolom = grid.Columns[e.ColumnIndex].Name;
            bool avatar = kolom == "Naam" || kolom == "Dier" || kolom == "EigenaarNaam";
            if (!avatar && kolom != "Soort" && kolom != "Status") return;
            string tekst = Convert.ToString(e.FormattedValue);
            if (string.IsNullOrEmpty(tekst)) return;

            e.Paint(e.CellBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.ContentForeground);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var cel = e.CellBounds;
            var font = e.CellStyle.Font ?? grid.Font;
            var opties = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;

            if (avatar)
            {
                Color[] kleuren = { Color.FromArgb(13, 148, 136), Color.FromArgb(37, 99, 235), Color.FromArgb(234, 88, 12), Color.FromArgb(147, 51, 234), Color.FromArgb(219, 39, 119) };
                var rondje = new Rectangle(cel.X + 10, cel.Y + (cel.Height - 30) / 2, 30, 30);
                using (var kwast = new SolidBrush(kleuren[tekst[0] % kleuren.Length]))
                    g.FillEllipse(kwast, rondje);
                TextRenderer.DrawText(g, tekst.Substring(0, 1).ToUpper(), font, rondje, Color.White, opties | TextFormatFlags.HorizontalCenter);
                TextRenderer.DrawText(g, tekst, font, new Rectangle(rondje.Right + 8, cel.Y, cel.Right - rondje.Right - 12, cel.Height), Tekst, opties);
            }
            else
            {
                Color vlak = Verhoogd;
                if (tekst == "Actief") vlak = Color.FromArgb(22, 101, 52);
                if (tekst == "Gepland") vlak = Color.FromArgb(133, 77, 14);
                if (tekst == "Afgelopen") vlak = Color.FromArgb(153, 27, 27);
                if (tekst == "Actief" && e.State.HasFlag(DataGridViewElementStates.Selected)) vlak = Color.FromArgb(21, 128, 61);
                int breedte = Math.Min(TextRenderer.MeasureText(tekst, font).Width + 20, cel.Width - 14);
                if (breedte > 10)
                {
                    var pil = new Rectangle(cel.X + 10, cel.Y + (cel.Height - 28) / 2, breedte, 28);
                    using (var pad = Rond(pil, 14))
                    using (var kwast = new SolidBrush(vlak))
                        g.FillPath(kwast, pad);
                    TextRenderer.DrawText(g, tekst, font, pil, Tekst, opties | TextFormatFlags.HorizontalCenter);
                }
            }
            e.Handled = true;
        }

        // ───────────── bouwstenen voor de schermen ─────────────

        // paneel met ronde hoeken en een dun randje
        public class Kaart : Panel
        {
            public Color RandKleur = Rand;
            public int Straal = 12;

            public Kaart()
            {
                BackColor = Kaartkleur;
                Padding = new Padding(16);
                DoubleBuffered = true;
                ResizeRedraw = true;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                e.Graphics.Clear(Parent == null ? Achtergrond : Parent.BackColor);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pad = Rond(new Rectangle(0, 0, Width - 1, Height - 1), Straal))
                {
                    using (var kwast = new SolidBrush(BackColor))
                        e.Graphics.FillPath(kwast, pad);
                    using (var pen = new Pen(RandKleur))
                        e.Graphics.DrawPath(pen, pad);
                }
            }
        }

        public static GraphicsPath Rond(Rectangle r, int straal)
        {
            int d = Math.Max(1, Math.Min(straal * 2, Math.Min(r.Width, r.Height)));
            var pad = new GraphicsPath();
            pad.AddArc(r.X, r.Y, d, d, 180, 90);
            pad.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            pad.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            pad.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            pad.CloseFigure();
            return pad;
        }

        // zet controls onder elkaar in de volgorde waarin je ze toevoegt
        public static void Stapel(Control ouder, Control c)
        {
            c.Dock = DockStyle.Top;
            c.TabIndex = ouder.Controls.Count;
            ouder.Controls.Add(c);
            c.BringToFront();
        }

        public static void Ruimte(Control ouder, int hoogte)
        {
            Stapel(ouder, new Panel { Height = hoogte });
        }

        public static Label Titel(string tekst)
        {
            return new Label { Text = tekst, Font = new Font("Segoe UI Semibold", 12.5F), ForeColor = Tekst, Height = 36, AutoEllipsis = true };
        }

        // invoerveld in een rond kader dat teal oplicht bij focus
        public static Kaart Invoer(Control veld)
        {
            var kader = new Kaart { BackColor = Achtergrond, Straal = 8, Height = 38, Padding = new Padding(10, 9, 10, 6) };
            veld.BackColor = Achtergrond;
            veld.ForeColor = Tekst;
            if (veld is TextBox t) t.BorderStyle = BorderStyle.None;
            if (veld is DateTimePicker) kader.Padding = new Padding(6, 6, 6, 4);
            veld.Dock = DockStyle.Fill;
            veld.Enter += (s, e) => { kader.RandKleur = Accent; kader.Invalidate(); };
            veld.Leave += (s, e) => { kader.RandKleur = Rand; kader.Invalidate(); };
            kader.Controls.Add(veld);
            return kader;
        }

        // label met daaronder het invoerveld
        public static void Veld(Control ouder, string naam, Control veld)
        {
            Stapel(ouder, new Label { Text = naam, ForeColor = TekstZacht, Height = 24, TextAlign = ContentAlignment.MiddleLeft });
            veld.AccessibleName = naam;
            Stapel(ouder, Invoer(veld));
            Ruimte(ouder, 8);
        }

        // knoppen naast elkaar, even breed
        public static void Rij(Control ouder, params Button[] knoppen)
        {
            var rij = new TableLayoutPanel { Height = 48, ColumnCount = knoppen.Length, RowCount = 1, Margin = Padding.Empty };
            rij.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            for (int i = 0; i < knoppen.Length; i++)
            {
                rij.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / knoppen.Length));
                knoppen[i].Dock = DockStyle.Fill;
                knoppen[i].Margin = new Padding(i == 0 ? 0 : 4, 4, i == knoppen.Length - 1 ? 0 : 4, 4);
                knoppen[i].TabIndex = i;
                rij.Controls.Add(knoppen[i], i, 0);
            }
            Stapel(ouder, rij);
        }

        // tabel in een kaart
        public static Kaart GridKaart(DataGridView grid)
        {
            var kaart = new Kaart { Dock = DockStyle.Fill, Padding = new Padding(1, 12, 1, 12) };
            grid.Dock = DockStyle.Fill;
            kaart.Controls.Add(grid);
            return kaart;
        }

        // smalle kaart rechts of links, met ruimte ernaast
        public static Panel Zijkolom(Kaart kaart, int breedte, DockStyle kant)
        {
            var kolom = new Panel { Dock = kant, Width = breedte + 16, Padding = kant == DockStyle.Right ? new Padding(16, 0, 0, 0) : new Padding(0, 0, 16, 0) };
            kaart.Dock = DockStyle.Fill;
            kaart.AutoScroll = true;
            kolom.Controls.Add(kaart);
            return kolom;
        }

        // bouwt een scherm: kop met icoon, titel en ondertitel; geeft het vlak eronder terug
        public static Panel Pagina(Form form, string icoon, string titel, string ondertitel, Control rechts = null)
        {
            form.Controls.Clear();
            form.Padding = new Padding(24, 20, 24, 24);

            var inhoud = new Panel { Dock = DockStyle.Fill, TabIndex = 0 };
            var kop = new Panel { Dock = DockStyle.Top, Height = 76, TabIndex = 1 };

            var tegel = new Kaart { BackColor = Verhoogd, Bounds = new Rectangle(0, 0, 56, 56), Padding = Padding.Empty };
            tegel.Controls.Add(new Label { Text = icoon, Font = new Font(Icoonfont, 17F), ForeColor = Tekst, BackColor = Verhoogd, Bounds = new Rectangle(8, 8, 40, 40), TextAlign = ContentAlignment.MiddleCenter });

            var teksten = new Panel { Dock = DockStyle.Fill, Padding = new Padding(72, 0, 0, 0) };
            Stapel(teksten, new Label { Text = titel, Font = new Font("Segoe UI Semibold", 17F), ForeColor = Tekst, Height = 34, AutoEllipsis = true });
            Stapel(teksten, new Label { Text = ondertitel, ForeColor = TekstZacht, Height = 22, AutoEllipsis = true });
            teksten.Controls.Add(tegel);
            tegel.BringToFront();
            kop.Controls.Add(teksten);

            if (rechts != null)
            {
                var houder = new Panel { Dock = DockStyle.Right, Width = rechts.Width, Padding = new Padding(0, 6, 0, 26) };
                rechts.Dock = DockStyle.Fill;
                houder.Controls.Add(rechts);
                kop.Controls.Add(houder);
            }

            form.Controls.Add(inhoud);
            form.Controls.Add(kop);
            return inhoud;
        }

        // ───────────── Windows donkere stand ─────────────

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr venster, int attribuut, ref int waarde, int grootte);

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr venster, string app, string lijst);

        private static void DonkereTitelbalk(Form form)
        {
            int aan = 1;
            DwmSetWindowAttribute(form.Handle, 20, ref aan, sizeof(int)); // 20 = donkere titelbalk
        }

        private static void DonkereScrollbalk(Control balk)
        {
            balk.HandleCreated += (s, e) => SetWindowTheme(balk.Handle, "DarkMode_Explorer", null);
            if (balk.IsHandleCreated) SetWindowTheme(balk.Handle, "DarkMode_Explorer", null);
        }

        // de standaard kalender negeert eigen kleuren zolang het Windows-thema aanstaat
        public static void DonkereKalender(MonthCalendar kalender)
        {
            kalender.BackColor = Kaartkleur;
            kalender.ForeColor = Tekst;
            // TitleBackColor is ook de tekstkleur van de dagnamen, dus die moet licht genoeg zijn
            kalender.TitleBackColor = Accent;
            kalender.TitleForeColor = Achtergrond;
            kalender.TrailingForeColor = TekstZacht;
            kalender.HandleCreated += (s, e) => SetWindowTheme(kalender.Handle, "", "");
        }
    }
}
