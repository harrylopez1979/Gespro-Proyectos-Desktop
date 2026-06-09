using System;
using System.Drawing;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;
using GesProDiseño.Forms.Clientes.Controles;
using DaoLibrary;

namespace GesProDiseño.Forms.Clientes.Controles
{
    public partial class CuConsultaClientes : UserControl
    {
        #region Variables globales
        int    codCliente;
        int    fila;
        string cliente;
        string sigla;
        string proyecto;
        string codigo;
        Image  img;
        #endregion

        #region Instancias
        CuCrearClientes cc = new CuCrearClientes();
        FrmClientes     fc = new FrmClientes();
        #endregion

        #region Constructores
        public CuConsultaClientes()
        {
            InitializeComponent();
        }

        public CuConsultaClientes(string proyecto)
        {
            this.proyecto = proyecto;
            InitializeComponent();
        }
        #endregion

        #region Consultas SQL

        /// <summary>
        /// Carga la grilla filtrando por nombre, sigla o ciudad.
        /// Si busqueda está vacío devuelve todos los clientes.
        /// </summary>
        private void CargarGrid(string busqueda)
        {
            const string sql = @"
                SELECT Codigo_cliente,
                       Nombre_Cliente,
                       Sigla,
                       Ciudad,
                       Pais,
                       Telefono,
                       email
                FROM   Clientes
                WHERE  ('' = @busqueda
                        OR Nombre_Cliente LIKE '%' + @busqueda + '%'
                        OR Sigla         LIKE '%' + @busqueda + '%'
                        OR Ciudad        LIKE '%' + @busqueda + '%')
                ORDER  BY Nombre_Cliente";

            ConexionClass cx = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sql, cx.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@busqueda", busqueda ?? "");
                cx.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(dr);
                dataGridView1.DataSource = dt;
                cx.CerraConexion();

                dataGridView1.DefaultCellStyle.ForeColor = Color.Black;
                LbResultados.Text = $"{dt.Rows.Count} cliente(s)";
            }
            catch (Exception ex)
            {
                cx.CerraConexion();
                MessageBox.Show(ex.Message, "Error cargando clientes",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            foreach (DataGridViewRow row in dataGridView1.Rows)
                row.Height = 28;
        }

        /// <summary>
        /// Método público de compatibilidad — mantiene la firma original
        /// para que el código existente que llame a cargarDataClientes() siga compilando.
        /// </summary>
        public void cargarDataClientes() => CargarGrid("");

        #endregion

        #region Eventos formulario

        private void CuConsultaClientes_Load(object sender, EventArgs e)
        {
            CargarGrid("");
        }

        private void BtBuscar_Click(object sender, EventArgs e)
        {
            CargarGrid(TxtBuscar.Text.Trim());
        }

        private void TxtBuscar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                CargarGrid(TxtBuscar.Text.Trim());
        }

        private void dataGridView1_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0) return;
            fila      = e.RowIndex;
            codCliente = Convert.ToInt32(dataGridView1[0, fila].Value);
            cliente    = Convert.ToString(dataGridView1[1, fila].Value);
            sigla      = Convert.ToString(dataGridView1[2, fila].Value);
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns.Count == 0) return;

            if (dataGridView1.Columns.Contains("Codigo_cliente"))
            {
                dataGridView1.Columns["Codigo_cliente"].HeaderText = "Cod";
                dataGridView1.Columns["Codigo_cliente"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns["Codigo_cliente"].DefaultCellStyle.Alignment  = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns["Codigo_cliente"].Width = 40;
            }

            if (dataGridView1.Columns.Contains("Nombre_Cliente"))
            {
                dataGridView1.Columns["Nombre_Cliente"].HeaderText = "Razón Social";
                dataGridView1.Columns["Nombre_Cliente"].DefaultCellStyle.Alignment  = DataGridViewContentAlignment.MiddleLeft;
                dataGridView1.Columns["Nombre_Cliente"].HeaderCell.Style.Alignment  = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns["Nombre_Cliente"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dataGridView1.Columns["Nombre_Cliente"].MinimumWidth = 150;
            }

            if (dataGridView1.Columns.Contains("Sigla"))
            {
                dataGridView1.Columns["Sigla"].HeaderText = "Sigla";
                dataGridView1.Columns["Sigla"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns["Sigla"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns["Sigla"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            }

            if (dataGridView1.Columns.Contains("Ciudad"))
            {
                dataGridView1.Columns["Ciudad"].HeaderText = "Ciudad";
                dataGridView1.Columns["Ciudad"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns["Ciudad"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns["Ciudad"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            }

            if (dataGridView1.Columns.Contains("Pais"))
            {
                dataGridView1.Columns["Pais"].HeaderText = "País";
                dataGridView1.Columns["Pais"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns["Pais"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns["Pais"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            }

            if (dataGridView1.Columns.Contains("Telefono"))
            {
                dataGridView1.Columns["Telefono"].HeaderText = "Teléfono";
                dataGridView1.Columns["Telefono"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns["Telefono"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns["Telefono"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            }

            if (dataGridView1.Columns.Contains("email"))
            {
                dataGridView1.Columns["email"].HeaderText = "Correo Electrónico";
                dataGridView1.Columns["email"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns["email"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.Columns["email"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            }
        }

        private void dataGridView1_Sorted(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
                row.Height = 28;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e) { }

        #endregion

        #region Menú contextual

        private void modificarClienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CuCrearClientes cco = new CuCrearClientes(codCliente);
            SplitContainer sp = this.Parent.Parent as SplitContainer;
            cco.Dock = DockStyle.Fill;
            sp.Panel2.Controls.Clear();
            sp.Panel2.Controls.Add(cco);
        }

        #endregion

        #region Propiedades del control

        public int CodCliente
        {
            get { return codCliente; }
            set { codCliente = value; }
        }

        public string Codigo
        {
            get { return codigo; }
            set { codigo = value; }
        }

        public string Cliente
        {
            get { return cliente; }
            set { cliente = value; }
        }

        public string SiglaCliente
        {
            get { return sigla; }
            set { sigla = value; }
        }

        public Image ImagenCliente
        {
            get { return img; }
            set { img = value; }
        }

        #endregion
    }
}
