using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GestionAchats.Data;
using GestionAchats.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionAchats.Forms
{
    // Cas d'utilisation : « Tableau de bord et KPI » - lecture seule.
    // Il contient aussi l'alerte sur les commandes en retard de livraison.
    public partial class FormTableauBord : Form
    {
        private bool _charge;
        private float _echelle = 1F;     // facteur de mise à l'échelle automatique (police / DPI)
        private Panel[] _kpis;
        private Label[] _kpiValeurs;
        private Label[] _kpiTitres;

        public FormTableauBord()
        {
            InitializeComponent();
            if (AutoScaleDimensions.Height > 0 && CurrentAutoScaleDimensions.Height > 0)
                _echelle = CurrentAutoScaleDimensions.Height / AutoScaleDimensions.Height;
            _kpis = new Panel[] { pnlKpi1, pnlKpi2, pnlKpi3, pnlKpi4, pnlKpi5, pnlKpi6 };
            _kpiValeurs = new Label[] { lblKpi1, lblKpi2, lblKpi3, lblKpi4, lblKpi5, lblKpi6 };
            _kpiTitres = new Label[] { lblKpi1Titre, lblKpi2Titre, lblKpi3Titre, lblKpi4Titre, lblKpi5Titre, lblKpi6Titre };
            Resize += delegate { Disposer(); };
            Activated += delegate { if (_charge) Actualiser(); };   // données à jour quand on revient sur le tableau
        }

        private void FormTableauBord_Load(object sender, EventArgs e)
        {
            Disposer();
            Actualiser();
            _charge = true;
        }

        // Convertit une valeur de conception en pixels réels (même facteur que la mise à l'échelle automatique)
        private int U(int valeur)
        {
            return (int)Math.Round(valeur * _echelle);
        }

        // Adapte la disposition à la taille de la fenêtre
        private void Disposer()
        {
            int m = U(12), esp = U(8);
            int largeur = ClientSize.Width;
            int hauteur = ClientSize.Height;

            int wk = Math.Max(U(90), (largeur - 2 * m - 5 * esp) / 6);
            for (int i = 0; i < 6; i++)
            {
                _kpis[i].SetBounds(m + i * (wk + esp), U(8), wk, U(84));
                _kpiValeurs[i].Width = wk - U(16);
                _kpiTitres[i].Width = wk - U(16);
            }

            pnlAlerte.SetBounds(m, U(100), Math.Max(U(200), largeur - 2 * m - U(128)), U(44));
            btnActualiser.SetBounds(largeur - m - U(120), U(100), U(120), U(44));
            btnVoirRetards.Left = pnlAlerte.Width - btnVoirRetards.Width - U(8);
            lblAlerte.Width = Math.Max(U(100), btnVoirRetards.Left - U(16));

            int utile = largeur - 2 * m - 2 * esp;
            int wS = (int)(utile * 0.38);
            int wM = (int)(utile * 0.34);
            int wN = utile - wS - wM;
            graphStatuts.SetBounds(m, U(152), wS, U(220));
            graphMois.SetBounds(m + wS + esp, U(152), wM, U(220));
            graphNotes.SetBounds(m + wS + wM + 2 * esp, U(152), wN, U(220));

            int yG = U(380);
            int hG = Math.Max(U(150), hauteur - yG - m);
            int wR = (largeur - 2 * m - esp) / 2;
            grpRetards.SetBounds(m, yG, wR, hG);
            grpClassement.SetBounds(m + wR + esp, yG, largeur - 2 * m - esp - wR, hG);
        }

        private void Actualiser()
        {
            List<CommandeAchat> commandes;
            List<Fournisseur> fournisseurs;
            int fournisseursActifs;
            int demandesEnAttente;

            using (var db = new GestionAchatsContext())
            {
                fournisseursActifs = db.Fournisseurs.Count(f => f.Actif);
                demandesEnAttente = db.Demandes.Count(d => d.Statut == StatutDemande.EnAttente);

                // Les montants (decimal) sont additionnés en mémoire : SQLite ne sait pas faire de somme sur des decimal
                commandes = db.Commandes.AsNoTracking().Include(c => c.Fournisseur).ToList();

                fournisseurs = db.Fournisseurs.AsNoTracking()
                    .Include(f => f.Evaluations)
                    .Include(f => f.Commandes)
                    .ToList();
            }

            List<CommandeAchat> actives = commandes.Where(c => c.Statut != StatutCommande.Annulee).ToList();
            List<CommandeAchat> retards = commandes
                .Where(c => Outils.RetardEnCours(c))
                .OrderByDescending(c => Outils.JoursDeRetard(c))
                .ToList();

            AfficherIndicateurs(commandes, actives, retards, fournisseursActifs, demandesEnAttente);
            AfficherAlerte(retards);
            AfficherRetards(retards);
            AfficherGraphiques(commandes, actives, fournisseurs);
            AfficherClassement(fournisseurs);
        }

        // ---------- Indicateurs ----------
        private void AfficherIndicateurs(List<CommandeAchat> commandes, List<CommandeAchat> actives,
                                         List<CommandeAchat> retards, int fournisseursActifs, int demandesEnAttente)
        {
            int enCours = commandes.Count(c => c.Statut == StatutCommande.Envoyee
                                               || c.Statut == StatutCommande.Confirmee
                                               || c.Statut == StatutCommande.PartiellementLivree);

            List<CommandeAchat> livrees = actives.Where(c => c.DateLivraisonReelle.HasValue).ToList();
            string aTemps = "-";
            if (livrees.Count > 0)
            {
                double pct = 100.0 * livrees.Count(c => !c.EstEnRetard()) / livrees.Count;
                aTemps = pct.ToString("0") + " %";
            }

            decimal montant = actives.Sum(c => c.MontantTotal);

            lblKpi1.Text = fournisseursActifs.ToString();
            lblKpi2.Text = demandesEnAttente.ToString();
            lblKpi3.Text = enCours.ToString();
            lblKpi4.Text = retards.Count.ToString();
            lblKpi4.ForeColor = retards.Count > 0 ? Color.Firebrick : Color.Black;
            lblKpi5.Text = aTemps;
            lblKpi6.Text = montant.ToString("N0");
        }

        // ---------- Alerte : commandes en retard ----------
        private void AfficherAlerte(List<CommandeAchat> retards)
        {
            if (retards.Count == 0)
            {
                pnlAlerte.BackColor = Color.FromArgb(226, 239, 218);
                lblAlerte.ForeColor = Color.FromArgb(56, 118, 29);
                lblAlerte.Text = "Aucune commande en retard de livraison.";
                btnVoirRetards.Visible = false;
                return;
            }

            CommandeAchat pire = retards[0];
            pnlAlerte.BackColor = Color.FromArgb(255, 228, 225);
            lblAlerte.ForeColor = Color.Firebrick;
            lblAlerte.Text = "Attention : " + retards.Count + " commande(s) en retard de livraison. "
                             + "La plus en retard : BC-" + pire.Id + " (" + pire.Fournisseur.Nom + "), "
                             + Outils.JoursDeRetard(pire) + " jour(s).";
            btnVoirRetards.Visible = Session.Autorise(Role.Acheteur, Role.ResponsableAchats);
        }

        private void AfficherRetards(List<CommandeAchat> retards)
        {
            var liste = retards
                .Select(c => new
                {
                    Commande = "BC-" + c.Id,
                    Fournisseur = c.Fournisseur.Nom,
                    Prevue = c.DateLivraisonPrevue,
                    Retard = Outils.JoursDeRetard(c),
                    c.Statut,
                    Montant = c.MontantTotal
                })
                .ToList();

            dgvRetards.DataSource = liste;
            FormaterColonne(dgvRetards, "Prevue", "Livraison prévue", "dd/MM/yyyy");
            FormaterColonne(dgvRetards, "Retard", "Retard (jours)", null);
            FormaterColonne(dgvRetards, "Montant", "Montant", "N3");

            if (dgvRetards.Columns.Contains("Retard"))
            {
                foreach (DataGridViewRow ligne in dgvRetards.Rows)
                {
                    ligne.Cells["Retard"].Style.ForeColor = Color.Firebrick;
                    ligne.Cells["Retard"].Style.Font = new Font(dgvRetards.Font, FontStyle.Bold);
                }
            }
        }

        // ---------- Graphiques ----------
        private void AfficherGraphiques(List<CommandeAchat> commandes, List<CommandeAchat> actives, List<Fournisseur> fournisseurs)
        {
            Color bleu = Color.FromArgb(68, 114, 196);
            Color orange = Color.FromArgb(237, 125, 49);
            Color vert = Color.FromArgb(112, 173, 71);
            Color rouge = Color.Firebrick;

            // 1) Commandes par statut
            StatutCommande[] ordre = { StatutCommande.Brouillon, StatutCommande.Envoyee, StatutCommande.Confirmee,
                                       StatutCommande.PartiellementLivree, StatutCommande.Livree,
                                       StatutCommande.Cloturee, StatutCommande.Annulee };
            string[] noms = { "Brouillon", "Envoyée", "Confirmée", "Part. livrée", "Livrée", "Clôturée", "Annulée" };
            Color[] couleurs = { Color.Gray, bleu, Color.FromArgb(91, 155, 213), orange, vert, Color.FromArgb(56, 118, 29), rouge };

            graphStatuts.Barres.Clear();
            for (int i = 0; i < ordre.Length; i++)
            {
                StatutCommande statut = ordre[i];
                int nombre = commandes.Count(c => c.Statut == statut);
                graphStatuts.Barres.Add(new GraphiqueBarres.Barre(noms[i], nombre, couleurs[i]));
            }
            graphStatuts.Invalidate();

            // 2) Montant commandé par mois (6 derniers mois, commandes non annulées)
            DateTime debut = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-5);
            graphMois.Barres.Clear();
            for (int k = 0; k < 6; k++)
            {
                DateTime mois = debut.AddMonths(k);
                decimal total = actives
                    .Where(c => c.DateCommande.Year == mois.Year && c.DateCommande.Month == mois.Month)
                    .Sum(c => c.MontantTotal);
                graphMois.Barres.Add(new GraphiqueBarres.Barre(mois.ToString("MMM yy"), (double)total, k == 5 ? orange : bleu));
            }
            graphMois.Invalidate();

            // 3) Note moyenne par fournisseur (les mieux notés)
            var notes = fournisseurs
                .Where(f => f.Evaluations.Count > 0)
                .Select(f => new { f.Nom, Note = f.CalculerNote() })
                .OrderByDescending(x => x.Note)
                .Take(6)
                .ToList();

            graphNotes.Barres.Clear();
            foreach (var n in notes)
            {
                Color couleur = n.Note >= 4 ? vert : (n.Note >= 3 ? orange : rouge);
                graphNotes.Barres.Add(new GraphiqueBarres.Barre(n.Nom, Math.Round(n.Note, 1), couleur));
            }
            graphNotes.Invalidate();
        }

        // ---------- Classement des fournisseurs ----------
        private void AfficherClassement(List<Fournisseur> fournisseurs)
        {
            var classement = fournisseurs
                .Select(f => new
                {
                    Fournisseur = f.Nom,
                    Actif = f.Actif ? "Oui" : "Non",
                    Note = Math.Round(f.CalculerNote(), 2),
                    NbEvaluations = f.Evaluations.Count,
                    NbCommandes = f.Commandes.Count(c => c.Statut != StatutCommande.Annulee),
                    NbRetards = f.Commandes.Count(c => Outils.RetardEnCours(c)),
                    Montant = f.Commandes.Where(c => c.Statut != StatutCommande.Annulee).Sum(c => c.MontantTotal)
                })
                .OrderByDescending(x => x.Note).ThenByDescending(x => x.NbCommandes)
                .ToList();

            dgv.DataSource = classement;
            FormaterColonne(dgv, "Note", "Note /5", null);
            FormaterColonne(dgv, "NbEvaluations", "Évaluations", null);
            FormaterColonne(dgv, "NbCommandes", "Commandes", null);
            FormaterColonne(dgv, "NbRetards", "Retards", null);
            FormaterColonne(dgv, "Montant", "Montant commandé", "N3");
        }

        private static void FormaterColonne(DataGridView grille, string colonne, string entete, string format)
        {
            if (!grille.Columns.Contains(colonne))
                return;
            grille.Columns[colonne].HeaderText = entete;
            if (format != null)
                grille.Columns[colonne].DefaultCellStyle.Format = format;
        }

        // ---------- Événements ----------
        private void btnActualiser_Click(object sender, EventArgs e)
        {
            Actualiser();
        }

        private void btnVoirRetards_Click(object sender, EventArgs e)
        {
            FormPrincipal principal = MdiParent as FormPrincipal;
            if (principal != null)
                principal.OuvrirCommandes(true);
        }
    }
}
