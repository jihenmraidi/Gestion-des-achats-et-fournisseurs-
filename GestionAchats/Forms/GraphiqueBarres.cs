using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace GestionAchats.Forms
{
    // graphique en barres 
    public class GraphiqueBarres : Control
    {
        public class Barre
        {
            public string Libelle;
            public double Valeur;
            public Color Couleur;

            public Barre(string libelle, double valeur, Color couleur)
            {
                Libelle = libelle;
                Valeur = valeur;
                Couleur = couleur;
            }
        }

        public string Titre { get; set; }
        public bool Horizontal { get; set; }
        public double Maximum { get; set; }            // 0 = automatique
        public string FormatValeur { get; set; }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<Barre> Barres { get; set; }

        public GraphiqueBarres()
        {
            Barres = new List<Barre>();
            FormatValeur = "0";
            Titre = "";
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.Clear(BackColor);

            using (Pen cadre = new Pen(Color.FromArgb(220, 220, 220)))
                g.DrawRectangle(cadre, 0, 0, Width - 1, Height - 1);

            using (Font titre = new Font(Font.FontFamily, 10F, FontStyle.Bold))
            using (Brush texte = new SolidBrush(Color.FromArgb(50, 50, 50)))
                g.DrawString(Titre, titre, texte, 10, 8);

            if (Barres == null || Barres.Count == 0)
            {
                using (StringFormat centre = new StringFormat())
                {
                    centre.Alignment = StringAlignment.Center;
                    centre.LineAlignment = StringAlignment.Center;
                    g.DrawString("Aucune donnée", Font, Brushes.Gray, new RectangleF(0, 0, Width, Height), centre);
                }
                return;
            }

            double max = Maximum;
            if (max <= 0)
            {
                foreach (Barre b in Barres)
                {
                    if (b.Valeur > max)
                        max = b.Valeur;
                }
                max = max <= 0 ? 1 : max * 1.15;
            }

            if (Horizontal)
                DessinerHorizontal(g, max);
            else
                DessinerVertical(g, max);
        }

        private void DessinerVertical(Graphics g, double max)
        {
            Rectangle zone = new Rectangle(14, 36, Math.Max(10, Width - 28), Math.Max(10, Height - 36 - 42));

            using (Pen grille = new Pen(Color.FromArgb(235, 235, 235)))
            {
                for (int i = 0; i <= 4; i++)
                {
                    int y = zone.Bottom - (int)(zone.Height * i / 4.0);
                    g.DrawLine(grille, zone.Left, y, zone.Right, y);
                }
            }

            int n = Barres.Count;
            float slot = zone.Width / (float)n;
            float largeur = slot * 0.6F;

            using (Font petite = new Font(Font.FontFamily, 8F))
            using (StringFormat milieu = new StringFormat())
            using (StringFormat libelle = new StringFormat())
            {
                milieu.Alignment = StringAlignment.Center;
                libelle.Alignment = StringAlignment.Center;
                libelle.Trimming = StringTrimming.EllipsisWord;

                for (int i = 0; i < n; i++)
                {
                    Barre b = Barres[i];
                    float h = (float)(b.Valeur / max * zone.Height);
                    float x = zone.Left + i * slot + (slot - largeur) / 2;
                    RectangleF r = new RectangleF(x, zone.Bottom - h, largeur, h);

                    using (Brush brosse = new SolidBrush(b.Couleur))
                        g.FillRectangle(brosse, r);

                    g.DrawString(b.Valeur.ToString(FormatValeur), petite, Brushes.DimGray,
                        new RectangleF(zone.Left + i * slot, r.Top - 17, slot, 16), milieu);
                    g.DrawString(b.Libelle, petite, Brushes.Black,
                        new RectangleF(zone.Left + i * slot, zone.Bottom + 4, slot, 36), libelle);
                }
            }

            using (Pen axe = new Pen(Color.Gray))
                g.DrawLine(axe, zone.Left, zone.Bottom, zone.Right, zone.Bottom);
        }

        private void DessinerHorizontal(Graphics g, double max)
        {
            int marge = (int)(Width * 0.38);
            Rectangle zone = new Rectangle(marge, 36, Math.Max(10, Width - marge - 46), Math.Max(10, Height - 36 - 10));
            int n = Barres.Count;
            float slot = zone.Height / (float)n;
            float hauteur = Math.Min(slot * 0.6F, 26F);

            using (StringFormat droite = new StringFormat())
            using (StringFormat gauche = new StringFormat())
            {
                droite.Alignment = StringAlignment.Far;
                droite.LineAlignment = StringAlignment.Center;
                droite.Trimming = StringTrimming.EllipsisCharacter;
                droite.FormatFlags = StringFormatFlags.NoWrap;
                gauche.LineAlignment = StringAlignment.Center;

                for (int i = 0; i < n; i++)
                {
                    Barre b = Barres[i];
                    float w = (float)(b.Valeur / max * zone.Width);
                    float y = zone.Top + i * slot + (slot - hauteur) / 2;

                    g.DrawString(b.Libelle, Font, Brushes.Black,
                        new RectangleF(8, zone.Top + i * slot, marge - 14, slot), droite);
                    using (Brush brosse = new SolidBrush(b.Couleur))
                        g.FillRectangle(brosse, zone.Left, y, w, hauteur);
                    g.DrawString(b.Valeur.ToString(FormatValeur), Font, Brushes.DimGray,
                        new RectangleF(zone.Left + w + 4, zone.Top + i * slot, 60, slot), gauche);
                }
            }

            using (Pen axe = new Pen(Color.Gray))
                g.DrawLine(axe, zone.Left, zone.Top, zone.Left, zone.Bottom);
        }
    }
}
