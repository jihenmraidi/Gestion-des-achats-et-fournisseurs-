using System;
using System.Collections.Generic;
using System.Windows.Forms;
using GestionAchats.Models;

namespace GestionAchats.Forms
{
    // Élément de liste déroulante : un identifiant + un texte affiché
    public class Choix
    {
        public int Id { get; set; }
        public string Libelle { get; set; }

        public Choix(int id, string libelle)
        {
            Id = id;
            Libelle = libelle;
        }

        public override string ToString()
        {
            return Libelle;
        }
    }

    // Petites méthodes utilitaires partagées par tous les formulaires
    public static class Outils
    {
        public static void Info(string message)
        {
            MessageBox.Show(message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Alerte(string message)
        {
            MessageBox.Show(message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Erreur(string message)
        {
            MessageBox.Show(message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static bool Confirmer(string message)
        {
            return MessageBox.Show(message, "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        public static string Detail(Exception ex)
        {
            return ex.InnerException != null ? ex.InnerException.Message : ex.Message;
        }

        public static string Montant(decimal valeur)
        {
            return valeur.ToString("N3") + " DT";
        }

        // Recherche insensible à la casse (utilisée pour filtrer des listes déjà chargées)
        public static bool Contient(string texte, string filtre)
        {
            if (string.IsNullOrEmpty(filtre))
                return true;
            if (texte == null)
                return false;
            return texte.IndexOf(filtre, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        // ---------- Retards de livraison ----------
        // Commande envoyée / confirmée / partiellement livrée, pas encore livrée, et date prévue dépassée
        public static bool RetardEnCours(CommandeAchat c)
        {
            bool enCours = c.Statut == StatutCommande.Envoyee
                           || c.Statut == StatutCommande.Confirmee
                           || c.Statut == StatutCommande.PartiellementLivree;
            return enCours && !c.DateLivraisonReelle.HasValue && c.EstEnRetard();
        }

        public static int JoursDeRetard(CommandeAchat c)
        {
            return Math.Max(0, (DateTime.Today - c.DateLivraisonPrevue.Date).Days);
        }

        // ---------- Listes déroulantes ----------
        public static void Remplir(ComboBox cbo, List<Choix> items)
        {
            cbo.DisplayMember = "Libelle";
            cbo.ValueMember = "Id";
            cbo.DataSource = items;
        }

        public static int Valeur(ComboBox cbo)
        {
            object v = cbo.SelectedValue;
            return v is int ? (int)v : 0;
        }

        public static void Choisir(ComboBox cbo, int id)
        {
            cbo.SelectedValue = id;
            if (Valeur(cbo) != id)
                cbo.SelectedIndex = -1;
        }

        // ---------- Champs de saisie ----------
        public static void Fixer(NumericUpDown nud, decimal valeur)
        {
            nud.Value = Math.Max(nud.Minimum, Math.Min(nud.Maximum, valeur));
        }

        public static void FixerDate(DateTimePicker dtp, DateTime date)
        {
            if (date < dtp.MinDate) date = dtp.MinDate;
            if (date > dtp.MaxDate) date = dtp.MaxDate;
            dtp.Value = date;
        }

        // ---------- Grille ----------
        public static int IdCourant(DataGridView dgv)
        {
            if (dgv.CurrentRow == null)
                return 0;
            object v = dgv.CurrentRow.Cells["Id"].Value;
            return v is int ? (int)v : 0;
        }

        public static bool SelectionnerLigne(DataGridView dgv, int id, string colonne)
        {
            foreach (DataGridViewRow ligne in dgv.Rows)
            {
                object v = ligne.Cells["Id"].Value;
                if (v is int && (int)v == id)
                {
                    dgv.CurrentCell = ligne.Cells[colonne];
                    return true;
                }
            }
            return false;
        }

        public static void FormatDate(DataGridView dgv, string colonne, string entete)
        {
            dgv.Columns[colonne].HeaderText = entete;
            dgv.Columns[colonne].DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        public static void FormatMontant(DataGridView dgv, string colonne, string entete)
        {
            dgv.Columns[colonne].HeaderText = entete;
            dgv.Columns[colonne].DefaultCellStyle.Format = "N3";
            dgv.Columns[colonne].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
    }
}
