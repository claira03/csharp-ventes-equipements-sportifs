//PROGRAMMEUSES : REBECCA ET CLAIRA
// DERNIERS MISE A JOUR : 12 Avril 2026
using System;
using System.Text.RegularExpressions;

namespace Transaction
{
    /// <summary>
    /// Classe métier gérant les transactions de vente d'équipements sportifs.
    /// Contient les données de recherche (marques, catégories, prix) ainsi que
    /// les propriétés validées représentant chaque attribut d'une transaction.
    /// </summary>
    public class Transaction
    {
        // =====================================================================
        #region Énumération privée des codes d'erreurs (Phase D & E)

        /// <summary>
        /// Codes identifiant chaque message d'erreur de l'objet métier Transaction.
        /// </summary>
        private enum CodesErreurs
        {
            NomObligatoire           = 0,
            PrenomObligatoire        = 1,
            AdresseObligatoire       = 2,
            CodePostalObligatoire    = 3,
            CodePostalInvalide       = 4,
            TelephoneObligatoire     = 5,
            TelephoneInvalide        = 6,
            SportPratiqueObligatoire = 7,
            NiveauObligatoire        = 8,
            DateLivraisonInvalide    = 9,
            CategorieObligatoire     = 10,
            CategorieInvalide        = 11,
            MarqueObligatoire        = 12,
            MarqueInvalide           = 13,
            PrixInvalide             = 14
        }

        #endregion

        // =====================================================================
        #region Constantes — Expressions régulières (Phase E)

        /// <summary>
        /// Expression régulière pour valider un code postal canadien.
        /// Accepte les formats : A1A 1A1 ou A1A1A1 (avec ou sans espace).
        /// Lettres valides en première position : A B C E G H J K L M N P R S T V X Y
        /// Insensible à la casse (utiliser RegexOptions.IgnoreCase).
        /// </summary>
        private const string REGEX_CODE_POSTAL =
            @"^[ABCEGHJKLMNPRSTVXY]\d[ABCEGHJKLMNPRSTVWXYZ]\s?\d[ABCEGHJKLMNPRSTVWXYZ]\d$";

        /// <summary>
        /// Expression régulière pour valider un numéro de téléphone canadien.
        /// Format attendu : (000) 000-0000
        /// Correspond au masque du MaskedTextBox.
        /// </summary>
        private const string REGEX_TELEPHONE =
            @"^\(\d{3}\) \d{3}-\d{4}$";

        #endregion

        // =====================================================================
        #region Champs privés — données de recherche (Phase A)

        private string[]   tMarques;
        private string[]   tCategories;
        private decimal[,] tPrix;

        #endregion

        // =====================================================================
        #region Champs privés — messages d'erreurs (Phase D)

        private string[] tMessagesErreurs;

        #endregion

        // =====================================================================
        #region Champs privés — expressions régulières (Phase E)

        private Regex rgx;

        #endregion

        // =====================================================================
        #region Champs privés — attributs de la transaction (Phase C)

        private int      idInt;
        private string   nomStr;
        private string   prenomStr;
        private string   adresseStr;
        private string   codePostalStr;
        private string   telephoneStr;
        private string   sportPratiqueStr;
        private string   niveauStr;
        private DateTime dateLivraisonDateTime;
        private string   categorieStr;
        private string   marqueStr;
        private decimal  prixDecimal;

        #endregion

        // =====================================================================
        #region Champs privés — date de paiement (Phase D)

        private DateTime datePaiement;

        #endregion

        // =====================================================================
        #region Champ public statique — compteur de transactions (Phase E)

        /// <summary>
        /// Compteur du nombre total de transactions enregistrées.
        /// Augmenté de 1 à chaque appel réussi à Enregistrer().
        /// Agit comme clé primaire auto-incrémentée.
        /// </summary>
        public static long nbTrans = 0;

        #endregion

        // =====================================================================
        #region Méthodes d'initialisation privées

