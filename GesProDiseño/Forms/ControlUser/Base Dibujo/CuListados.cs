using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using GesProDiseño.Forms.ControlUser.Almacen.Clases;
using GesProDiseño.Forms.ControlUser.Base_Dibujo.Clases;
using GesProDiseño.Forms.ControlUser.Base_Dibujo;



namespace GesProDiseño.Forms.ControlUser.Almacen.Controles
{
    public partial class CuListados : UserControl
    {
        #region Variables Globales
        ListViewItem itemListado;
        string codigoProyecto;
        #endregion

        #region Variable List<>
        List<descripList> listaResumen = new List<descripList>();
        #endregion

        #region Constructores
        public CuListados()
        {
            InitializeComponent();
        }

        #endregion

        #region Eventos Controles
        #region Formulario 
        private void CuListados_Load(object sender, EventArgs e)
        {
            SqlClaseAlmacen sa = new SqlClaseAlmacen();
            List<ControlListados> listados = new List<ControlListados>();
            listados = sa.CargarList("Preliminar");

            foreach (var d in listados)
            {
                ListViewItem item = new ListViewItem(d.IdListado.ToString());
                if (d.Estado == "Preliminar")
                {
                    item.BackColor = Color.PeachPuff;
                }
                
                string codigoletras = sa.ObtenerCodigoProyecto(d.IdProyecto);
                //item.SubItems.Add(d.IdListado.ToString());
                item.SubItems.Add(codigoletras);
                item.SubItems.Add(d.Estado.ToString());
                item.SubItems.Add(d.Fecha_inicio.ToString());
                item.SubItems.Add(d.Peso_total.ToString());
                item.SubItems.Add(d.IdProyecto.ToString());
                listView1.Items.Add(item);

            }
        }
        #endregion
        #region Listview
        private void listView1_MouseDown(object sender, MouseEventArgs e)
        {
            itemListado = listView1.GetItemAt(e.X, e.Y);
        }
        #endregion
        #region ToolStrip
        private void obtenerListadoResuménToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (itemListado != null)
            {
                codigoProyecto = itemListado.SubItems[1].Text;
                TxtCodigoProyecto.Text = codigoProyecto;
                SqlClaseAlmacen sl = new SqlClaseAlmacen();
                listaResumen = sl.ObtenerResumen(18);
                dataGridView1.DataSource = sl.ObtenerListado(listaResumen).OrderBy(d=> d.Descripcion).ToList();
                DataGridViewComboBoxColumn cmb = new DataGridViewComboBoxColumn();
                cmb.HeaderText = "Disponibilidad";
                cmb.Name = "cmb";
                cmb.MaxDropDownItems = 5;
                cmb.Items.Add("Si");
                cmb.Items.Add("No");
                cmb.Items.Add("Pendiente");
                cmb.Items.Add("Descontinuado");
                cmb.Items.Add("Parcial");
                dataGridView1.Columns.Add(cmb);
                DataGridViewTextBoxColumn tcm = new DataGridViewTextBoxColumn();
                tcm.HeaderText = "Comentarios";
                tcm.Name = "tcm";
                tcm.Width = 100;
                dataGridView1.Columns.Add(tcm);


            }

        }
        #endregion
        #endregion





    }
}
