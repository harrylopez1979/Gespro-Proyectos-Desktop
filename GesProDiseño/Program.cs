using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Windows.Forms;
using AutoUpdaterDotNET;
using GesProDiseño.Forms.Inicio;

namespace GesProDiseño
{
    static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Verificar actualizaciones antes de iniciar
            string updateUrl = ConfigurationManager.AppSettings["UpdateXmlUrl"];
            if (!string.IsNullOrEmpty(updateUrl))
            {
                AutoUpdater.RunUpdateAsAdmin = false;
                AutoUpdater.ShowRemindLaterButton = false;
                AutoUpdater.Start(updateUrl);
            }

            Application.Run(new Login());
        }
    }
}
