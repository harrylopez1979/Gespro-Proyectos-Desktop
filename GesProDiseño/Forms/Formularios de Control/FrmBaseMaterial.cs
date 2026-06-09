using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using GesProDiseño.Forms.ControlUser.Base_Dibujo;
using GesProDiseño.Forms.ControlUser.Almacen.Clases;
using GesProDiseño.Forms.ControlUser.Almacen.Controles;
using GesProDiseño.Forms.Principal;

namespace GesProDiseño.Forms.Formularios_de_Control
{
    public partial class FrmBaseMaterial : Form
    {
     public string datoRecibido;

        
        public FrmBaseMaterial()
        {
            InitializeComponent();
        }


        public FrmBaseMaterial(string dato)
        {
            this.datoRecibido = dato;
            

        }

        private void FrmBaseMaterial_Load(object sender, EventArgs e)
        {
            BaseDIbujo bd = new BaseDIbujo();
            bd.Dock = System.Windows.Forms.DockStyle.Fill;
            panel2.Controls.Add(bd);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            IForm miINterfaz = this.Owner as IForm;
            if (miINterfaz != null)
            {
                miINterfaz.recibirDatosretal("Cma", "01", "Ampliacion CMA", "01", "879", "13-001-0956-01");
                this.Dispose();
            }
        }

        public void datosLabel(string dato)
        {

            LBdato.Text = dato;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
     
    }
}
