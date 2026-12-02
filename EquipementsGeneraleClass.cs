//PROGRAMMEUSES : REBECCA ET CLAIRA
// DERNIERS MISE A JOUR : 12 Avril 2026
using System;

namespace Ventes_d_equipements_de_sports
{
    /// <summary>
    /// Classe générale de l'application Ventes d'équipements sportifs.
    /// Contient les codes d'erreurs et les messages d'erreurs utilisés dans toute l'application.
    /// </summary>
    public class EquipementsGeneraleClass
    {
        #region Énumérations

        /// <summary>
        /// Codes identifiant chaque message d'erreur de l'application.
        /// </summary>
        public enum CodesErreurs
        {
            ErreurIndeterminee = 0
        }

        #endregion

        #region Champs statiques

        /// <summary>
        /// Tableau des messages d'erreurs de l'application.
        /// </summary>
        public static string[] tMessages;

        #endregion

        #region Méthodes statiques

        /// <summary>
        /// Initialise le tableau des messages d'erreurs de l'application.
        /// </summary>
        public static void InitMessages()
        {
            tMessages = new string[1];

            tMessages[(int)CodesErreurs.ErreurIndeterminee] =
                "Erreur indéterminée. Veuillez joindre la personne ressource.";
        }

        #endregion
    }
}
