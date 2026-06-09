using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using GesProDiseño.Forms.Clientes.Controles;
using GesProDiseño.Forms.ControlUser.Almacen.Clases;
using DaoLibrary;

namespace GesProDiseño.Forms.Clientes
{
    public partial class FrmConsultaCliente : Form
    {
        #region Variables
        private string tipo;
        #endregion

        #region Constructores
        public FrmConsultaCliente()
        {
            InitializeComponent();
        }

        public FrmConsultaCliente(string tipo)
        {
            this.tipo = tipo;
            InitializeComponent();
        }
        #endregion

        #region Eventos

        private void FrmConsultaCliente_Load(object sender, EventArgs e)
        {
            CargarGrid("");
            AgregarControlCrearCliente();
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
                int fila = dataGridView1.CurrentRow.Index;
                string codigo = Convert.ToString(dataGridView1[0, fila].Value);  // Codigo_cliente (oculto)

                IForm miInterfaz = this.Owner as IForm;
                if (miInterfaz != null)
                {
                    miInterfaz.codCliente(codigo, tipo);
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al seleccionar cliente", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Métodos Privados

        private void CargarGrid(string busqueda)
        {
            string sql = @"SELECT Codigo_cliente,
                                  Nombre_Cliente,
                                  Sigla,
                                  Ciudad,
                                  Pais,
                                  Telefono,
                                  email
                           FROM Clientes
                           WHERE ('' = @busqueda
                                  OR Nombre_Cliente LIKE '%' + @busqueda + '%'
                                  OR Sigla          LIKE '%' + @busqueda + '%'
                                  OR Ciudad         LIKE '%' + @busqueda + '%')
                           ORDER BY Nombre_Cliente";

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

                ConfigurarColumnas();

                LbResultados.Text = dt.Rows.Count + " cliente(s)";
            }
            catch (Exception ex)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show(ex.Message, "Error cargando clientes", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnas()
        {
            if (dataGridView1.Columns.Count == 0) return;

            // Ocultar columna id
            if (dataGridView1.Columns.Contains("Codigo_cliente"))
                dataGridView1.Columns["Codigo_cliente"].Visible = false;

            // Razón Social — columna principal
            if (dataGridView1.Columns.Contains("Nombre_Cliente"))
            {
                dataGridView1.Columns["Nombre_Cliente"].HeaderText = "Razón Social";
                dataGridView1.Columns["Nombre_Cliente"].FillWeight  = 35;
                dataGridView1.Columns["Nombre_Cliente"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleLeft;
            }
            // Sigla
            if (dataGridView1.Columns.Contains("Sigla"))
            {
                dataGridView1.Columns["Sigla"].HeaderText = "Sigla";
                dataGridView1.Columns["Sigla"].FillWeight  = 8;
                dataGridView1.Columns["Sigla"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }
            // Ciudad
            if (dataGridView1.Columns.Contains("Ciudad"))
            {
                dataGridView1.Columns["Ciudad"].HeaderText = "Ciudad";
                dataGridView1.Columns["Ciudad"].FillWeight  = 18;
                dataGridView1.Columns["Ciudad"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }
            // País
            if (dataGridView1.Columns.Contains("Pais"))
            {
                dataGridView1.Columns["Pais"].HeaderText = "País";
                dataGridView1.Columns["Pais"].FillWeight  = 12;
                dataGridView1.Columns["Pais"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }
            // Teléfono
            if (dataGridView1.Columns.Contains("Telefono"))
            {
                dataGridView1.Columns["Telefono"].HeaderText = "Teléfono";
                dataGridView1.Columns["Telefono"].FillWeight  = 14;
                dataGridView1.Columns["Telefono"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }
            // Email
            if (dataGridView1.Columns.Contains("email"))
            {
                dataGridView1.Columns["email"].HeaderText = "Correo Electrónico";
                dataGridView1.Columns["email"].FillWeight  = 23;
                dataGridView1.Columns["email"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleLeft;
            }
        }

        private void AgregarControlCrearCliente()
        {
            CuCrearClientes cuCrear = new CuCrearClientes();
            cuCrear.Dock = DockStyle.Fill;
            cuCrear.ClienteCreado += (s, ev) =>
            {
                CargarGrid(TxtBusqueda.Text.Trim());
                tabControl1.SelectedTab = tabBuscar;
            };
            tabCrear.Controls.Add(cuCrear);
        }

        #endregion
    }
}
