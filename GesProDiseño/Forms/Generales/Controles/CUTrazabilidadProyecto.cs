using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using GesProDiseño.Forms.Personal.Clases;
using System.Data.SqlClient;
using System.Configuration;
using DaoLibrary;

namespace GesProDiseño.Forms.Generales.Controles
{
    public partial class CUTrazabilidadProyecto : UserControl
    {
        #region Variables Globales
        string codigo, _descripcion, cliente, fechaInicio, fechaTermina, tipoEstruc, coordinador, peso, sentenciaSql;
        int Fila, idCorreo;
        #endregion

        #region constructores
        public CUTrazabilidadProyecto()
        {
            InitializeComponent();

        }

        public CUTrazabilidadProyecto(string codigo, string _descripcion, string cliente, string fechaInicio, string fechaTermina, string tipoEstruc, string coordinador, string peso)
        {
            InitializeComponent();
            this.codigo = codigo;
            LbCodigo.Text = codigo;
            this._descripcion = _descripcion;
            LbDescripcion.Text = _descripcion;
            this.cliente = cliente;
            LbCliente.Text = cliente;
            this.fechaInicio = fechaInicio;
            LbFechaIni.Text = fechaInicio;
            this.fechaTermina = fechaTermina;
            LbFechaTer.Text = fechaTermina;
            this.tipoEstruc = tipoEstruc;
            LbTipoEs.Text = tipoEstruc;
            this.coordinador = coordinador;
            LbCoord.Text = coordinador;
            this.peso = peso;
            LbPeso.Text = peso;
            correHtml sc = new correHtml();
            WebCorreo.DocumentText = sc.consultarCorreo(codigo);
            consultaCorreo(codigo);
            SpTrazabilidad.SplitterDistance = 270;
        }
        #endregion

        private void BtValidarCorreo_Click(object sender, EventArgs e)
        {
            correHtml sc = new correHtml();
            WebCorreo.DocumentText = sc.consultarCorreo(codigo);
        }

        #region Estructura Sql

        public void consultaCorreo(string codigo)
        {
            sentenciaSql = @"Select revision_Numero,
                                    fechaModificacion,
                                    motivo_Modificacion,
                                    idCorreo 
                                    FROM Revisiones_Proyectos 
                                    WHERE CodigoLetras=@cod";

            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@cod", codigo);
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(dr);
                dataGridView1.DataSource = dt;
                ConexionClass.CerraConexion();
                //data.DefaultCellStyle.ForeColor = Color.Black;

            }
            catch (Exception e)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show(e.Message.ToString(), "Error Cargando Los Datos Tabla Base", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }


        public string consultaCorreoId(int codigo)
        {
            sentenciaSql = @"Select correoHtml
                                    FROM Correo_Divulgacion 
                                    WHERE id_correo=@id";
            string correo = "";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@id", codigo);
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    correo = dr.GetString(0);
                }
                else
                {
                    correo = @"<html><body><h1>No exite correo Divulgación</h1></body></html>";
                }
                ConexionClass.CerraConexion();
                //data.DefaultCellStyle.ForeColor = Color.Black;
            }
            catch (Exception)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show("No se pudo realizar la consulta", "Error Cargando Los Datos Tabla Base", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return correo;
        }



        #endregion

        #region Eventos Datagrid
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            Fila = this.dataGridView1.CurrentRow.Index;
            idCorreo = Convert.ToInt32(dataGridView1[3, Fila].Value);
        }

        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            string correo = consultaCorreoId(idCorreo);
            WebCorreo.DocumentText = correo;
        }
        #endregion



    }
}