        /// <summary>Initialise le tableau des marques d'équipements sportifs.</summary>
        private void InitMarques()
        {
            tMarques = new string[]
            {
                "Bauer",
                "Nike",
                "Adidas",
                "Wilson",
                "Rossignol"
            };
        }

        /// <summary>Initialise le tableau des catégories d'équipements sportifs.</summary>
        private void InitCategories()
        {
            tCategories = new string[]
            {
                "Hockey",
                "Soccer",
                "Basketball",
                "Tennis",
                "Ski"
            };
        }

        /// <summary>
        /// Initialise la matrice des prix selon la marque et la catégorie.
        /// Marques   : 0=Bauer  1=Nike  2=Adidas  3=Wilson  4=Rossignol
        /// Catégories : 0=Hockey 1=Soccer 2=Basketball 3=Tennis 4=Ski
        /// </summary>
        private void InitPrix()
        {
            tPrix = new decimal[,]
            {
            //              Hockey    Soccer   Basketball  Tennis    Ski
            /* Bauer     */ { 249.99m,  89.99m,  109.99m,  149.99m,  399.99m },
            /* Nike      */ { 199.99m, 119.99m,  139.99m,  179.99m,  349.99m },
            /* Adidas    */ { 189.99m, 109.99m,  129.99m,  159.99m,  329.99m },
            /* Wilson    */ { 219.99m,  99.99m,  119.99m,  199.99m,  279.99m },
            /* Rossignol */ { 279.99m,  79.99m,   99.99m,  139.99m,  449.99m }
            };
        }

        /// <summary>Initialise le tableau des messages d'erreurs de l'objet métier.</summary>
        private void InitMessagesErreurs()
        {
            tMessagesErreurs = new string[15];

            tMessagesErreurs[(int)CodesErreurs.NomObligatoire]
                = "Le nom est obligatoire.";
            tMessagesErreurs[(int)CodesErreurs.PrenomObligatoire]
                = "Le prénom est obligatoire.";
            tMessagesErreurs[(int)CodesErreurs.AdresseObligatoire]
                = "L'adresse est obligatoire.";
            tMessagesErreurs[(int)CodesErreurs.CodePostalObligatoire]
                = "Le code postal est obligatoire.";
            tMessagesErreurs[(int)CodesErreurs.CodePostalInvalide]
                = "Le code postal n'est pas valide. Format attendu : A1A 1A1.";
            tMessagesErreurs[(int)CodesErreurs.TelephoneObligatoire]
                = "Le numéro de téléphone est obligatoire.";
            tMessagesErreurs[(int)CodesErreurs.TelephoneInvalide]
                = "Le numéro de téléphone n'est pas valide. Format attendu : (000) 000-0000.";
            tMessagesErreurs[(int)CodesErreurs.SportPratiqueObligatoire]
                = "Le sport pratiqué est obligatoire.";
            tMessagesErreurs[(int)CodesErreurs.NiveauObligatoire]
                = "Le niveau est obligatoire.";
            tMessagesErreurs[(int)CodesErreurs.DateLivraisonInvalide]
                = "La date de livraison doit se situer dans les 15 jours "
                + "précédant ou suivant la date d'aujourd'hui (inclusivement).";
            tMessagesErreurs[(int)CodesErreurs.CategorieObligatoire]
                = "La catégorie d'équipement est obligatoire.";
            tMessagesErreurs[(int)CodesErreurs.CategorieInvalide]
                = "La catégorie sélectionnée n'est pas reconnue dans le système.";
            tMessagesErreurs[(int)CodesErreurs.MarqueObligatoire]
                = "La marque de l'équipement est obligatoire.";
            tMessagesErreurs[(int)CodesErreurs.MarqueInvalide]
                = "La marque sélectionnée n'est pas reconnue dans le système.";
            tMessagesErreurs[(int)CodesErreurs.PrixInvalide]
                = "Le prix doit être supérieur à zéro et correspondre "
                + "à la marque et à la catégorie sélectionnées.";
        }

        #endregion

        // =====================================================================
        #region Constructeurs

