using System;
using System.Drawing;
using System.Windows.Forms;
using GestionAchats.Models;

namespace GestionAchats.Forms
{
    public partial class FormPrincipal : Form
    {
        // Vrai si l'utilisateur a choisi « Se déconnecter » (Program.cs réaffiche alors le login)
        public bool Deconnexion { get; private set; }

        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            AppliquerRoles();
            if (Session.Courant != null)
                lblUtilisateur.Text = "Connecté : " + Session.Courant.Nom + " (" + Session.Courant.Role + ")";
        }

        // Le tableau de bord est la première fenêtre affichée après la connexion
        private void FormPrincipal_Shown(object sender, EventArgs e)
        {
            FormTableauBord tableau = OuvrirFenetre<FormTableauBord>();

            MdiClient zone = ZoneMdi();
            if (zone != null)
            {
                tableau.Location = new Point(0, 0);
                tableau.Size = new Size(Math.Max(900, zone.ClientSize.Width - 4), Math.Max(560, zone.ClientSize.Height - 4));
            }
        }

        private MdiClient ZoneMdi()
        {
            foreach (Control c in Controls)
            {
                MdiClient zone = c as MdiClient;
                if (zone != null)
                    return zone;
            }
            return null;
        }

        // Menus visibles selon le rôle (d'après le diagramme de cas d'utilisation).
        // L'administrateur voit tout ; le tableau de bord est accessible à tous.
        private void AppliquerRoles()
        {
            itemFournisseurs.Available = Session.Autorise(Role.Acheteur);
            itemArticles.Available = Session.Autorise(Role.Acheteur);
            itemUtilisateurs.Available = Session.Autorise();                 // administrateur seulement

            itemDemandes.Available = Session.Autorise(Role.Demandeur);
            itemOffres.Available = Session.Autorise(Role.Acheteur, Role.ResponsableAchats);
            itemCommandes.Available = Session.Autorise(Role.Acheteur, Role.ResponsableAchats);
            itemReceptions.Available = Session.Autorise(Role.Magasinier);

            itemEvaluations.Available = Session.Autorise(Role.ResponsableAchats);
            itemHistorique.Available = Session.Autorise(Role.Acheteur, Role.ResponsableAchats);
            itemTableauBord.Available = true;

            menuAchats.Available = itemDemandes.Available || itemOffres.Available
                                   || itemCommandes.Available || itemReceptions.Available;
        }

        // Ouvre une fenêtre fille ; si elle est déjà ouverte, on la remet simplement au premier plan
        private T OuvrirFenetre<T>() where T : Form, new()
        {
            foreach (Form f in MdiChildren)
            {
                if (f is T)
                {
                    f.Activate();
                    return (T)f;
                }
            }

            T fenetre = new T();
            fenetre.MdiParent = this;
            fenetre.Show();
            return fenetre;
        }

        // Utilisé par l'alerte du tableau de bord
        public void OuvrirCommandes(bool seulementRetards)
        {
            FormCommandes fenetre = OuvrirFenetre<FormCommandes>();
            if (seulementRetards)
                fenetre.FiltrerRetards();
        }

        // ----- Menu Gestion -----
        private void itemFournisseurs_Click(object sender, EventArgs e) { OuvrirFenetre<FormFournisseurs>(); }
        private void itemArticles_Click(object sender, EventArgs e) { OuvrirFenetre<FormArticles>(); }
        private void itemUtilisateurs_Click(object sender, EventArgs e) { OuvrirFenetre<FormUtilisateurs>(); }

        private void itemDeconnexion_Click(object sender, EventArgs e)
        {
            if (Outils.Confirmer("Voulez-vous vous déconnecter ?"))
            {
                Deconnexion = true;
                Close();
            }
        }

        private void itemQuitter_Click(object sender, EventArgs e) { Close(); }

        // ----- Menu Achats -----
        private void itemDemandes_Click(object sender, EventArgs e) { OuvrirFenetre<FormDemandes>(); }
        private void itemOffres_Click(object sender, EventArgs e) { OuvrirFenetre<FormOffres>(); }
        private void itemCommandes_Click(object sender, EventArgs e) { OuvrirFenetre<FormCommandes>(); }
        private void itemReceptions_Click(object sender, EventArgs e) { OuvrirFenetre<FormReceptions>(); }

        // ----- Menu Suivi -----
        private void itemTableauBord_Click(object sender, EventArgs e) { OuvrirFenetre<FormTableauBord>(); }
        private void itemEvaluations_Click(object sender, EventArgs e) { OuvrirFenetre<FormEvaluations>(); }
        private void itemHistorique_Click(object sender, EventArgs e) { OuvrirFenetre<FormHistorique>(); }
    }
}
