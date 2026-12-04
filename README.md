# Gestion des achats et fournisseurs

Mini-projet de Programmation Avancée réalisé par **Jihen Mraidi** et **Ahmed Ben Hlima**, encadré par **M. Kallel**.

## Présentation
Application desktop (Windows Forms / C#) permettant à une entreprise de gérer le cycle complet de ses achats : expression du besoin, comparaison multicritère des offres fournisseurs, suivi des commandes, réceptions et évaluation des fournisseurs.

## Fonctionnalités principales
- **Authentification et gestion des rôles :** Demandeur, Acheteur, Responsable achats, Magasinier et Administrateur.
- **Tableau de bord et KPI :** Indicateurs clés, graphiques de suivi et alertes sur les commandes en retard.
- **Comparaison des offres :** Calcul automatique du coût total (remise et transport inclus) et du score multicritère sur 100 (prix, délai, fiabilité).
- **Commandes et réceptions :** Génération du bon de commande, suivi des livraisons partielles ou complètes et historique filtrable.

## Architecture technique
- **Interface :** Windows Forms (.NET)
- **Base de données :** SQLite avec Entity Framework Core (approche *Code First*)

## Comptes de démonstration
| Rôle | Login | Mot de passe |
| :--- | :--- | :--- |
| Administrateur | `admin` | `admin123` |
| Demandeur | `sami` / `leila` | `sami123` / `leila123` |
| Acheteur | `karim` / `nadia` | `karim123` / `nadia123` |
| Responsable achats | `mehdi` | `mehdi123` |
| Magasinier | `youssef` | `youssef123` |

## Documentation
Le rapport complet du projet est disponible dans ce dépôt : [Rapport Application](./Rapport_App_Gestion_Achats.docx)
