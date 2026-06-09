using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;
using GesProDiseño.Forms.ControlUser.Base_Dibujo.Clases;
using GesProDiseño.Forms.ControlUser.Almacen.Clases;
using DaoLibrary;

namespace GesProDiseño.Forms.ControlUser.Base_Dibujo
{
    public partial class FrmConsultaMateriales : Form
    {
        #region Variable Generales
        BindingSource source1 = new BindingSource();
        string tipoConsulta;
        #endregion

        #region instancias de clase

        #endregion

        #region Constructores
        public FrmConsultaMateriales()
        {
            InitializeComponent();
        }
        #endregion

        #region Eventos Controles
        #region Formulario
        private void FrmConsultaMateriales_Load(object sender, EventArgs e)
        {
            try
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
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion
        #region Textbo
        private void TxtBuscarData_TextChanged(object sender, EventArgs e)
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
        #region Treevi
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
        #region Datagrid
        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int fila = this.dataGridView1.CurrentRow.Index;
                string codigo = Convert.ToString(dataGridView1[0, fila].Value);
                string desCma = Convert.ToString(dataGridView1[1, fila].Value);
                string desTek = Convert.ToString(dataGridView1[2, fila].Value);
                string peso = Convert.ToString(dataGridView1[3, fila].Value);
                string longi = Convert.ToString(dataGridView1[4, fila].Value);
                string uni = Convert.ToString(dataGridView1[5, fila].Value);
                string materia = Convert.ToString(dataGridView1[6, fila].Value);
                string perfil = Convert.ToString(dataGridView1[7, fila].Value);
                string esquema = Convert.ToString(dataGridView1[8, fila].Value);


                IForm miINterfaz = this.Owner as IForm;
                if (miINterfaz != null)
                {
                    miINterfaz.AsignarMaterial(codigo, desCma, desTek, peso, longi, uni, materia, perfil, esquema);
                    this.Hide();
                }
            }
            catch
            {
            }
        }


        #endregion
        #endregion

        #region Metodos Consulta Sql
        public void cargarDataBaseMateriales()
        {

            string senetenciaSql = @"SELECT b.Id_Material, 
                                            b.Descripcion_CMA,
                                            b.Descripcion_tekla,
                                            b.Peso_M,
                                            b.Longitud,
                                            b.UndMedidad,
                                            c.Codigo,
                                            t.Nomenclatura,
                                            b.id_Corte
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
            ConexionClass ConexionClass = new ConexionClass();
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
