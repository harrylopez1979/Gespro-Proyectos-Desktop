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
using GesProDiseño.Forms.Principal;
using GesProDiseño.Forms.ControlUser.Base_Dibujo.Clases;

namespace GesProDiseño.Forms.ControlUser.Base_Dibujo
{
    public partial class CUCrearTipoMaterial : UserControl
    {
        public CUCrearTipoMaterial()
        {
            InitializeComponent();
        }

        private void CUCrearTipoMaterial_Load(object sender, EventArgs e)
        {
            cargarDataTipoPerfil();
        }

        public void cargarDataTipoPerfil()
        {
            string cnn = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            string senetenciaSql = @"SELECT * FROM Tipo_Perfil";

            using (SqlConnection cn = new SqlConnection(cnn))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand(senetenciaSql, cn);
                    cn.Open();
                    SqlDataReader dr = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(dr);
                    dataGridView1.DataSource = dt;
                    cn.Close();
                    dataGridView1.DefaultCellStyle.ForeColor = Color.Black;

                }
                catch (Exception e)
                {
                    cn.Close();
                    MessageBox.Show(e.Message.ToString(), "Error Cargando Los Datos Tabla Base", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
          }

        private void BtAgregarPerfil_Click(object sender, EventArgs e)
        {
            if (CajasVacias() > 0)
            {
                MessageBox.Show("!!Hay Campos sin diligenciar¡¡", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("¿Desea Ingresar los datos de perfiles?", "Aviso", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == System.Windows.Forms.DialogResult.Yes)
                insertar_tipoPerfil();
            else
                MessageBox.Show("Acción Cancelada", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            


        }


        private void insertar_tipoPerfil()
        {
            string nomen = TxtNomenclatura.Text;
            string descri = TxtDescripcion.Text;
            TipoMaterial tp = new TipoMaterial(nomen, descri);
            string cnn = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            string senetenciaSql = @"INSERT INTO Tipo_Perfil values(@nom,@desc)";



            using (SqlConnection cn = new SqlConnection(cnn))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand(senetenciaSql, cn);
                    cmd.Parameters.AddWithValue("@nom", tp.Nomenclatura);
                    cmd.Parameters.AddWithValue("@desc", tp.Descripcion);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("Los Datos Fueron Ingresados Correctamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cargarDataTipoPerfil();
                }
                catch (Exception)
                {
                    cn.Close();
                    MessageBox.Show("Los Datos NO Pueden Ingresar a la base", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtBorrar_Click(object sender, EventArgs e)
        {
            TxtDescripcion.Clear();
            TxtNomenclatura.Clear();
        }


        public int CajasVacias()
        {
            errorProvider1.Clear();
            string nom = TxtNomenclatura.Text;
            string des = TxtDescripcion.Text;
            int cont = 0;
            if (nom.Equals(string.Empty))
            {
                errorProvider1.SetError(TxtNomenclatura, "Debe Ingresar la Nomenclatura");
                cont += 1;
            }
            else
            {
                errorProvider1.SetError(TxtNomenclatura, "");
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

     

 

    }
}
