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
using GesProDiseño.Forms.ControlUser.Almacen.Controles;
using GesProDiseño.Forms.ControlUser.Almacen.Clases;
using DaoLibrary;

namespace GesProDiseño.Forms.ControlUser.Base_Dibujo
{
    public partial class BaseDIbujo : UserControl
    {
        #region Variables
        BindingSource source1 = new BindingSource();
        string tipoConsulta;
        #endregion

        #region Constructores
        public BaseDIbujo()
        {
            InitializeComponent();
        }

        public BaseDIbujo(string dato)
        {
            this.tipoConsulta = dato;
            InitializeComponent();
        }
        #endregion

        #region Eventos Controles
        #region Tree
        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            try
            {
                TxtBuscarData.Clear();
                if (e.Node.Name == "NodoRaiz")
                {
                    dataGridView1.DataSource = null;
                    cargarDataBaseMateriales();
                    return;
                }


                if (e.Node.Name == "NodoLongMetros")
                {
                    dataGridView1.DataSource = null;
                    cargarDataBaseMaterialesFiltradoText("UndMedidad", "m");
                    return;
                }

                if (e.Node.Name == "NodoLongMetro2")
                {
                    dataGridView1.DataSource = null;
                    cargarDataBaseMaterialesFiltradoText("UndMedidad", "m²");
                    return;

                }

                if (e.Node.Name == "NodoLongUND")
                {
                    dataGridView1.DataSource = null;
                    cargarDataBaseMaterialesFiltradoText("UndMedidad", "Und");
                    return;
                }

                if (e.Node.Parent.Name == "NodoTipoPerfil")
                {
                    dataGridView1.DataSource = null;
                    TreeNode node;
                    node = treeView1.SelectedNode;
                    string valorNodo = node.ToString();
                    valorNodo = valorNodo.Substring(valorNodo.IndexOf(":") + 2);
                    cargarDataBaseMaterialesFiltradoText("Nomenclatura", valorNodo);
                    return;
                }

                if (e.Node.Parent.Name == "NodoTipoCalidad")
                {
                    dataGridView1.DataSource = null;
                    TreeNode node;
                    node = treeView1.SelectedNode;
                    string valorNodo = node.ToString();
                    valorNodo = valorNodo.Substring(valorNodo.IndexOf(":") + 2);
                    cargarDataBaseMaterialesFiltradoText("Codigo", valorNodo);
                    return;
                }



            }
            catch (Exception)
            {

            }


        }
        #endregion

        #region Formulario
        private void BaseDIbujo_Load(object sender, EventArgs e)
        {
            cargarDataBaseMateriales();
            List<TipoPerfil> listPerfil = BaseElementosSql.ObtenerTipoPerfil();
            foreach (var p in listPerfil)
            {
                TreeNode newNode = new TreeNode(p.Nomenclatura);
                treeView1.Nodes["NodoTipoPerfil"].Nodes.Add(newNode);
            }

            List<CategoriaCalidadMateriales> listaCalidad = BaseElementosSql.ObtenerDecripcionCalidad();

            foreach (var p in listaCalidad)
            {
                TreeNode newNode = new TreeNode(p.descripcionCma);
                treeView1.Nodes["NodoTipoCalidad"].Nodes.Add(newNode);
            }
        }
        #endregion

        #region Textbox
        private void TxtBuscarData_TextChanged_1(object sender, EventArgs e)
        {
            try
            {
                source1.Filter = "Descripcion_CMA LIKE '%" + this.TxtBuscarData.Text + "%'";
            }
            catch
            {

            }
        }
        #endregion

        #endregion

        #region Sentencias Sql

        public void cargarDataBaseMateriales()
        {

            string senetenciaSql = @"SELECT b.Id_Material, 
                                            b.Descripcion_CMA,
                                            b.Descripcion_tekla,
                                            b.Peso_M,
                                            b.Longitud,
                                            b.UndMedidad,
                                            c.Codigo,
                                            t.Nomenclatura
                                            FROM Base_Materiales_Cma  AS b
                                            JOIN CalidadMateriales AS c
                                            ON b.Id_Calidad_Material=c.Id_Calidad_Material
                                            JOIN Tipo_Perfil AS t
                                            ON b.Id_Tipo_Perfil=t.Id_Tipo_Perfil";
            ConexionClass ConexionClass = new ConexionClass();

            try
            {
                SqlCommand cmd = new SqlCommand(senetenciaSql, ConexionClass.Conexion("Conexion1"));
                ConexionClass.AbrirConexion();
                SqlDataAdapter DatosMaterial = new SqlDataAdapter(cmd);
                DataTable miDataTable = new DataTable();
                DatosMaterial.Fill(miDataTable);
                source1.DataSource = miDataTable;
                this.dataGridView1.DataSource = source1;
                ConexionClass.CerraConexion();
                dataGridView1.DefaultCellStyle.ForeColor = Color.Black;

            }
            catch (Exception e)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show(e.Message.ToString(), "Error Cargando Los Datos Tabla Base", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        public void cargarDataBaseMaterialesFiltradoText(string campo, string nombre)
        {

            string senetenciaSql = @"SELECT b.Id_Material, 
                                            b.Descripcion_CMA,
                                            b.Descripcion_tekla,
                                            b.Peso_M,
                                            b.Longitud,
                                            b.UndMedidad,
                                            c.Codigo,
                                            t.Nomenclatura
                                            FROM Base_Materiales_Cma  AS b
                                            JOIN CalidadMateriales AS c
                                            ON b.Id_Calidad_Material=c.Id_Calidad_Material
                                            JOIN Tipo_Perfil AS t
                                            ON b.Id_Tipo_Perfil=t.Id_Tipo_Perfil
                                            WHERE " + campo + "=@dato";

            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(senetenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@dato", nombre);
                ConexionClass.AbrirConexion();
                SqlDataAdapter DatosMaterial = new SqlDataAdapter(cmd);
                DataTable miDataTable = new DataTable();
                DatosMaterial.Fill(miDataTable);
                source1.DataSource = miDataTable;
                this.dataGridView1.DataSource = source1;
                ConexionClass.CerraConexion();
                dataGridView1.DefaultCellStyle.ForeColor = Color.Black;

            }
            catch (Exception e)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show(e.Message.ToString(), "Error Cargando Los Datos Tabla Base", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        #endregion



    }

}
