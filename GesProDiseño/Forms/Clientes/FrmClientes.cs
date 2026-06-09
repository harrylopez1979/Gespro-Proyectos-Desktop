using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using GesProDiseño.Forms.Clientes.Controles;
using GesProDiseño.Forms.ControlUser.Almacen.Clases;

namespace GesProDiseño.Forms.Clientes
{
    public partial class FrmClientes : Form
    {
        public FrmClientes()
        {
            InitializeComponent();
        }

        //#region Instancias
        //CuCrearClientes cc = new CuCrearClientes();
        //CuConsultaClientes fc = new CuConsultaClientes();
        //#endregion


        #region Manejo Menu Eventos Click
        private void netBarControl1_Click(object sender, EventArgs e)
        {
            if (netBarControl1.PanelState == NetBarControl.PanelState.Collapsed)
            {
                netBarControl1.PanelState = NetBarControl.PanelState.Expanded;
                SpClientes.SplitterDistance = 230;
            }
            else
            {
                netBarControl1.PanelState = NetBarControl.PanelState.Collapsed;
                SpClientes.SplitterDistance = 32;

            }
        }


        private void NbCrearClientes_ItemClick(object sender, EventArgs e)
        {
            CuCrearClientes cc = new CuCrearClientes();
            SpClientes.Panel2.Controls.Clear();
            cc.Dock = System.Windows.Forms.DockStyle.Fill;
            SpClientes.Panel2.Controls.Add(cc);
        }


        private void NbConsultaCliente_ItemClick(object sender, EventArgs e)
        {
            CuConsultaClientes fc = new CuConsultaClientes();
            SpClientes.Panel2.Controls.Clear();
            fc.Dock = System.Windows.Forms.DockStyle.Fill;
            fc.cargarDataClientes();
            SpClientes.Panel2.Controls.Add(fc);
        }


        private void NbContacto_ItemClick(object sender, EventArgs e)
        {
            CuCrearContactos fc = new CuCrearContactos();
            SpClientes.Panel2.Controls.Clear();
            fc.Dock = System.Windows.Forms.DockStyle.Fill;
            SpClientes.Panel2.Controls.Add(fc);
        }


        private void NbConsultaContactos_ItemClick(object sender, EventArgs e)
        {
            CuConsultaContactos fc = new CuConsultaContactos();
            SpClientes.Panel2.Controls.Clear();
            fc.Dock = System.Windows.Forms.DockStyle.Fill;
            SpClientes.Panel2.Controls.Add(fc);
            fc.ampliar_data();
        }

        #endregion


        #region Menu Clientes

        #endregion


        //public void datosProyectos(string codigo)
        //{
        //    IForm miINterfaz = this.Owner as IForm;
        //    if (miINterfaz != null)
        //    {
        //        miINterfaz.codCliente(codigo, tipo);
        //        this.Hide();
        //    }
        //}







    }
}