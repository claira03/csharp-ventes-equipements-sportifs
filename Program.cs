//PROGRAMMEUSES : REBECCA ET CLAIRA
// DERNIERS MISE A JOUR : 12 Avril 2026
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Ventes_d_equipements_de_sports
{
    internal static class Program
    {
        /// <summary>
        /// Point d'entrée principal de l'application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new equipementForm());
        }
    }
}
