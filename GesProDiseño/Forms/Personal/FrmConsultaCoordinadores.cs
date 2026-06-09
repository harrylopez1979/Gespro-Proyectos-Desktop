using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using GesProDiseño.Forms.ControlUser.Almacen.Clases;
using GesProDiseño.Forms.Personal.Controles;
using DaoLibrary;

namespace GesProDiseño.Forms.Personal
{
    public partial class FrmConsultaCoordinadores : Form
    {
        #region Variables Globales
        string sentenciaSql, tipo;
        #endregion

        #region Instancias de Clase
        CargarControlesGenerales cg = new CargarControlesGenerales();
        #endregion

        #region Constructores
        public FrmConsultaCoordinadores(string tipo)
        {
            InitializeComponent();
            this.tipo = tipo;
            this.Text = "Consulta Personal - " + tipo;
        }
        #endregion

        #region Eventos

        private void FrmConsultaCoordinadores_Load(object sender, EventArgs e)
        {
            CargarComboProceso();
            CargarGrid("");
            AgregarControlCrearPersona();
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

        private void CbProceso_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarGrid(TxtBusqueda.Text.Trim());
        }

        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int fila = this.dataGridView1.CurrentRow.Index;
            string codigo = Convert.ToString(dataGridView1[0, fila].Value);
            string nombre = Convert.ToString(dataGridView1[1, fila].Value);

            IForm miINterfaz = this.Owner as IForm;
            if (miINterfaz != null)
            {
                miINterfaz.datosCoordinador(codigo, nombre, tipo);
                this.Hide();
            }
        }

        #endregion

        #region Métodos Privados

        private void CargarGrid(string busqueda)
        {
            sentenciaSql = @"SELECT d.id, d.Apellidos_Nombre AS Nombre,
                    CAST(d.CEDULA AS BIGINT) AS Cedula,
                    c.Descripcion AS Cargo,
                    p.DESCRIPCION AS Proceso
                FROM Datos_Personal d
                JOIN Cargos c ON d.CARGO = c.Cod_cargo
                JOIN Procesos p ON p.COD_PRO = c.cod_proceso
                WHERE d.Activo = 1
                  AND (0 = @codProceso OR c.cod_proceso = @codProceso)
                  AND ('' = @busqueda
                       OR d.Apellidos_Nombre LIKE '%' + @busqueda + '%'
                       OR CAST(d.CEDULA AS VARCHAR) LIKE '%' + @busqueda + '%')
                ORDER BY d.Apellidos_Nombre";

            int codProceso = 0;
            if (CbProceso.SelectedValue != null && CbProceso.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                int.TryParse(CbProceso.SelectedValue.ToString(), out codProceso);
            }

            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@busqueda", busqueda ?? "");
                cmd.Parameters.AddWithValue("@codProceso", codProceso);
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(dr);
                dataGridView1.DataSource = dt;
                ConexionClass.CerraConexion();

                // Ocultar columna id
                if (dataGridView1.Columns.Contains("id"))
                    dataGridView1.Columns["id"].Visible = false;

                // Ajustar anchos
                if (dataGridView1.Columns.Contains("Nombre"))
                    dataGridView1.Columns["Nombre"].FillWeight = 40;
                if (dataGridView1.Columns.Contains("Cedula"))
                    dataGridView1.Columns["Cedula"].FillWeight = 15;
                if (dataGridView1.Columns.Contains("Cargo"))
                    dataGridView1.Columns["Cargo"].FillWeight = 25;
                if (dataGridView1.Columns.Contains("Proceso"))
                    dataGridView1.Columns["Proceso"].FillWeight = 20;

                LbResultados.Text = dt.Rows.Count + " resultado(s)";
            }
            catch (Exception ex)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show(ex.Message, "Error cargando datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarComboProceso()
        {
            // Desconectar el evento para evitar llamada doble al grid durante la carga inicial
            CbProceso.SelectedIndexChanged -= CbProceso_SelectedIndexChanged;

            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT COD_PRO, DESCRIPCION FROM Procesos ORDER BY DESCRIPCION",
                    ConexionClass.Conexion("Conexion1"));
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(dr);
                ConexionClass.CerraConexion();

                // Insertar fila "-- Todos --" con cod 0
                DataRow filaTodos = dt.NewRow();
                filaTodos["COD_PRO"] = 0;
                filaTodos["DESCRIPCION"] = "-- Todos --";
                dt.Rows.InsertAt(filaTodos, 0);

                CbProceso.DataSource = dt;
                CbProceso.ValueMember = "COD_PRO";
                CbProceso.DisplayMember = "DESCRIPCION";
                CbProceso.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                ConexionClass.CerraConexion();
                MessageBox.Show(ex.Message, "Error cargando procesos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                CbProceso.SelectedIndexChanged += CbProceso_SelectedIndexChanged;
            }
        }

        private void AgregarControlCrearPersona()
        {
            CUCrearPersona cuCrear = new CUCrearPersona();
            cuCrear.Dock = DockStyle.Fill;
            cuCrear.PersonaCreada += (s, ev) =>
            {
                // Refrescar grid y cambiar a pestaña buscar
                CargarGrid(TxtBusqueda.Text.Trim());
                tabControl1.SelectedTab = tabBuscar;
            };
            tabCrear.Controls.Add(cuCrear);
        }

        #endregion
    }
}
