using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using GesProDiseño.Forms.Proyectos.Controles;

namespace GesProDiseño.Forms.Proyectos.Controles
{
    public partial class CuCrearProyecto2 : UserControl
    {
        public CuCrearProyecto2()
        {
            InitializeComponent();
        }


        #region Eventos Botones
        private void BtAtras_Click(object sender, EventArgs e)
        {
            CUCrearProyectos cco = new CUCrearProyectos();
            SplitContainer sp = this.Parent.Parent as SplitContainer;
            cco.Dock = System.Windows.Forms.DockStyle.Fill;
            sp.Panel2.Controls.Clear();
            sp.Panel2.Controls.Add(cco);
        }

        #endregion
    }
}
