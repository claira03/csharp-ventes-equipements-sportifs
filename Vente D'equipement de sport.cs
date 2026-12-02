//PROGRAMMEUSES : REBECCA ET CLAIRA
// DERNIERS MISE A JOUR : 12 Avril 2026
using System;
using System.ComponentModel;
using System.Globalization;
using System.Net;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Transaction;
using Types;
using Ventes_d_equipements_de_sports;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace Ventes_d_equipements_de_sports
{
    /// <summary>
    /// Formulaire principal de l'application Ventes d'équipements sportifs.
    /// Permet de saisir les informations d'un client et d'une transaction.
    /// </summary>
    public partial class equipementForm : Form
    {
        #region Champs privés

        private Transaction.Transaction oTrans;
        private Types.Types             oTypes;

        #endregion

        #region Constructeur

        /// <summary>
        /// Constructeur du formulaire principal.
        /// </summary>
        public equipementForm()
        {
            InitializeComponent();
        }

        #endregion

        #region Événements du formulaire

        /// <summary>
        /// Initialise toutes les données au chargement du formulaire.
        /// </summary>
        private void equipementForm_Load(object sender, EventArgs e)
        {
            try
            {
                EquipementsGeneraleClass.InitMessages();

                oTrans = new Transaction.Transaction();

                marquesComboBox.Items.AddRange(oTrans.GetMarques());
                marquesComboBox.SelectedIndex = 0;

                categoriesComboBox.Items.AddRange(oTrans.GetCategories());
                categoriesComboBox.SelectedIndex = 0;

                oTypes = new Types.Types();

                sportPratiqueComboBox.Items.AddRange(
                    oTypes.GetSportsNiveaux(Types.Types.CodeTypes.Sports));
                sportPratiqueComboBox.SelectedIndex = 0;

                niveauComboBox.Items.AddRange(
                    oTypes.GetSportsNiveaux(Types.Types.CodeTypes.Niveaux));
                niveauComboBox.SelectedIndex = 0;
            }
            catch (ArgumentOutOfRangeException ex)
            {
                MessageBox.Show("Erreur de valeur hors limites : " + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    EquipementsGeneraleClass.tMessages[
                        (int)EquipementsGeneraleClass.CodesErreurs.ErreurIndeterminee]
                    + "\n\n" + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Événements des contrôles

        /// <summary>
        /// Met à jour le prix affiché lorsque la marque ou la catégorie change.
        /// Méthode partagée par les deux ComboBox de transaction.
        /// </summary>
        private void marquesOuCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (marquesComboBox.SelectedIndex != -1 && categoriesComboBox.SelectedIndex != -1)
            {
                try
                {
                    decimal prix = oTrans.GetPrix(
                        marquesComboBox.SelectedIndex,
                        categoriesComboBox.SelectedIndex);

                    prixValueLabel.Text = prix.ToString("C");
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    MessageBox.Show("Indice hors limites : " + ex.Message,
                        "Erreur de sélection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    prixValueLabel.Text = "$0.00";
                }
                catch (ArgumentException ex)
                {
                    MessageBox.Show("Valeur non reconnue : " + ex.Message,
                        "Erreur de sélection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    prixValueLabel.Text = "$0.00";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        EquipementsGeneraleClass.tMessages[
                            (int)EquipementsGeneraleClass.CodesErreurs.ErreurIndeterminee]
                        + "\n\n" + ex.Message,
                        "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Sélectionne tout le texte d'un MaskedTextBox lorsqu'il reçoit le focus.
        /// Méthode partagée par codePostalMaskedTextBox et telephoneMaskedTextBox.
        /// </summary>
        private void MaskedTextBox_Enter(object sender, EventArgs e)
        {
            MaskedTextBox mtb = (MaskedTextBox)sender;
            mtb.SelectAll();
        }

        /// <summary>
        /// Valide la date de livraison saisie dans le DateTimePicker.
        /// La date doit se situer dans les 15 jours précédant ou suivant aujourd'hui.
        /// Si la date est invalide, elle est réinitialisée à aujourd'hui.
        /// </summary>
        private void dateLivraisonDateTimePicker_Validating(object sender, CancelEventArgs e)
        {
            if (!ValiderDateLivraison())
            {
                e.Cancel = true;

                DateTime dateMin = DateTime.Today.AddDays(-15);
                DateTime dateMax = DateTime.Today.AddDays(15);

                MessageBox.Show(
                    "La date de livraison doit se situer entre le "
                    + dateMin.ToString("D") + " et le " + dateMax.ToString("D") + ".",
                    "Date de livraison invalide",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                dateLivraisonDateTimePicker.Value = DateTime.Today;
            }
        }

        #endregion

        #region Méthodes privées

        /// <summary>
        /// Vérifie que la date de livraison sélectionnée dans le DateTimePicker
        /// se situe dans les 15 jours précédant ou suivant la date d'aujourd'hui.
        /// </summary>
        /// <returns>True si la date est valide, false sinon.</returns>
        private bool ValiderDateLivraison()
        {
            DateTime dateMin = DateTime.Today.AddDays(-15);
            DateTime dateMax = DateTime.Today.AddDays(15);

            return dateLivraisonDateTimePicker.Value >= dateMin
                && dateLivraisonDateTimePicker.Value <= dateMax;
        }

        #endregion

        #region Boutons et menu Enregistrer

        /// <summary>
        /// Enregistre la transaction en démontrant les 3 techniques de transmission
        /// de données. Affiche la date due du paiement après l'enregistrement.
        /// </summary>
        private void enregistrerButton_Click(object sender, EventArgs e)
        {
            // Déclencher les validations (dont dateLivraisonDateTimePicker_Validating)
            if (!this.ValidateChildren())
                return;

            try
            {
                decimal prixSaisi = decimal.Parse(
                    prixValueLabel.Text, NumberStyles.Currency);

                // ── Technique 1 : Constructeur avec paramètres ────────────────
                Transaction.Transaction oTransTech1 = new Transaction.Transaction(
                    nomTextBox.Text,
                    prenomTextBox.Text,
                    adresseTextBox.Text,
                    codePostalMaskedTextBox.Text,
                    telephoneMaskedTextBox.Text,
                    sportPratiqueComboBox.SelectedItem.ToString(),
                    niveauComboBox.SelectedItem.ToString(),
                    dateLivraisonDateTimePicker.Value,
                    categoriesComboBox.SelectedItem.ToString(),
                    marquesComboBox.SelectedItem.ToString(),
                    prixSaisi);
                oTransTech1.Enregistrer();

                // ── Technique 2 : Propriétés ──────────────────────────────────
                // IMPORTANT : Categorie et Marque doivent être définis avant Prix
                Transaction.Transaction oTransTech2 = new Transaction.Transaction();
                oTransTech2.Nom           = nomTextBox.Text;
                oTransTech2.Prenom        = prenomTextBox.Text;
                oTransTech2.Adresse       = adresseTextBox.Text;
                oTransTech2.CodePostal    = codePostalMaskedTextBox.Text;
                oTransTech2.Telephone     = telephoneMaskedTextBox.Text;
                oTransTech2.SportPratique = sportPratiqueComboBox.SelectedItem.ToString();
                oTransTech2.Niveau        = niveauComboBox.SelectedItem.ToString();
                oTransTech2.DateLivraison = dateLivraisonDateTimePicker.Value;
                oTransTech2.Categorie     = categoriesComboBox.SelectedItem.ToString();
                oTransTech2.Marque        = marquesComboBox.SelectedItem.ToString();
                oTransTech2.Prix          = prixSaisi;
                oTransTech2.Enregistrer();

                // ── Technique 3 : Enregistrer avec paramètres ─────────────────
                Transaction.Transaction oTransTech3 = new Transaction.Transaction();
                oTransTech3.Enregistrer(
                    nomTextBox.Text,
                    prenomTextBox.Text,
                    adresseTextBox.Text,
                    codePostalMaskedTextBox.Text,
                    telephoneMaskedTextBox.Text,
                    sportPratiqueComboBox.SelectedItem.ToString(),
                    niveauComboBox.SelectedItem.ToString(),
                    dateLivraisonDateTimePicker.Value,
                    categoriesComboBox.SelectedItem.ToString(),
                    marquesComboBox.SelectedItem.ToString(),
                    prixSaisi);

                // ── Afficher la date due du paiement sur le formulaire ─────────
                datePaiementValueLabel.Text =
                    oTransTech1.DateDuePaiement.ToString("D");

                MessageBox.Show(
                    "Transaction enregistrée avec succès!\n\n" +
                    "Date due du paiement : " + oTransTech1.DateDuePaiement.ToString("D"),
                    "Succès",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (ArgumentNullException ex)
            {
                MessageBox.Show("Champ obligatoire manquant : " + ex.Message,
                    "Données manquantes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                MessageBox.Show("Valeur hors limites : " + ex.Message,
                    "Valeur invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show("Donnée invalide : " + ex.Message,
                    "Erreur de validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (FormatException)
            {
                MessageBox.Show("Le prix affiché n'est pas dans un format valide.",
                    "Erreur de format", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    EquipementsGeneraleClass.tMessages[
                        (int)EquipementsGeneraleClass.CodesErreurs.ErreurIndeterminee]
                    + "\n\n" + ex.Message,
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>Ferme l'application.</summary>
        private void quitterButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        #region Menu

        /// <summary>Menu Fichier > Enregistrer.</summary>
        private void enregistrerMenuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            enregistrerButton_Click(sender, e);
        }

        /// <summary>Menu Fichier > Quitter.</summary>
        private void quitterMenuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>Menu Aide > À propos de...</summary>
        private void aProposToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AboutBox boiteAPropos = new AboutBox();
            boiteAPropos.ShowDialog();
        }

        #endregion
    }
}





