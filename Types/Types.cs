//PROGRAMMEUSES : REBECCA ET CLAIRA
// DERNIERS MISE A JOUR : 12 Avril 2026
using System;

namespace Types
{
    /// <summary>
    /// Classe métier gérant les types de données côté client :
    /// les sports pratiqués et les niveaux des athlètes.
    /// </summary>
    public class Types
    {
        #region Énumération publique

        /// <summary>
        /// Codes permettant de choisir entre le tableau des sports ou des niveaux.
        /// </summary>
        public enum CodeTypes
        {
            Sports  = 0,
            Niveaux = 1
        }

        #endregion

        #region Champs privés

        private string[] tSports;
        private string[] tNiveaux;

        #endregion

        #region Méthodes d'initialisation privées

        /// <summary>
        /// Initialise le tableau des sports pratiqués.
        /// </summary>
        private void InitSports()
        {
            tSports = new string[]
            {
                "Hockey",
                "Soccer",
                "Basketball",
                "Tennis",
                "Ski",
                "Baseball",
                "Natation",
                "Cyclisme"
            };
        }

        /// <summary>
        /// Initialise le tableau des niveaux des athlètes.
        /// </summary>
        private void InitNiveaux()
        {
            tNiveaux = new string[]
            {
                "Débutant",
                "Intermédiaire",
                "Avancé",
                "Professionnel"
            };
        }

        #endregion

        #region Constructeur

        /// <summary>
        /// Constructeur par défaut.
        /// Initialise les tableaux des sports et des niveaux.
        /// </summary>
        public Types()
        {
            InitSports();
            InitNiveaux();
        }

        #endregion

        #region Méthodes publiques

        /// <summary>
        /// Retourne le tableau des sports ou des niveaux selon le code transmis.
        /// </summary>
        /// <param name="type">
        /// CodeTypes.Sports  → retourne le tableau des sports pratiqués.
        /// CodeTypes.Niveaux → retourne le tableau des niveaux.
        /// </param>
        /// <returns>Tableau de chaînes correspondant au type demandé.</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Lancée si le code transmis ne correspond à aucun tableau connu.
        /// </exception>
        public string[] GetSportsNiveaux(CodeTypes type)
        {
            switch (type)
            {
                case CodeTypes.Sports:
                    return tSports;

                case CodeTypes.Niveaux:
                    return tNiveaux;

                default:
                    throw new ArgumentOutOfRangeException("type",
                        "Le code transmis ne correspond à aucun tableau de l'objet métier Types.");
            }
        }

        #endregion
    }
}