        /// <summary>
        /// Constructeur par défaut.
        /// Utilisé pour les techniques 2 et 3 (propriétés / Enregistrer avec params).
        /// </summary>
        public Transaction()
        {
            InitMessagesErreurs();
            InitMarques();
            InitCategories();
            InitPrix();
        }

        /// <summary>
        /// Constructeur avec paramètres — Technique 1.
        /// Les données passent par les propriétés pour déclencher la validation.
        /// IMPORTANT : categoriePrinc et marquePrinc doivent précéder prixPrinc.
        /// </summary>
        public Transaction(string   nomPrinc,
                           string   prenomPrinc,
                           string   adressePrinc,
                           string   codePostalPrinc,
                           string   telephonePrinc,
                           string   sportPratiquePrinc,
                           string   niveauPrinc,
                           DateTime dateLivraisonPrinc,
                           string   categoriePrinc,
                           string   marquePrinc,
                           decimal  prixPrinc)
        {
            InitMessagesErreurs();
            InitMarques();
            InitCategories();
            InitPrix();

            this.Nom           = nomPrinc;
            this.Prenom        = prenomPrinc;
            this.Adresse       = adressePrinc;
            this.CodePostal    = codePostalPrinc;
            this.Telephone     = telephonePrinc;
            this.SportPratique = sportPratiquePrinc;
            this.Niveau        = niveauPrinc;
            this.DateLivraison = dateLivraisonPrinc;
            this.Categorie     = categoriePrinc;
            this.Marque        = marquePrinc;
            this.Prix          = prixPrinc;
        }

        #endregion

        // =====================================================================
        #region Propriétés avec validation (Phase D & E)

        /// <summary>
        /// Identifiant unique de la transaction (lecture seule).
        /// Attribué automatiquement lors de l'enregistrement (Phase E).
        /// </summary>
        public int ID
        {
            get { return idInt; }
        }

        /// <summary>Nom du client. Obligatoire.</summary>
        /// <exception cref="ArgumentNullException">Si null.</exception>
        /// <exception cref="ArgumentException">Si vide après Trim.</exception>
        public string Nom
        {
            get { return nomStr; }
            set
            {
                if (value != null)
                {
                    value = value.Trim();
                    if (value != string.Empty)
                        nomStr = value;
                    else
                        throw new ArgumentException(
                            tMessagesErreurs[(int)CodesErreurs.NomObligatoire], "Nom");
                }
                else
                    throw new ArgumentNullException("Nom",
                        tMessagesErreurs[(int)CodesErreurs.NomObligatoire]);
            }
        }

        /// <summary>Prénom du client. Obligatoire.</summary>
        /// <exception cref="ArgumentNullException">Si null.</exception>
        /// <exception cref="ArgumentException">Si vide après Trim.</exception>
        public string Prenom
        {
            get { return prenomStr; }
            set
            {
                if (value != null)
                {
                    value = value.Trim();
                    if (value != string.Empty)
                        prenomStr = value;
                    else
                        throw new ArgumentException(
                            tMessagesErreurs[(int)CodesErreurs.PrenomObligatoire], "Prenom");
                }
                else
                    throw new ArgumentNullException("Prenom",
                        tMessagesErreurs[(int)CodesErreurs.PrenomObligatoire]);
            }
        }

        /// <summary>Adresse du client. Obligatoire.</summary>
        /// <exception cref="ArgumentNullException">Si null.</exception>
        /// <exception cref="ArgumentException">Si vide après Trim.</exception>
        public string Adresse
        {
            get { return adresseStr; }
            set
            {
                if (value != null)
                {
                    value = value.Trim();
                    if (value != string.Empty)
                        adresseStr = value;
                    else
                        throw new ArgumentException(
                            tMessagesErreurs[(int)CodesErreurs.AdresseObligatoire], "Adresse");
                }
                else
                    throw new ArgumentNullException("Adresse",
                        tMessagesErreurs[(int)CodesErreurs.AdresseObligatoire]);
            }
        }

