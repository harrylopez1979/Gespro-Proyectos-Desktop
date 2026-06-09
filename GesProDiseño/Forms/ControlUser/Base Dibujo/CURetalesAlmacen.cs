using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;
using GesProDiseño.Forms.ControlUser.Base_Dibujo.Clases;
using DaoLibrary;
namespace GesProDiseño.Forms.ControlUser.Base_Dibujo
{
    public partial class CURetalesAlmacen : UserControl
    {
        BindingSource source1 = new BindingSource();
        List<BaseRetalAlmacen> listaRetal = new List<BaseRetalAlmacen>();
        List<BaseRetalAlmacen> listaRetalDescripcion = new List<BaseRetalAlmacen>();
        public CURetalesAlmacen()
        {
            InitializeComponent();
        }

        private void CURetalesAlmacen_Load(object sender, EventArgs e)
        {
            cargarDataBaseMateriales();
            LbCodigo.Text = (int)dataGridView1[0, 0].Value + "";
            LbDescripcion.Text = (string)dataGridView1[1, 0].Value + "";
            LbLongitud.Text = (int)dataGridView1[2, 0].Value + "";
        }



        public void cargarDataBaseMateriales()
        {
            ConexionClass ConexionClass = new ConexionClass();
            string senetenciaSql = @"SELECT r.id, 
                                            b.Descripcion_CMA,
                                            r.longitud
                                            FROM Base_Materiales_Cma  AS b
                                            JOIN Retal_Almacen r
                                            ON b.Id_Material=r.Id_Material";


            try
            {
                SqlCommand cmd = new SqlCommand(senetenciaSql, ConexionClass.Conexion("Conexion1"));
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    listaRetal.Add(new BaseRetalAlmacen(dr.GetInt32(0), dr.GetString(1), dr.GetInt32(2)));
                }
                dataGridView1.DataSource = listaRetal;
                ConexionClass.CerraConexion();
                dataGridView1.DefaultCellStyle.ForeColor = Color.Black;
                filtra_repetidos();
            }
            catch (Exception e)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show(e.Message.ToString(), "Error Cargando Los Datos Tabla Base", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        public void filtra_repetidos()
        {
            var a = listaRetal.GroupBy(grp => grp.DescripMasterial).Select(grp => grp.First()).OrderBy(d => d.DescripMasterial).ToList();
            foreach (var p in a)
            {
                TreeNode newNode = new TreeNode(p.DescripMasterial);
                treeView1.Nodes["NodoDescripcion"].Nodes.Add(newNode);
            }
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            try
            {
                if (e.Node.Name == "NodoGeneral")
                {
                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = listaRetal;
                    LbCodigo.Text = (int)dataGridView1[0, 0].Value + "";
                    LbDescripcion.Text = (string)dataGridView1[1, 0].Value + "";
                    LbLongitud.Text = (int)dataGridView1[2, 0].Value + "";
                    return;
                }

                if (e.Node.Parent.Name == "NodoDescripcion")
                {
                    dataGridView1.DataSource = null;
                    TreeNode node;
                    node = treeView1.SelectedNode;
                    string valorNodo = node.ToString();

                    valorNodo = valorNodo.Substring(valorNodo.IndexOf(":") + 2);
                    filtro_datos(valorNodo);
                    LbCodigo.Text = (int)dataGridView1[0, 0].Value + "";
                    LbDescripcion.Text = (string)dataGridView1[1, 0].Value + "";
                    LbLongitud.Text = (int)dataGridView1[2, 0].Value + "";
                    return;
                }

            }
            catch (Exception)
            {
            }
        }


        public void filtro_datos(string dato)
        {
            int datolist;
            if (listaRetalDescripcion.Count != 0)
            {
                datolist = listaRetalDescripcion.Max(x => x.Id_retal);
                listaRetalDescripcion.RemoveAll(x => x.Id_retal <= datolist);
                datolist = 0;
            }


            foreach (var j in listaRetal)
            {
                if (dato.Equals(j.DescripMasterial))
                {
                    listaRetalDescripcion.Add(new BaseRetalAlmacen(j.Id_retal, j.DescripMasterial, j.LongMaterial));
                }
            }
            dataGridView1.DataSource = listaRetalDescripcion;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int fila = this.dataGridView1.CurrentRow.Index;
                LbCodigo.Text = (int)dataGridView1[0, fila].Value + "";
                LbDescripcion.Text = (string)dataGridView1[1, fila].Value + "";
                LbLongitud.Text = (int)dataGridView1[2, fila].Value + "";
            }
            catch
            {
            }
        }





    }
}
