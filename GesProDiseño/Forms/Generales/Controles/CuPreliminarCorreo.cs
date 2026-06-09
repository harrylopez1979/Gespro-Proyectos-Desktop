using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace GesProDiseño.Forms.Generales.Controles
{
    public partial class CuPreliminarCorreo : UserControl
    {
        string correo, tipo;
        public CuPreliminarCorreo()
        {
            InitializeComponent();
        }

        public CuPreliminarCorreo(string correo, string tipo)
        {
            InitializeComponent();
            this.correo = correo;
            this.tipo = tipo;
            LbCorreo.Text = tipo;
            WbCorreo.DocumentText = correo;
        }

 
    }
}