        /// <summary>
        /// Code postal du client. Obligatoire et doit respecter le format canadien A1A 1A1.
        /// </summary>
        /// <exception cref="ArgumentNullException">Si null.</exception>
        /// <exception cref="ArgumentException">Si vide ou format invalide.</exception>
        public string CodePostal
        {
            get { return codePostalStr; }
            set
            {
                if (value != null)
                {
                    value = value.Trim();
                    if (value != string.Empty)
                    {
                        rgx = new Regex(REGEX_CODE_POSTAL, RegexOptions.IgnoreCase);
                        if (rgx.IsMatch(value))
                            codePostalStr = value.ToUpper();
                        else
                            throw new ArgumentException(
                                tMessagesErreurs[(int)CodesErreurs.CodePostalInvalide], "CodePostal");
                    }
                    else
                        throw new ArgumentException(
                            tMessagesErreurs[(int)CodesErreurs.CodePostalObligatoire], "CodePostal");
                }
                else
                    throw new ArgumentNullException("CodePostal",
                        tMessagesErreurs[(int)CodesErreurs.CodePostalObligatoire]);
            }
        }

        /// <summary>
        /// Numéro de téléphone canadien. Obligatoire et doit respecter le format (000) 000-0000.
        /// </summary>
        /// <exception cref="ArgumentNullException">Si null.</exception>
        /// <exception cref="ArgumentException">Si vide ou format invalide.</exception>
        public string Telephone
        {
            get { return telephoneStr; }
            set
            {
                if (value != null)
                {
                    value = value.Trim();
                    if (value != string.Empty)
                    {
                        rgx = new Regex(REGEX_TELEPHONE);
                        if (rgx.IsMatch(value))
                            telephoneStr = value;
                        else
                            throw new ArgumentException(
                                tMessagesErreurs[(int)CodesErreurs.TelephoneInvalide], "Telephone");
                    }
                    else
                        throw new ArgumentException(
                            tMessagesErreurs[(int)CodesErreurs.TelephoneObligatoire], "Telephone");
                }
                else
                    throw new ArgumentNullException("Telephone",
                        tMessagesErreurs[(int)CodesErreurs.TelephoneObligatoire]);
            }
        }

        /// <summary>Sport pratiqué par le client. Obligatoire.</summary>
        /// <exception cref="ArgumentNullException">Si null.</exception>
        /// <exception cref="ArgumentException">Si vide après Trim.</exception>
        public string SportPratique
        {
            get { return sportPratiqueStr; }
            set
            {
                if (value != null)
                {
                    value = value.Trim();
                    if (value != string.Empty)
                        sportPratiqueStr = value;
                    else
                        throw new ArgumentException(
                            tMessagesErreurs[(int)CodesErreurs.SportPratiqueObligatoire], "SportPratique");
                }
                else
                    throw new ArgumentNullException("SportPratique",
                        tMessagesErreurs[(int)CodesErreurs.SportPratiqueObligatoire]);
            }
        }

        /// <summary>Niveau du client. Obligatoire.</summary>
        /// <exception cref="ArgumentNullException">Si null.</exception>
        /// <exception cref="ArgumentException">Si vide après Trim.</exception>
        public string Niveau
        {
            get { return niveauStr; }
            set
            {
                if (value != null)
                {
                    value = value.Trim();
                    if (value != string.Empty)
                        niveauStr = value;
                    else
                        throw new ArgumentException(
                            tMessagesErreurs[(int)CodesErreurs.NiveauObligatoire], "Niveau");
                }
                else
                    throw new ArgumentNullException("Niveau",
                        tMessagesErreurs[(int)CodesErreurs.NiveauObligatoire]);
            }
        }

