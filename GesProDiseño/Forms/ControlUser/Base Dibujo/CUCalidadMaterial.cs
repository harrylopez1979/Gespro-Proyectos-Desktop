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
    public partial class CUCalidadMaterial : UserControl
    {
        public CUCalidadMaterial()
        {
            InitializeComponent();
        }

        private void CUCalidadMaterial_Load(object sender, EventArgs e)
        {
            cargarDataCalidadPro();
        }



        #region ConsultasSql

        public void cargarDataCalidadPro()
        {
            string cnn = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            string senetenciaSql = @"SELECT * FROM CalidadMateriales";

            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(senetenciaSql, ConexionClass.Conexion("Conexion1"));
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(dr);
                dataGridView1.DataSource = dt;
                ConexionClass.CerraConexion();
                dataGridView1.DefaultCellStyle.ForeColor = Color.Black;

            }
            catch (Exception e)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show(e.Message.ToString(), "Error Cargando Los Datos Tabla Base", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }


        private void insertar_calidadPro()
        {
            string codi = TxtCodigo.Text;
            string descri = TxtDescripcion.Text;
            CalidadMateriales cm = new CalidadMateriales(codi, descri);
            string cnn = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            string senetenciaSql = @"INSERT INTO CalidadMateriales values(@nom,@desc)";



            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(senetenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@nom", cm.Codigo);
                cmd.Parameters.AddWithValue("@desc", cm.Descrip);
                ConexionClass.AbrirConexion();
                cmd.ExecuteNonQuery();
                ConexionClass.CerraConexion();
                MessageBox.Show("Los Datos Fueron Ingresados Correctamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cargarDataCalidadPro();
            }
            catch (Exception)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show("Los Datos NO Pueden Ingresar a la base", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }



        #endregion

        #region Botones Acciones

        private void BtAgregarPerfil_Click(object sender, EventArgs e)
        {
            if (CajasVacias() > 0)
            {
                MessageBox.Show("!!Hay Campos sin diligenciar¡¡", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("¿Desea Ingresar los datos de perfiles?", "Aviso", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == System.Windows.Forms.DialogResult.Yes)
                insertar_calidadPro();
            else
                MessageBox.Show("Acción Cancelada", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void BtBorrar_Click(object sender, EventArgs e)
        {
            TxtCodigo.Clear();
            TxtDescripcion.Clear();
        }
        #endregion

        #region procedimiento Error
        public int CajasVacias()
        {
            errorProvider1.Clear();
            string nom = TxtCodigo.Text;
            string des = TxtDescripcion.Text;
            int cont = 0;
            if (nom.Equals(string.Empty))
            {
                errorProvider1.SetError(TxtCodigo, "Debe Ingresar  la especificacion técnica del" +
                                                       " Producto por ejemplo ASTM A500 GR50");
                cont += 1;
            }
            else
            {
                errorProvider1.SetError(TxtCodigo, "");
            }

            if (des.Equals(string.Empty))
            {
                errorProvider1.SetError(TxtDescripcion, "Debe Ingresar la Descripción");
                cont += 1;
            }
            else
            {
                errorProvider1.SetError(TxtDescripcion, "");
            }

            return cont;
        }

        #endregion




    }
}
