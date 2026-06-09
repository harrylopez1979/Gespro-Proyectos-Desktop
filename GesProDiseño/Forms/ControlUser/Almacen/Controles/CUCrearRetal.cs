using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using GesProDiseño.Forms.Formularios_de_Control;
using GesProDiseño.Forms.ControlUser.Almacen.Clases;

namespace GesProDiseño.Forms.ControlUser.Almacen.Controles
{
    public partial class CUCrearRetal : UserControl
    {
        string datoRecibido;
        FrmBaseMaterial bm = new FrmBaseMaterial();
        public CUCrearRetal()
        {
            InitializeComponent();
        }


        public CUCrearRetal(string dato)
        {
            this.datoRecibido = dato;
            
        }

        public void cambiarTexto(string text)
        {
            
        }


        private void BtAgregarMateriales_Click(object sender, EventArgs e)
        {
            
            bm.Show(this);
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        internal void LoadOrders(string dato)
        {
            bm.Close();
        }


        //public object recibirDatosretal
        //{
        //    get { return TxtCLiente.Text}
        //}
        public string DatosProyecto
        {
            get { return TxtProyecto.Text; }
            set { TxtProyecto.Text = value; }
        }

        public string DatosCliente
        {
            get { return TxtCLiente.Text; }
            set { TxtCLiente.Text = value; }
        }


        public string CodCliente
        {
            get { return TxtCodCliente.Text; }
            set { TxtCodCliente.Text = value; }
        }


        public string CodProyecto
        {
            get { return TxtCodProyecto.Text; }
            set { TxtCodProyecto.Text = value; }
        }


        public string OrdenTrabajo
        {
            get { return TxtOrdenTrabajo.Text; }
            set { TxtOrdenTrabajo.Text = value; }
        }


        public string CodigoGeneral
        {
            get { return TxtCodigoGeneralProyecto.Text; }
            set { TxtCodigoGeneralProyecto.Text = value; }
        }


        

        
    }
}
