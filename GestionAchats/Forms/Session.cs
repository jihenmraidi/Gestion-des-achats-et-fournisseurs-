using System.Linq;
using GestionAchats.Models;

namespace GestionAchats.Forms
{
    // Mémorise l'utilisateur connecté pendant toute l'utilisation de l'application
    public static class Session
    {
        // Mettre à false pour que tous les utilisateurs voient tous les menus
        public static bool RestreindreSelonRole = true;

        public static Utilisateur Courant { get; private set; }

        public static bool EstConnecte
        {
            get { return Courant != null; }
        }

        public static void Ouvrir(Utilisateur utilisateur)
        {
            Courant = utilisateur;
        }

        public static void Fermer()
        {
            Courant = null;
        }

        // L'administrateur a accès à tout ; les autres seulement aux rôles indiqués.
        // Sans utilisateur connecté (tests), tout est autorisé.
        public static bool Autorise(params Role[] roles)
        {
            if (!RestreindreSelonRole || Courant == null)
                return true;
            if (Courant.Role == Role.Administrateur)
                return true;
            return roles.Contains(Courant.Role);
        }
    }
}
