using System;
using System.Linq;
using System.Windows.Forms;
using GestionAchats.Data;
using GestionAchats.Forms;
using Microsoft.EntityFrameworkCore;

namespace GestionAchats
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                using (var db = new GestionAchatsContext())
                {
                    if (db.Database.GetMigrations().Any())
                    {
                        // Mode migrations (Code First) : applique les migrations du dossier Migrations
                        db.Database.Migrate();
                    }
                    else
                    {
                        // Aucune migration créée : EF crée directement les tables à partir des classes.
                        db.Database.EnsureCreated();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Impossible d'initialiser la base de données :\n\n" + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Boucle : connexion -> application -> (déconnexion) -> connexion...
            bool continuer = true;
            while (continuer)
            {
                Session.Fermer();

                using (FormLogin connexion = new FormLogin())
                {
                    if (connexion.ShowDialog() != DialogResult.OK)
                        break;                                      // « Quitter » ou trop d'échecs
                }

                FormPrincipal principal = new FormPrincipal();
                Application.Run(principal);
                continuer = principal.Deconnexion;
            }
        }
    }
}