        /// <summary>
        /// Date de livraison. Doit être dans les 15 jours avant ou après aujourd'hui.
        /// Calcule automatiquement la date de paiement (livraison + 30 jours).
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Si hors de la plage valide.</exception>
        public DateTime DateLivraison
        {
            get { return dateLivraisonDateTime; }
            set
            {
                DateTime dateMin = DateTime.Today.AddDays(-15);
                DateTime dateMax = DateTime.Today.AddDays(15);

                if (value >= dateMin && value <= dateMax)
                {
                    dateLivraisonDateTime = value;
                    datePaiement          = dateLivraisonDateTime.AddDays(30);
                }
                else
                    throw new ArgumentOutOfRangeException("DateLivraison",
                        tMessagesErreurs[(int)CodesErreurs.DateLivraisonInvalide]);
            }
        }

        /// <summary>
        /// Date due du paiement — lecture seule.
        /// Calculée automatiquement : date de livraison + 30 jours.
        /// </summary>
        public DateTime DateDuePaiement
        {
            get { return datePaiement; }
        }

        /// <summary>
        /// Catégorie de l'équipement. Doit correspondre à une catégorie reconnue.
        /// </summary>
        /// <exception cref="ArgumentNullException">Si null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Si introuvable dans le tableau.</exception>
        public string Categorie
        {
            get { return categorieStr; }
            set
            {
                if (value != null)
                {
                    value = value.Trim();
                    if (Array.IndexOf(tCategories, value) != -1)
                        categorieStr = value;
                    else
                        throw new ArgumentOutOfRangeException("Categorie",
                            tMessagesErreurs[(int)CodesErreurs.CategorieInvalide]);
                }
                else
                    throw new ArgumentNullException("Categorie",
                        tMessagesErreurs[(int)CodesErreurs.CategorieObligatoire]);
            }
        }

        /// <summary>
        /// Marque de l'équipement. Doit correspondre à une marque reconnue.
        /// </summary>
        /// <exception cref="ArgumentNullException">Si null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Si introuvable dans le tableau.</exception>
        public string Marque
        {
            get { return marqueStr; }
            set
            {
                if (value != null)
                {
                    value = value.Trim();
                    if (Array.IndexOf(tMarques, value) != -1)
                        marqueStr = value;
                    else
                        throw new ArgumentOutOfRangeException("Marque",
                            tMessagesErreurs[(int)CodesErreurs.MarqueInvalide]);
                }
                else
                    throw new ArgumentNullException("Marque",
                        tMessagesErreurs[(int)CodesErreurs.MarqueObligatoire]);
            }
        }

        /// <summary>
        /// Prix de la transaction. Doit être positif et correspondre
        /// à la marque et catégorie définies. Définir Marque et Catégorie AVANT.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Si ≤ 0.</exception>
        /// <exception cref="ArgumentNullException">Si Marque ou Catégorie non définie.</exception>
        /// <exception cref="ArgumentException">Si ne correspond pas à la matrice des prix.</exception>
        public decimal Prix
        {
            get { return prixDecimal; }
            set
            {
                if (value > 0)
                {
                    if (!string.IsNullOrEmpty(marqueStr) && !string.IsNullOrEmpty(categorieStr))
                    {
                        int indiceMarque    = Array.IndexOf(tMarques,    marqueStr);
                        int indiceCategorie = Array.IndexOf(tCategories, categorieStr);

                        if (tPrix[indiceMarque, indiceCategorie] == value)
                            prixDecimal = value;
                        else
                            throw new ArgumentException(
                                tMessagesErreurs[(int)CodesErreurs.PrixInvalide], "Prix");
                    }
                    else
                        throw new ArgumentNullException("Prix",
                            "La marque et la catégorie doivent être définies avant le prix.");
                }
                else
                    throw new ArgumentOutOfRangeException("Prix",
                        tMessagesErreurs[(int)CodesErreurs.PrixInvalide]);
            }
        }

        #endregion

        // =====================================================================
        #region Méthodes publiques — données de recherche (Phase A & B)

        /// <summary>Retourne le tableau des marques d'équipements sportifs.</summary>
        public string[] GetMarques()
        {
            return tMarques;
        }

        /// <summary>Retourne le tableau des catégories d'équipements sportifs.</summary>
        public string[] GetCategories()
        {
            return tCategories;
        }

