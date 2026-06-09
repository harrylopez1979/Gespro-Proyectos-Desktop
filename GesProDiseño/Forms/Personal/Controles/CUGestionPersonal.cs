using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DaoLibrary;
using GesProDiseño.Forms.Personal.Clases;

namespace GesProDiseño.Forms.Personal.Controles
{
    public partial class CUGestionPersonal : UserControl
    {
        #region Instancias de Clase
        CargarControlesGenerales cg = new CargarControlesGenerales();
        SqlPersonal sqlPersonal = new SqlPersonal();
        #endregion

        #region Constructores
        public CUGestionPersonal()
        {
            InitializeComponent();
        }
        #endregion

        #region Eventos

        #region Formulario
        private void CUGestionPersonal_Load(object sender, EventArgs e)
        {
            CargarComboProceso();
            CbFiltroEstado.SelectedIndex = 0;
        }
        #endregion

        #region Combos
        private void CbProceso_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarGrid();
        }

        private void CbFiltroEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarGrid();
        }
        #endregion

        #region Botones
        private void TsBtActivar_Click(object sender, EventArgs e)
        {
            if (DgvPersonal.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe seleccionar una persona", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(DgvPersonal.SelectedRows[0].Cells["id"].Value);
            string nombre = Convert.ToString(DgvPersonal.SelectedRows[0].Cells["Nombre"].Value);

            DialogResult resultado = MessageBox.Show(
                "¿Desea activar a " + nombre + "?",
                "Confirmar Activación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                if (sqlPersonal.ActualizarEstado(id, true))
                {
                    MessageBox.Show("Persona activada correctamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarGrid();
                }
            }
        }

        private void TsBtDesactivar_Click(object sender, EventArgs e)
        {
            if (DgvPersonal.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe seleccionar una persona", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(DgvPersonal.SelectedRows[0].Cells["id"].Value);
            string nombre = Convert.ToString(DgvPersonal.SelectedRows[0].Cells["Nombre"].Value);

            DialogResult resultado = MessageBox.Show(
                "¿Desea desactivar a " + nombre + "?\nNo podrá acceder al sistema.",
                "Confirmar Desactivación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (resultado == DialogResult.Yes)
            {
                if (sqlPersonal.ActualizarEstado(id, false))
                {
                    MessageBox.Show("Persona desactivada correctamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarGrid();
                }
            }
        }

        private void TsBtBuscar_Click(object sender, EventArgs e)
        {
            CargarGrid();
        }
        #endregion

        #region Busqueda por Enter
        private void TxtBusqueda_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                CargarGrid();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }
        #endregion

        #region Color de filas segun estado
        private void DgvPersonal_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (DgvPersonal.Columns[e.ColumnIndex].Name == "Estado" && e.Value != null)
            {
                if (e.Value.ToString() == "Activo")
                {
                    e.CellStyle.ForeColor = Color.DarkGreen;
                    e.CellStyle.Font = new Font(DgvPersonal.Font, FontStyle.Bold);
                }
                else
                {
                    e.CellStyle.ForeColor = Color.DarkRed;
                    e.CellStyle.Font = new Font(DgvPersonal.Font, FontStyle.Bold);
                }
            }
        }
        #endregion

        #endregion

        #region Métodos Privados

        private void CargarComboProceso()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("COD_PRO", typeof(int));
            dt.Columns.Add("DESCRIPCION", typeof(string));
            dt.Rows.Add(0, "-- Todos --");

            DataTable dtProcesos = new DataTable();
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                System.Data.SqlClient.SqlDataAdapter da = new System.Data.SqlClient.SqlDataAdapter(
                    "SELECT COD_PRO, DESCRIPCION FROM Procesos ORDER BY DESCRIPCION",
                    ConexionClass.Conexion("Conexion1"));
                ConexionClass.AbrirConexion();
                da.Fill(dtProcesos);
                ConexionClass.CerraConexion();

                foreach (DataRow row in dtProcesos.Rows)
                {
                    dt.Rows.Add(row["COD_PRO"], row["DESCRIPCION"]);
                }
            }
            catch (Exception)
            {
                ConexionClass.CerraConexion();
            }

            CbProceso.DataSource = dt;
            CbProceso.ValueMember = "COD_PRO";
            CbProceso.DisplayMember = "DESCRIPCION";
            CbProceso.SelectedIndex = 0;
        }

        private void CargarGrid()
        {
            int codProceso = 0;
            if (CbProceso.SelectedValue != null)
            {
                string dato = Convert.ToString(CbProceso.SelectedValue);
                if (!dato.Equals("System.Data.DataRowView"))
                    codProceso = Convert.ToInt32(CbProceso.SelectedValue);
            }

            string busqueda = TxtBusqueda.Text.Trim();

            // filtroEstado: 0 = Inactivos, 1 = Activos, 2 = Todos
            int filtroEstado = 2;
            if (CbFiltroEstado.SelectedIndex == 1) filtroEstado = 1;
            else if (CbFiltroEstado.SelectedIndex == 2) filtroEstado = 0;

            DataTable dt = sqlPersonal.ConsultarPersonal(codProceso, busqueda, filtroEstado);
            DgvPersonal.DataSource = dt;

            // Ocultar columna Activo (bit) — solo mostrar Estado (texto)
            if (DgvPersonal.Columns.Contains("Activo"))
                DgvPersonal.Columns["Activo"].Visible = false;
            if (DgvPersonal.Columns.Contains("id"))
                DgvPersonal.Columns["id"].Visible = false;

            // Ajustar anchos
            if (DgvPersonal.Columns.Contains("Nombre"))
                DgvPersonal.Columns["Nombre"].FillWeight = 40;
            if (DgvPersonal.Columns.Contains("Cedula"))
                DgvPersonal.Columns["Cedula"].FillWeight = 15;
            if (DgvPersonal.Columns.Contains("Cargo"))
                DgvPersonal.Columns["Cargo"].FillWeight = 20;
            if (DgvPersonal.Columns.Contains("Proceso"))
                DgvPersonal.Columns["Proceso"].FillWeight = 15;
            if (DgvPersonal.Columns.Contains("Estado"))
                DgvPersonal.Columns["Estado"].FillWeight = 10;

            LbTotal.Text = "Total: " + dt.Rows.Count;
        }

        #endregion
    }
}
