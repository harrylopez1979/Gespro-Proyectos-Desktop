using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace GesProDiseño.Forms
{
    public partial class FrmProgressBar : Form
    {
        public FrmProgressBar()
        {
            InitializeComponent();
        }

      

        public void InformarAvance(int avance, int maximo)
        {

            progressBar1.Maximum = maximo+1;
            progressBar1.Value = avance;
            if (avance >= maximo)
            {
                this.Close();
            }

        }
    }
}
