using System;
using System.Linq;
using System.Windows.Forms;
using GestionAchats.Data;
using GestionAchats.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionAchats.Forms
{
    // Écran de connexion : tous les acteurs s'authentifient avant d'utiliser le système
    public partial class FormLogin : Form
    {
        private int _essais;

        public FormLogin()
        {
            InitializeComponent();
            AcceptButton = btnConnexion;     // la touche Entrée valide
            CancelButton = btnQuitter;       // la touche Échap quitte
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            txtLogin.Focus();
        }

        private void chkAfficher_CheckedChanged(object sender, EventArgs e)
        {
            txtMotDePasse.UseSystemPasswordChar = !chkAfficher.Checked;
        }

        private void btnConnexion_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string motDePasse = txtMotDePasse.Text;

            if (login.Length == 0 || motDePasse.Length == 0)
            {
                lblMessage.Text = "Saisissez votre login et votre mot de passe.";
                return;
            }

            try
            {
                using (var db = new GestionAchatsContext())
                {
                    // On cherche l'utilisateur dans la base, puis on compare le mot de passe HACHÉ
                    Utilisateur utilisateur = db.Utilisateurs.AsNoTracking().FirstOrDefault(u => u.Login == login);
                    if (utilisateur != null && utilisateur.SeConnecter(login, motDePasse))
                    {
                        Session.Ouvrir(utilisateur);
                        DialogResult = DialogResult.OK;
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Erreur d'accès à la base : " + ex.Message;
                return;
            }

            _essais++;
            lblMessage.Text = "Login ou mot de passe incorrect.";
            txtMotDePasse.Clear();
            txtMotDePasse.Focus();

            if (_essais >= 5)
            {
                Outils.Alerte("Trop de tentatives échouées. L'application va se fermer.");
                DialogResult = DialogResult.Cancel;
            }
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
