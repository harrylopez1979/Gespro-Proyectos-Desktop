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
    public partial class FrmConsultaContactos : Form
    {
        #region Variables
        private int _codigo;
        private string _tipo = "";
        #endregion

        #region Constructores
        public FrmConsultaContactos()
        {
            InitializeComponent();
        }

        public FrmConsultaContactos(int codigo)
        {
            this._codigo = codigo;
            InitializeComponent();
        }
        #endregion

        #region Eventos

        private void FrmConsultaContactos_Load(object sender, EventArgs e)
        {
            CargarGrid("");
            AgregarControlCrearContacto();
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
                string codigo   = Convert.ToString(dataGridView1[0, fila].Value);
                string nombre   = Convert.ToString(dataGridView1[1, fila].Value);
                string apellido = Convert.ToString(dataGridView1[2, fila].Value);
                string tel      = Convert.ToString(dataGridView1[3, fila].Value);
                string cargo    = Convert.ToString(dataGridView1[4, fila].Value);
                string email    = Convert.ToString(dataGridView1[5, fila].Value);

                IForm miInterfaz = this.Owner as IForm;
                if (miInterfaz != null)
                {
                    miInterfaz.datosContacto(codigo, nombre, apellido, tel, cargo, email);
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al seleccionar contacto", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Métodos Privados

        private void CargarGrid(string busqueda)
        {
            string sql;
            ConexionClass cc = new ConexionClass();

            try
            {
                SqlCommand cmd;

                if (_codigo > 0)
                {
                    sql = @"SELECT c.id_Contacto,
                                   c.Nombre,
                                   c.Apellido,
                                   c.celular,
                                   c.Cargo,
                                   c.email
                            FROM   Contactos_Clientes c
                            WHERE  c.Cod_cliente = @ID
                              AND  c.Estado = 'Activo'
                              AND  ('' = @busqueda
                                    OR c.Nombre   LIKE '%' + @busqueda + '%'
                                    OR c.Apellido LIKE '%' + @busqueda + '%'
                                    OR c.Cargo    LIKE '%' + @busqueda + '%'
                                    OR c.email    LIKE '%' + @busqueda + '%')
                            ORDER BY c.Nombre, c.Apellido";
                    cmd = new SqlCommand(sql, cc.Conexion("Conexion1"));
                    cmd.Parameters.AddWithValue("@ID", _codigo);
                    cmd.Parameters.AddWithValue("@busqueda", busqueda ?? "");
                }
                else
                {
                    sql = @"SELECT c.id_Contacto,
                                   c.Nombre,
                                   c.Apellido,
                                   c.celular,
                                   c.Cargo,
                                   c.email
                            FROM   Contactos_Clientes c
                            WHERE  c.Estado = 'Activo'
                              AND  ('' = @busqueda
                                    OR c.Nombre   LIKE '%' + @busqueda + '%'
                                    OR c.Apellido LIKE '%' + @busqueda + '%'
                                    OR c.Cargo    LIKE '%' + @busqueda + '%'
                                    OR c.email    LIKE '%' + @busqueda + '%')
                            ORDER BY c.Nombre, c.Apellido";
                    cmd = new SqlCommand(sql, cc.Conexion("Conexion1"));
                    cmd.Parameters.AddWithValue("@busqueda", busqueda ?? "");
                }

                cc.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(dr);
                dataGridView1.DataSource = dt;
                cc.CerraConexion();

                ConfigurarColumnas();

                LbResultados.Text = dt.Rows.Count + " contacto(s)";
            }
            catch (Exception ex)
            {
                cc.CerraConexion();
                MessageBox.Show(ex.Message, "Error cargando contactos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnas()
        {
            if (dataGridView1.Columns.Count == 0) return;

            // Ocultar id
            if (dataGridView1.Columns.Contains("id_Contacto"))
                dataGridView1.Columns["id_Contacto"].Visible = false;

            // Nombre
            if (dataGridView1.Columns.Contains("Nombre"))
            {
                dataGridView1.Columns["Nombre"].HeaderText = "Nombre";
                dataGridView1.Columns["Nombre"].FillWeight = 25;
                dataGridView1.Columns["Nombre"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleLeft;
            }
            // Apellido
            if (dataGridView1.Columns.Contains("Apellido"))
            {
                dataGridView1.Columns["Apellido"].HeaderText = "Apellido";
                dataGridView1.Columns["Apellido"].FillWeight = 25;
                dataGridView1.Columns["Apellido"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleLeft;
            }
            // Celular/Teléfono
            if (dataGridView1.Columns.Contains("celular"))
            {
                dataGridView1.Columns["celular"].HeaderText = "Teléfono";
                dataGridView1.Columns["celular"].FillWeight = 15;
                dataGridView1.Columns["celular"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
            }
            // Cargo
            if (dataGridView1.Columns.Contains("Cargo"))
            {
                dataGridView1.Columns["Cargo"].HeaderText = "Cargo";
                dataGridView1.Columns["Cargo"].FillWeight = 20;
                dataGridView1.Columns["Cargo"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleLeft;
            }
            // Email
            if (dataGridView1.Columns.Contains("email"))
            {
                dataGridView1.Columns["email"].HeaderText = "Correo Electrónico";
                dataGridView1.Columns["email"].FillWeight = 25;
                dataGridView1.Columns["email"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleLeft;
            }
        }

        private void AgregarControlCrearContacto()
        {
            if (_codigo <= 0)
            {
                // Sin cliente → quitar pestaña crear
                tabControl1.TabPages.Remove(tabCrear);
                return;
            }

            CuCrearContactos cuCrear = new CuCrearContactos();
            cuCrear.Dock = DockStyle.Fill;
            tabCrear.Controls.Add(cuCrear);

            // Pre-seleccionar y bloquear el cliente que viene del proyecto,
            // impidiendo que el usuario lo cambie desde este contexto.
            cuCrear.PreseleccionarCliente(_codigo);
        }

        // Refrescar grid desde CuCrearContactos después de crear/actualizar
        public void RefrescarGrid()
        {
            CargarGrid("");
            if (tabControl1.TabPages.Contains(tabBuscar))
                tabControl1.SelectedTab = tabBuscar;
        }

        // Compatibilidad con código existente
        public void consultaContactoidCliente(int idCliente)
        {
            _codigo = idCliente;
            CargarGrid("");
        }

        #endregion
    }
}
