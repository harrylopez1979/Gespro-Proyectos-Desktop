using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using GesProDiseño.Forms.ControlUser.Almacen.Clases;
using GesProDiseño.Forms.ControlUser.Base_Dibujo;
using DaoLibrary;

namespace GesProDiseño.Forms.Proyectos
{
    public partial class FrmConsultarTipoEstructura : Form
    {
        #region Constructores
        public FrmConsultarTipoEstructura()
        {
            InitializeComponent();
        }
        #endregion

        #region Eventos

        private void FrmConsultarTipoEstructura_Load(object sender, EventArgs e)
        {
            CargarGrid("");
            AgregarControlCrearEstructura();
        }

        private void BtBuscar_Click(object sender, EventArgs e)
        {
            CargarGrid(TxtBusqueda.Text.Trim());
        }

        private void TxtBusqueda_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                CargarGrid(TxtBusqueda.Text.Trim());
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                int fila = this.dataGridView1.CurrentRow.Index;
                string codigo = Convert.ToString(dataGridView1[0, fila].Value);  // Id_TipoEstructura (oculto)
                string descri = Convert.ToString(dataGridView1[1, fila].Value);  // Descripcion
                string sigla  = Convert.ToString(dataGridView1[2, fila].Value);  // Sigla

                IForm miInterfaz = this.Owner as IForm;
                if (miInterfaz != null)
                {
                    miInterfaz.datosTipoEstructura(codigo, descri, sigla);
                    this.Hide();
                }
            }
            catch
            {
                this.Hide();
            }
        }

        #endregion

        #region Métodos Privados

        private void CargarGrid(string busqueda)
        {
            string sql = @"SELECT Id_TipoEstructura, Descripcion, Sigla
                           FROM Tipo_Estructura
                           WHERE ('' = @busqueda
                                  OR Descripcion LIKE '%' + @busqueda + '%'
                                  OR Sigla LIKE '%' + @busqueda + '%')
                           ORDER BY Descripcion";

            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@busqueda", busqueda ?? "");
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(dr);
                dataGridView1.DataSource = dt;
                ConexionClass.CerraConexion();

                // Ocultar columna id
                if (dataGridView1.Columns.Contains("Id_TipoEstructura"))
                    dataGridView1.Columns["Id_TipoEstructura"].Visible = false;

                // Ajustar anchos relativos
                if (dataGridView1.Columns.Contains("Descripcion"))
                {
                    dataGridView1.Columns["Descripcion"].HeaderText = "Descripción";
                    dataGridView1.Columns["Descripcion"].FillWeight = 80;
                }
                if (dataGridView1.Columns.Contains("Sigla"))
                {
                    dataGridView1.Columns["Sigla"].HeaderText = "Sigla";
                    dataGridView1.Columns["Sigla"].FillWeight = 20;
                    dataGridView1.Columns["Sigla"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }

                LbResultados.Text = dt.Rows.Count + " resultado(s)";
            }
            catch (Exception ex)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show(ex.Message, "Error cargando datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AgregarControlCrearEstructura()
        {
            CuTipoEstructura cuCrear = new CuTipoEstructura();
            cuCrear.Dock = DockStyle.Fill;
            cuCrear.EstructuraCreada += (s, ev) =>
            {
                CargarGrid(TxtBusqueda.Text.Trim());
                tabControl1.SelectedTab = tabBuscar;
            };
            tabCrear.Controls.Add(cuCrear);
        }

        #endregion
    }
}
