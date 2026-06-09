using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using DaoLibrary;

namespace GesProDiseño.Forms.Clientes.Controles
{
    public partial class CuConsultaContactos : UserControl
    {
        #region Variables
        int    idContacto;   // ID del contacto seleccionado (para modificar)
        int    fila;
        #endregion

        #region Constructor
        public CuConsultaContactos()
        {
            InitializeComponent();
        }
        #endregion

        #region Carga inicial

        private void CuConsultaContactos_Load(object sender, EventArgs e)
        {
            CargarComboClientes();
            // Mostrar todos los contactos activos al abrir
            CargarContactos(0);
        }

        #endregion

        #region Consultas SQL

        /// <summary>
        /// Rellena el ComboBox con todos los clientes ordenados alfabéticamente.
        /// El primer ítem es "— Todos —" (codCliente = 0).
        /// </summary>
        private void CargarComboClientes()
        {
            const string sql = @"
                SELECT Codigo_cliente, Nombre_Cliente
                FROM   Clientes
                ORDER  BY Nombre_Cliente";

            ConexionClass cx = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sql, cx.Conexion("Conexion1"));
                cx.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(dr);
                cx.CerraConexion();

                // Fila "Todos"
                DataRow todos = dt.NewRow();
                todos["Codigo_cliente"] = 0;
                todos["Nombre_Cliente"] = "— Todos los clientes —";
                dt.Rows.InsertAt(todos, 0);

                CbClientes.DisplayMember = "Nombre_Cliente";
                CbClientes.ValueMember   = "Codigo_cliente";
                CbClientes.DataSource    = dt;
                CbClientes.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                cx.CerraConexion();
                MessageBox.Show(ex.Message, "Error cargando clientes",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Carga los contactos activos del cliente indicado.
        /// Si codCliente == 0 trae todos.
        /// </summary>
        private void CargarContactos(int codCliente)
        {
            const string sql = @"
                SELECT c.id_Contacto,
                       p.Nombre_Cliente AS Cliente,
                       c.Nombre,
                       c.Apellido,
                       c.celular        AS Teléfono,
                       c.Cargo,
                       c.email          AS Correo
                FROM   Contactos_Clientes c
                       INNER JOIN Clientes p ON p.Codigo_cliente = c.Cod_cliente
                WHERE  c.Estado = 'Activo'
                  AND  (0 = @codCliente OR c.Cod_cliente = @codCliente)
                ORDER  BY c.Nombre, c.Apellido";

            ConexionClass cx = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sql, cx.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@codCliente", codCliente);
                cx.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(dr);
                dataGridView1.DataSource = dt;
                cx.CerraConexion();

                LbResultados.Text = $"{dt.Rows.Count} contacto(s)";
            }
            catch (Exception ex)
            {
                cx.CerraConexion();
                MessageBox.Show(ex.Message, "Error cargando contactos",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            foreach (DataGridViewRow row in dataGridView1.Rows)
                row.Height = 26;
        }

        #endregion

        #region Eventos UI

        private void BtBuscar_Click(object sender, EventArgs e)
        {
            int cod = CbClientes.SelectedValue != null
                ? Convert.ToInt32(CbClientes.SelectedValue)
                : 0;
            CargarContactos(cod);
        }

        private void dataGridView1_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0) return;
            fila       = e.RowIndex;
            idContacto = Convert.ToInt32(dataGridView1[0, fila].Value);
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns.Count == 0) return;

            if (dataGridView1.Columns.Contains("id_Contacto"))
            {
                dataGridView1.Columns["id_Contacto"].HeaderText = "Cod";
                dataGridView1.Columns["id_Contacto"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns["id_Contacto"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns["id_Contacto"].Width = 40;
            }

            if (dataGridView1.Columns.Contains("Cliente"))
            {
                dataGridView1.Columns["Cliente"].HeaderText = "Empresa";
                dataGridView1.Columns["Cliente"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dataGridView1.Columns["Cliente"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dataGridView1.Columns.Contains("Nombre"))
            {
                dataGridView1.Columns["Nombre"].HeaderText = "Nombre";
                dataGridView1.Columns["Nombre"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dataGridView1.Columns["Nombre"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dataGridView1.Columns.Contains("Apellido"))
            {
                dataGridView1.Columns["Apellido"].HeaderText = "Apellido";
                dataGridView1.Columns["Apellido"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dataGridView1.Columns["Apellido"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dataGridView1.Columns.Contains("Teléfono"))
            {
                dataGridView1.Columns["Teléfono"].HeaderText = "Teléfono";
                dataGridView1.Columns["Teléfono"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns["Teléfono"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dataGridView1.Columns.Contains("Cargo"))
            {
                dataGridView1.Columns["Cargo"].HeaderText = "Cargo";
                dataGridView1.Columns["Cargo"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dataGridView1.Columns["Cargo"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dataGridView1.Columns.Contains("Correo"))
            {
                dataGridView1.Columns["Correo"].HeaderText = "Correo Electrónico";
                dataGridView1.Columns["Correo"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dataGridView1.Columns["Correo"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        #endregion

        /// <summary>
        /// Método público de compatibilidad — mantiene la firma original
        /// para que el código existente que llame a ampliar_data() siga compilando.
        /// </summary>
        public void ampliar_data() { }

      

        #region Menú contextual

        private void modificarContactoToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            CuCrearContactos cco = new CuCrearContactos(idContacto);
            SplitContainer sp = this.Parent.Parent as SplitContainer;
            cco.Dock = DockStyle.Fill;
            sp.Panel2.Controls.Clear();
            sp.Panel2.Controls.Add(cco);
        }

        #endregion
    }
}
