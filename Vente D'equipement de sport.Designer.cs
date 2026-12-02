//PROGRAMMEUSES : REBECCA ET CLAIRA
// DERNIERS MISE A JOUR : 12 Avril 2026
namespace Ventes_d_equipements_de_sports
{
    partial class equipementForm
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.fichierToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.enregistrerMenuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.separateurToolStripMenuItem = new System.Windows.Forms.ToolStripSeparator();
            this.quitterMenuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aideToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aProposToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.logoPictureBox = new System.Windows.Forms.PictureBox();
            this.sousTitreLabel = new System.Windows.Forms.Label();
            this.titleLabel = new System.Windows.Forms.Label();
            this.clientGroupBox = new System.Windows.Forms.GroupBox();
            this.nomLabel = new System.Windows.Forms.Label();
            this.nomTextBox = new System.Windows.Forms.TextBox();
            this.prenomLabel = new System.Windows.Forms.Label();
            this.prenomTextBox = new System.Windows.Forms.TextBox();
            this.adresseLabel = new System.Windows.Forms.Label();
            this.adresseTextBox = new System.Windows.Forms.TextBox();
            this.codePostalLabel = new System.Windows.Forms.Label();
            this.codePostalMaskedTextBox = new System.Windows.Forms.MaskedTextBox();
            this.telephoneLabel = new System.Windows.Forms.Label();
            this.telephoneMaskedTextBox = new System.Windows.Forms.MaskedTextBox();
            this.sportPratiqueLabel = new System.Windows.Forms.Label();
            this.sportPratiqueComboBox = new System.Windows.Forms.ComboBox();
            this.niveauLabel = new System.Windows.Forms.Label();
            this.niveauComboBox = new System.Windows.Forms.ComboBox();
            this.transactionGroupBox = new System.Windows.Forms.GroupBox();
            this.dateLivraisonLabel = new System.Windows.Forms.Label();
            this.dateLivraisonDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.categorieLabel = new System.Windows.Forms.Label();
            this.categoriesComboBox = new System.Windows.Forms.ComboBox();
            this.marqueLabel = new System.Windows.Forms.Label();
            this.marquesComboBox = new System.Windows.Forms.ComboBox();
            this.prixLabel = new System.Windows.Forms.Label();
            this.prixValueLabel = new System.Windows.Forms.Label();
            this.enregistrerButton = new System.Windows.Forms.Button();
            this.quitterButton = new System.Windows.Forms.Button();
            this.accentPanel = new System.Windows.Forms.Panel();
            this.menuStrip.SuspendLayout();
            this.headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).BeginInit();
            this.clientGroupBox.SuspendLayout();
            this.transactionGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(94)))), ((int)(((byte)(32)))));
            this.menuStrip.ForeColor = System.Drawing.Color.White;
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fichierToolStripMenuItem,
            this.aideToolStripMenuItem});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip.Size = new System.Drawing.Size(735, 24);
            this.menuStrip.TabIndex = 0;
            // 
            // fichierToolStripMenuItem
            // 
            this.fichierToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.enregistrerMenuToolStripMenuItem,
            this.separateurToolStripMenuItem,
            this.quitterMenuToolStripMenuItem});
            this.fichierToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.fichierToolStripMenuItem.Name = "fichierToolStripMenuItem";
            this.fichierToolStripMenuItem.Size = new System.Drawing.Size(54, 20);
            this.fichierToolStripMenuItem.Text = "&Fichier";
            // 
            // enregistrerMenuToolStripMenuItem
            // 
            this.enregistrerMenuToolStripMenuItem.Name = "enregistrerMenuToolStripMenuItem";
            this.enregistrerMenuToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.enregistrerMenuToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
            this.enregistrerMenuToolStripMenuItem.Text = "&Enregistrer";
            this.enregistrerMenuToolStripMenuItem.Click += new System.EventHandler(this.enregistrerMenuToolStripMenuItem_Click);
            // 
            // separateurToolStripMenuItem
            // 
            this.separateurToolStripMenuItem.Name = "separateurToolStripMenuItem";
            this.separateurToolStripMenuItem.Size = new System.Drawing.Size(167, 6);
            // 
            // quitterMenuToolStripMenuItem
            // 
            this.quitterMenuToolStripMenuItem.Name = "quitterMenuToolStripMenuItem";
            this.quitterMenuToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4)));
            this.quitterMenuToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
            this.quitterMenuToolStripMenuItem.Text = "&Quitter";
            this.quitterMenuToolStripMenuItem.Click += new System.EventHandler(this.quitterMenuToolStripMenuItem_Click);
            // 
            // aideToolStripMenuItem
            // 
            this.aideToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aProposToolStripMenuItem});
            this.aideToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.aideToolStripMenuItem.Name = "aideToolStripMenuItem";
            this.aideToolStripMenuItem.Size = new System.Drawing.Size(43, 20);
            this.aideToolStripMenuItem.Text = "&Aide";
            // 
            // aProposToolStripMenuItem
            // 
            this.aProposToolStripMenuItem.Name = "aProposToolStripMenuItem";
            this.aProposToolStripMenuItem.Size = new System.Drawing.Size(147, 22);
            this.aProposToolStripMenuItem.Text = "&À propos de...";
            this.aProposToolStripMenuItem.Click += new System.EventHandler(this.aProposToolStripMenuItem_Click);
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(94)))), ((int)(((byte)(32)))));
            this.headerPanel.Controls.Add(this.logoPictureBox);
            this.headerPanel.Controls.Add(this.sousTitreLabel);
            this.headerPanel.Controls.Add(this.titleLabel);
            this.headerPanel.Location = new System.Drawing.Point(0, 21);
            this.headerPanel.Margin = new System.Windows.Forms.Padding(2);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(735, 130);
            this.headerPanel.TabIndex = 1;
            // 
            // logoPictureBox
            // 
            this.logoPictureBox.BackColor = System.Drawing.Color.Transparent;
            this.logoPictureBox.Image = global::Ventes_d_equipements_de_sports.Properties.Resources.logo;
            this.logoPictureBox.Location = new System.Drawing.Point(76, 5);
            this.logoPictureBox.Margin = new System.Windows.Forms.Padding(2);
            this.logoPictureBox.Name = "logoPictureBox";
            this.logoPictureBox.Size = new System.Drawing.Size(151, 117);
            this.logoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logoPictureBox.TabIndex = 2;
            this.logoPictureBox.TabStop = false;
            // 
            // sousTitreLabel
            // 
            this.sousTitreLabel.BackColor = System.Drawing.Color.Transparent;
            this.sousTitreLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.sousTitreLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(255)))), ((int)(((byte)(200)))));
            this.sousTitreLabel.Location = new System.Drawing.Point(171, 81);
            this.sousTitreLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.sousTitreLabel.Name = "sousTitreLabel";
            this.sousTitreLabel.Size = new System.Drawing.Size(481, 24);
            this.sousTitreLabel.TabIndex = 1;
            this.sousTitreLabel.Text = "Votre spécialiste en équipements de sport depuis 2005";
            this.sousTitreLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // titleLabel
            // 
            this.titleLabel.BackColor = System.Drawing.Color.Transparent;
            this.titleLabel.Font = new System.Drawing.Font("Arial Narrow", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleLabel.ForeColor = System.Drawing.Color.White;
            this.titleLabel.Location = new System.Drawing.Point(231, 32);
            this.titleLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(401, 49);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Ventes d\'équipements sportifs";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // clientGroupBox
            // 
            this.clientGroupBox.Controls.Add(this.nomLabel);
            this.clientGroupBox.Controls.Add(this.nomTextBox);
            this.clientGroupBox.Controls.Add(this.prenomLabel);
            this.clientGroupBox.Controls.Add(this.prenomTextBox);
            this.clientGroupBox.Controls.Add(this.adresseLabel);
            this.clientGroupBox.Controls.Add(this.adresseTextBox);
            this.clientGroupBox.Controls.Add(this.codePostalLabel);
            this.clientGroupBox.Controls.Add(this.codePostalMaskedTextBox);
            this.clientGroupBox.Controls.Add(this.telephoneLabel);
            this.clientGroupBox.Controls.Add(this.telephoneMaskedTextBox);
            this.clientGroupBox.Controls.Add(this.sportPratiqueLabel);
            this.clientGroupBox.Controls.Add(this.sportPratiqueComboBox);
            this.clientGroupBox.Controls.Add(this.niveauLabel);
            this.clientGroupBox.Controls.Add(this.niveauComboBox);
            this.clientGroupBox.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.clientGroupBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(94)))), ((int)(((byte)(32)))));
            this.clientGroupBox.Location = new System.Drawing.Point(15, 167);
            this.clientGroupBox.Margin = new System.Windows.Forms.Padding(2);
            this.clientGroupBox.Name = "clientGroupBox";
            this.clientGroupBox.Padding = new System.Windows.Forms.Padding(8);
            this.clientGroupBox.Size = new System.Drawing.Size(341, 280);
            this.clientGroupBox.TabIndex = 2;
            this.clientGroupBox.TabStop = false;
            this.clientGroupBox.Text = "Client";
            // 
            // nomLabel
            // 
            this.nomLabel.AutoSize = true;
            this.nomLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nomLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.nomLabel.Location = new System.Drawing.Point(11, 31);
            this.nomLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.nomLabel.Name = "nomLabel";
            this.nomLabel.Size = new System.Drawing.Size(40, 15);
            this.nomLabel.TabIndex = 0;
            this.nomLabel.Text = "Nom :";
            // 
            // nomTextBox
            // 
            this.nomTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nomTextBox.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nomTextBox.Location = new System.Drawing.Point(120, 28);
            this.nomTextBox.Margin = new System.Windows.Forms.Padding(2);
            this.nomTextBox.Name = "nomTextBox";
            this.nomTextBox.Size = new System.Drawing.Size(210, 24);
            this.nomTextBox.TabIndex = 0;
            // 
            // prenomLabel
            // 
            this.prenomLabel.AutoSize = true;
            this.prenomLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.prenomLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.prenomLabel.Location = new System.Drawing.Point(11, 63);
            this.prenomLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.prenomLabel.Name = "prenomLabel";
            this.prenomLabel.Size = new System.Drawing.Size(55, 15);
            this.prenomLabel.TabIndex = 2;
            this.prenomLabel.Text = "Prénom :";
            // 
            // prenomTextBox
            // 
            this.prenomTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.prenomTextBox.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.prenomTextBox.Location = new System.Drawing.Point(120, 60);
            this.prenomTextBox.Margin = new System.Windows.Forms.Padding(2);
            this.prenomTextBox.Name = "prenomTextBox";
            this.prenomTextBox.Size = new System.Drawing.Size(210, 24);
            this.prenomTextBox.TabIndex = 1;
            // 
            // adresseLabel
            // 
            this.adresseLabel.AutoSize = true;
            this.adresseLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.adresseLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.adresseLabel.Location = new System.Drawing.Point(11, 96);
            this.adresseLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.adresseLabel.Name = "adresseLabel";
            this.adresseLabel.Size = new System.Drawing.Size(54, 15);
            this.adresseLabel.TabIndex = 4;
            this.adresseLabel.Text = "Adresse :";
            // 
            // adresseTextBox
            // 
            this.adresseTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.adresseTextBox.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.adresseTextBox.Location = new System.Drawing.Point(120, 93);
            this.adresseTextBox.Margin = new System.Windows.Forms.Padding(2);
            this.adresseTextBox.Name = "adresseTextBox";
            this.adresseTextBox.Size = new System.Drawing.Size(210, 24);
            this.adresseTextBox.TabIndex = 2;
            // 
            // codePostalLabel
            // 
            this.codePostalLabel.AutoSize = true;
            this.codePostalLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.codePostalLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.codePostalLabel.Location = new System.Drawing.Point(11, 128);
            this.codePostalLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.codePostalLabel.Name = "codePostalLabel";
            this.codePostalLabel.Size = new System.Drawing.Size(76, 15);
            this.codePostalLabel.TabIndex = 6;
            this.codePostalLabel.Text = "Code postal :";
            // 
            // codePostalMaskedTextBox
            // 
            this.codePostalMaskedTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.codePostalMaskedTextBox.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.codePostalMaskedTextBox.Location = new System.Drawing.Point(120, 125);
            this.codePostalMaskedTextBox.Margin = new System.Windows.Forms.Padding(2);
            this.codePostalMaskedTextBox.Mask = ">L0L 0L0";
            this.codePostalMaskedTextBox.Name = "codePostalMaskedTextBox";
            this.codePostalMaskedTextBox.Size = new System.Drawing.Size(83, 24);
            this.codePostalMaskedTextBox.TabIndex = 3;
            this.codePostalMaskedTextBox.Enter += new System.EventHandler(this.MaskedTextBox_Enter);
            // 
            // telephoneLabel
            // 
            this.telephoneLabel.AutoSize = true;
            this.telephoneLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.telephoneLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.telephoneLabel.Location = new System.Drawing.Point(11, 161);
            this.telephoneLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.telephoneLabel.Name = "telephoneLabel";
            this.telephoneLabel.Size = new System.Drawing.Size(68, 15);
            this.telephoneLabel.TabIndex = 8;
            this.telephoneLabel.Text = "Téléphone :";
            // 
            // telephoneMaskedTextBox
            // 
            this.telephoneMaskedTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.telephoneMaskedTextBox.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.telephoneMaskedTextBox.Location = new System.Drawing.Point(120, 158);
            this.telephoneMaskedTextBox.Margin = new System.Windows.Forms.Padding(2);
            this.telephoneMaskedTextBox.Mask = "(000) 000-0000";
            this.telephoneMaskedTextBox.Name = "telephoneMaskedTextBox";
            this.telephoneMaskedTextBox.Size = new System.Drawing.Size(120, 24);
            this.telephoneMaskedTextBox.TabIndex = 4;
            this.telephoneMaskedTextBox.Enter += new System.EventHandler(this.MaskedTextBox_Enter);
            // 
            // sportPratiqueLabel
            // 
            this.sportPratiqueLabel.AutoSize = true;
            this.sportPratiqueLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.sportPratiqueLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.sportPratiqueLabel.Location = new System.Drawing.Point(11, 202);
            this.sportPratiqueLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.sportPratiqueLabel.Name = "sportPratiqueLabel";
            this.sportPratiqueLabel.Size = new System.Drawing.Size(88, 15);
            this.sportPratiqueLabel.TabIndex = 10;
            this.sportPratiqueLabel.Text = "Sport pratiqué :";
            // 
            // sportPratiqueComboBox
            // 
            this.sportPratiqueComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.sportPratiqueComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.sportPratiqueComboBox.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.sportPratiqueComboBox.FormattingEnabled = true;
            this.sportPratiqueComboBox.Location = new System.Drawing.Point(120, 198);
            this.sportPratiqueComboBox.Margin = new System.Windows.Forms.Padding(2);
            this.sportPratiqueComboBox.Name = "sportPratiqueComboBox";
            this.sportPratiqueComboBox.Size = new System.Drawing.Size(211, 25);
            this.sportPratiqueComboBox.TabIndex = 5;
            // 
            // niveauLabel
            // 
            this.niveauLabel.AutoSize = true;
            this.niveauLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.niveauLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.niveauLabel.Location = new System.Drawing.Point(11, 242);
            this.niveauLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.niveauLabel.Name = "niveauLabel";
            this.niveauLabel.Size = new System.Drawing.Size(50, 15);
            this.niveauLabel.TabIndex = 12;
            this.niveauLabel.Text = "Niveau :";
            // 
            // niveauComboBox
            // 
            this.niveauComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.niveauComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.niveauComboBox.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.niveauComboBox.FormattingEnabled = true;
            this.niveauComboBox.Location = new System.Drawing.Point(120, 239);
            this.niveauComboBox.Margin = new System.Windows.Forms.Padding(2);
            this.niveauComboBox.Name = "niveauComboBox";
            this.niveauComboBox.Size = new System.Drawing.Size(211, 25);
            this.niveauComboBox.TabIndex = 6;
            // 
            // transactionGroupBox
            // 
            this.transactionGroupBox.Controls.Add(this.dateLivraisonLabel);
            this.transactionGroupBox.Controls.Add(this.dateLivraisonDateTimePicker);
            this.transactionGroupBox.Controls.Add(this.categorieLabel);
            this.transactionGroupBox.Controls.Add(this.categoriesComboBox);
            this.transactionGroupBox.Controls.Add(this.marqueLabel);
            this.transactionGroupBox.Controls.Add(this.marquesComboBox);
            this.transactionGroupBox.Controls.Add(this.prixLabel);
            this.transactionGroupBox.Controls.Add(this.prixValueLabel);
            this.transactionGroupBox.Controls.Add(this.datePaiementTitleLabel);
            this.transactionGroupBox.Controls.Add(this.datePaiementValueLabel);
            this.transactionGroupBox.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.transactionGroupBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(94)))), ((int)(((byte)(32)))));
            this.transactionGroupBox.Location = new System.Drawing.Point(375, 167);
            this.transactionGroupBox.Margin = new System.Windows.Forms.Padding(2);
            this.transactionGroupBox.Name = "transactionGroupBox";
            this.transactionGroupBox.Padding = new System.Windows.Forms.Padding(8);
            this.transactionGroupBox.Size = new System.Drawing.Size(345, 260);
            this.transactionGroupBox.TabIndex = 3;
            this.transactionGroupBox.TabStop = false;
            this.transactionGroupBox.Text = "Transaction";
            // 
            // dateLivraisonLabel
            // 
            this.dateLivraisonLabel.AutoSize = true;
            this.dateLivraisonLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dateLivraisonLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.dateLivraisonLabel.Location = new System.Drawing.Point(11, 31);
            this.dateLivraisonLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.dateLivraisonLabel.Name = "dateLivraisonLabel";
            this.dateLivraisonLabel.Size = new System.Drawing.Size(100, 15);
            this.dateLivraisonLabel.TabIndex = 0;
            this.dateLivraisonLabel.Text = "Date de livraison :";
            // 
            // dateLivraisonDateTimePicker
            // 
            this.dateLivraisonDateTimePicker.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dateLivraisonDateTimePicker.Location = new System.Drawing.Point(128, 28);
            this.dateLivraisonDateTimePicker.Margin = new System.Windows.Forms.Padding(2);
            this.dateLivraisonDateTimePicker.Name = "dateLivraisonDateTimePicker";
            this.dateLivraisonDateTimePicker.Size = new System.Drawing.Size(207, 24);
            this.dateLivraisonDateTimePicker.TabIndex = 7;
            // 
            // categorieLabel
            // 
            this.categorieLabel.AutoSize = true;
            this.categorieLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.categorieLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.categorieLabel.Location = new System.Drawing.Point(11, 73);
            this.categorieLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.categorieLabel.Name = "categorieLabel";
            this.categorieLabel.Size = new System.Drawing.Size(64, 15);
            this.categorieLabel.TabIndex = 2;
            this.categorieLabel.Text = "Catégorie :";
            // 
            // categoriesComboBox
            // 
            this.categoriesComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.categoriesComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.categoriesComboBox.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.categoriesComboBox.FormattingEnabled = true;
            this.categoriesComboBox.Location = new System.Drawing.Point(128, 70);
            this.categoriesComboBox.Margin = new System.Windows.Forms.Padding(2);
            this.categoriesComboBox.Name = "categoriesComboBox";
            this.categoriesComboBox.Size = new System.Drawing.Size(162, 25);
            this.categoriesComboBox.TabIndex = 8;
            this.categoriesComboBox.SelectedIndexChanged += new System.EventHandler(this.marquesOuCategories_SelectedIndexChanged);
            // 
            // marqueLabel
            // 
            this.marqueLabel.AutoSize = true;
            this.marqueLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.marqueLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.marqueLabel.Location = new System.Drawing.Point(11, 116);
            this.marqueLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.marqueLabel.Name = "marqueLabel";
            this.marqueLabel.Size = new System.Drawing.Size(54, 15);
            this.marqueLabel.TabIndex = 4;
            this.marqueLabel.Text = "Marque :";
            // 
            // marquesComboBox
            // 
            this.marquesComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.marquesComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.marquesComboBox.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.marquesComboBox.FormattingEnabled = true;
            this.marquesComboBox.Location = new System.Drawing.Point(128, 113);
            this.marquesComboBox.Margin = new System.Windows.Forms.Padding(2);
            this.marquesComboBox.Name = "marquesComboBox";
            this.marquesComboBox.Size = new System.Drawing.Size(162, 25);
            this.marquesComboBox.TabIndex = 9;
            this.marquesComboBox.SelectedIndexChanged += new System.EventHandler(this.marquesOuCategories_SelectedIndexChanged);
            // 
            // prixLabel
            // 
            this.prixLabel.AutoSize = true;
            this.prixLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.prixLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.prixLabel.Location = new System.Drawing.Point(11, 158);
            this.prixLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.prixLabel.Name = "prixLabel";
            this.prixLabel.Size = new System.Drawing.Size(32, 15);
            this.prixLabel.TabIndex = 6;
            this.prixLabel.Text = "Prix :";
            // 
            // prixValueLabel
            // 
            this.prixValueLabel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(245)))), ((int)(((byte)(233)))));
            this.prixValueLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.prixValueLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.prixValueLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(94)))), ((int)(((byte)(32)))));
            this.prixValueLabel.Location = new System.Drawing.Point(128, 152);
            this.prixValueLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.prixValueLabel.Name = "prixValueLabel";
            this.prixValueLabel.Size = new System.Drawing.Size(162, 29);
            this.prixValueLabel.TabIndex = 7;
            this.prixValueLabel.Text = "$0.00";
            this.prixValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // datePaiementTitleLabel
            //
            this.datePaiementTitleLabel = new System.Windows.Forms.Label();
            this.datePaiementTitleLabel.AutoSize = true;
            this.datePaiementTitleLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.datePaiementTitleLabel.ForeColor = System.Drawing.Color.FromArgb(50, 50, 50);
            this.datePaiementTitleLabel.Location = new System.Drawing.Point(11, 205);
            this.datePaiementTitleLabel.Name = "datePaiementTitleLabel";
            this.datePaiementTitleLabel.Size = new System.Drawing.Size(140, 15);
            this.datePaiementTitleLabel.TabIndex = 8;
            this.datePaiementTitleLabel.Text = "Date due du paiement :";
            //
            // datePaiementValueLabel
            //
            this.datePaiementValueLabel = new System.Windows.Forms.Label();
            this.datePaiementValueLabel.AutoSize = false;
            this.datePaiementValueLabel.BackColor = System.Drawing.Color.FromArgb(255, 243, 205);
            this.datePaiementValueLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.datePaiementValueLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.datePaiementValueLabel.ForeColor = System.Drawing.Color.FromArgb(120, 60, 0);
            this.datePaiementValueLabel.Location = new System.Drawing.Point(11, 225);
            this.datePaiementValueLabel.Name = "datePaiementValueLabel";
            this.datePaiementValueLabel.Size = new System.Drawing.Size(279, 26);
            this.datePaiementValueLabel.TabIndex = 9;
            this.datePaiementValueLabel.Text = "—";
            this.datePaiementValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // enregistrerButton
            // 
            this.enregistrerButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(94)))), ((int)(((byte)(32)))));
            this.enregistrerButton.FlatAppearance.BorderSize = 0;
            this.enregistrerButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.enregistrerButton.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.enregistrerButton.ForeColor = System.Drawing.Color.White;
            this.enregistrerButton.Location = new System.Drawing.Point(375, 445);
            this.enregistrerButton.Margin = new System.Windows.Forms.Padding(2);
            this.enregistrerButton.Name = "enregistrerButton";
            this.enregistrerButton.Size = new System.Drawing.Size(161, 45);
            this.enregistrerButton.TabIndex = 10;
            this.enregistrerButton.Text = "Enregistrer";
            this.enregistrerButton.UseVisualStyleBackColor = false;
            this.enregistrerButton.Click += new System.EventHandler(this.enregistrerButton_Click);
            // 
            // quitterButton
            // 
            this.quitterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.quitterButton.FlatAppearance.BorderSize = 0;
            this.quitterButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.quitterButton.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.quitterButton.ForeColor = System.Drawing.Color.White;
            this.quitterButton.Location = new System.Drawing.Point(559, 445);
            this.quitterButton.Margin = new System.Windows.Forms.Padding(2);
            this.quitterButton.Name = "quitterButton";
            this.quitterButton.Size = new System.Drawing.Size(161, 45);
            this.quitterButton.TabIndex = 11;
            this.quitterButton.Text = "Quitter";
            this.quitterButton.UseVisualStyleBackColor = false;
            this.quitterButton.Click += new System.EventHandler(this.quitterButton_Click);
            // 
            // accentPanel
            // 
            this.accentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.accentPanel.Location = new System.Drawing.Point(0, 151);
            this.accentPanel.Margin = new System.Windows.Forms.Padding(2);
            this.accentPanel.Name = "accentPanel";
            this.accentPanel.Size = new System.Drawing.Size(735, 4);
            this.accentPanel.TabIndex = 6;
            // 
            // equipementForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(735, 507);
            this.Controls.Add(this.accentPanel);
            this.Controls.Add(this.quitterButton);
            this.Controls.Add(this.enregistrerButton);
            this.Controls.Add(this.transactionGroupBox);
            this.Controls.Add(this.clientGroupBox);
            this.Controls.Add(this.headerPanel);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MinimumSize = new System.Drawing.Size(751, 546);
            this.Name = "equipementForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ventes d\'équipements sportifs";
            this.Load += new System.EventHandler(this.equipementForm_Load);
            this.dateLivraisonDateTimePicker.Validating += new System.ComponentModel.CancelEventHandler(this.dateLivraisonDateTimePicker_Validating);
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.headerPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).EndInit();
            this.clientGroupBox.ResumeLayout(false);
            this.clientGroupBox.PerformLayout();
            this.transactionGroupBox.ResumeLayout(false);
            this.transactionGroupBox.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        // Menu
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem fichierToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem enregistrerMenuToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator separateurToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quitterMenuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aideToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aProposToolStripMenuItem;
        // En-tête
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label sousTitreLabel;
        private System.Windows.Forms.PictureBox logoPictureBox;
        private System.Windows.Forms.Panel accentPanel;
        // Section Client
        private System.Windows.Forms.GroupBox clientGroupBox;
        private System.Windows.Forms.Label nomLabel;
        private System.Windows.Forms.TextBox nomTextBox;
        private System.Windows.Forms.Label prenomLabel;
        private System.Windows.Forms.TextBox prenomTextBox;
        private System.Windows.Forms.Label adresseLabel;
        private System.Windows.Forms.TextBox adresseTextBox;
        private System.Windows.Forms.Label codePostalLabel;
        private System.Windows.Forms.MaskedTextBox codePostalMaskedTextBox;
        private System.Windows.Forms.Label telephoneLabel;
        private System.Windows.Forms.MaskedTextBox telephoneMaskedTextBox;
        private System.Windows.Forms.Label sportPratiqueLabel;
        private System.Windows.Forms.ComboBox sportPratiqueComboBox;
        private System.Windows.Forms.Label niveauLabel;
        private System.Windows.Forms.ComboBox niveauComboBox;
        // Section Transaction
        private System.Windows.Forms.GroupBox transactionGroupBox;
        private System.Windows.Forms.Label dateLivraisonLabel;
        private System.Windows.Forms.DateTimePicker dateLivraisonDateTimePicker;
        private System.Windows.Forms.Label categorieLabel;
        private System.Windows.Forms.ComboBox categoriesComboBox;
        private System.Windows.Forms.Label marqueLabel;
        private System.Windows.Forms.ComboBox marquesComboBox;
        private System.Windows.Forms.Label prixLabel;
        private System.Windows.Forms.Label prixValueLabel;
        private System.Windows.Forms.Label datePaiementTitleLabel;
        private System.Windows.Forms.Label datePaiementValueLabel;
        // Boutons
        private System.Windows.Forms.Button enregistrerButton;
        private System.Windows.Forms.Button quitterButton;
    }
}