        /// <summary>
        /// Retourne le prix selon les indices de la marque et de la catégorie.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Si un indice est hors limites.</exception>
        public decimal GetPrix(int indiceMarque, int indiceCategorie)
        {
            if (indiceMarque < 0 || indiceMarque >= tMarques.Length)
                throw new ArgumentOutOfRangeException("indiceMarque",
                    "L'indice de la marque est hors des limites du tableau.");

            if (indiceCategorie < 0 || indiceCategorie >= tCategories.Length)
                throw new ArgumentOutOfRangeException("indiceCategorie",
                    "L'indice de la catégorie est hors des limites du tableau.");

            return tPrix[indiceMarque, indiceCategorie];
        }

        /// <summary>
        /// Retourne le prix selon le nom de la marque et le nom de la catégorie.
        /// </summary>
        /// <exception cref="ArgumentException">Si la marque ou catégorie n'existe pas.</exception>
        public decimal GetPrix(string marque, string categorie)
        {
            int positionMarque    = Array.IndexOf(tMarques,    marque);
            int positionCategorie = Array.IndexOf(tCategories, categorie);

            if (positionMarque == -1)
                throw new ArgumentException(
                    "La marque « " + marque + " » n'est pas reconnue.", "marque");

            if (positionCategorie == -1)
                throw new ArgumentException(
                    "La catégorie « " + categorie + " » n'est pas reconnue.", "categorie");

            return tPrix[positionMarque, positionCategorie];
        }

        #endregion

        // =====================================================================
        #region Méthodes Enregistrer (Phase C & E)

        /// <summary>
        /// Enregistre la transaction et incrémente le compteur statique nbTrans.
        /// L'ID de la transaction est attribué automatiquement.
        /// </summary>
        public void Enregistrer()
        {
            // Incrémenter le compteur et attribuer l'ID (Phase E)
            nbTrans++;
            idInt = (int)nbTrans;

            Console.WriteLine("=== Transaction enregistrée ===");
            Console.WriteLine("ID              : " + ID);
            Console.WriteLine("Nom             : " + Nom);
            Console.WriteLine("Prénom          : " + Prenom);
            Console.WriteLine("Adresse         : " + Adresse);
            Console.WriteLine("Code postal     : " + CodePostal);
            Console.WriteLine("Téléphone       : " + Telephone);
            Console.WriteLine("Sport pratiqué  : " + SportPratique);
            Console.WriteLine("Niveau          : " + Niveau);
            Console.WriteLine("Date livraison  : " + DateLivraison.ToString("D"));
            Console.WriteLine("Catégorie       : " + Categorie);
            Console.WriteLine("Marque          : " + Marque);
            Console.WriteLine("Prix            : " + Prix.ToString("C"));
            Console.WriteLine("Date paiement   : " + DateDuePaiement.ToString("D"));
            Console.WriteLine("Nb transactions : " + nbTrans);
            Console.WriteLine("================================");
        }

        /// <summary>
        /// Enregistre la transaction avec paramètres — Technique 3.
        /// IMPORTANT : categoriePrinc et marquePrinc doivent précéder prixPrinc.
        /// </summary>
        public void Enregistrer(string   nomPrinc,
                                string   prenomPrinc,
                                string   adressePrinc,
                                string   codePostalPrinc,
                                string   telephonePrinc,
                                string   sportPratiquePrinc,
                                string   niveauPrinc,
                                DateTime dateLivraisonPrinc,
                                string   categoriePrinc,
                                string   marquePrinc,
                                decimal  prixPrinc)
        {
            this.Nom           = nomPrinc;
            this.Prenom        = prenomPrinc;
            this.Adresse       = adressePrinc;
            this.CodePostal    = codePostalPrinc;
            this.Telephone     = telephonePrinc;
            this.SportPratique = sportPratiquePrinc;
            this.Niveau        = niveauPrinc;
            this.DateLivraison = dateLivraisonPrinc;
            this.Categorie     = categoriePrinc;
            this.Marque        = marquePrinc;
            this.Prix          = prixPrinc;

            Enregistrer();
        }

        #endregion
    }
}
