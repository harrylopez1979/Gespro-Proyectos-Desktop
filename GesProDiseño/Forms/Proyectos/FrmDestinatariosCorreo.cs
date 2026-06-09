using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DaoLibrary;

namespace GesProDiseño.Forms.Proyectos
{
    /// <summary>DTO que representa un destinatario del correo de divulgación.</summary>
    public class DestinatarioCorreo
    {
        public string Nombre    { get; set; }
        public string Correo    { get; set; }
        public bool   EsExterno { get; set; }
    }

    public partial class FrmDestinatariosCorreo : Form
    {
        #region Variables
        private List<DestinatarioCorreo> _seleccionPrevio;
        private List<DestinatarioCorreo> _seleccionActual = new List<DestinatarioCorreo>();
        public  List<DestinatarioCorreo> Destinatarios { get; private set; } = new List<DestinatarioCorreo>();

        private const string ICONO_INTERNO = "🏢";
        private const string ICONO_EXTERNO = "⚠";
        #endregion

        #region Constructores
        public FrmDestinatariosCorreo() : this(null) { }

        public FrmDestinatariosCorreo(List<DestinatarioCorreo> seleccionPrevio)
        {
            InitializeComponent();
            _seleccionPrevio = seleccionPrevio ?? new List<DestinatarioCorreo>();
        }
        #endregion

        #region Eventos del Form

        private void FrmDestinatariosCorreo_Load(object sender, EventArgs e)
        {
            CargarComboProceso();
            PrecargarSeleccion();       // primero: puebla _seleccionActual desde la preselección
            CargarContactosCma("");     // luego: carga contactos y marca los ya seleccionados
            ActualizarPanelSeleccion();
        }

        #endregion

        #region Eventos de búsqueda

        private void BtBuscar_Click(object sender, EventArgs e)
        {
            CargarContactosCma(TxtBuscar.Text.Trim());
        }

        private void TxtBuscar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                CargarContactosCma(TxtBuscar.Text.Trim());
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void CbProceso_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarContactosCma(TxtBuscar.Text.Trim());
        }

        #endregion

        #region Eventos del DataGridView

        /// <summary>
        /// Al marcar/desmarcar un checkbox, confirma el cambio y agrega/quita
        /// el contacto de la lista de seleccionados en el acto.
        /// </summary>
        private void DgvDisponibles_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (!DgvDisponibles.IsCurrentCellDirty) return;
            if (!(DgvDisponibles.CurrentCell is DataGridViewCheckBoxCell)) return;

            DgvDisponibles.CommitEdit(DataGridViewDataErrorContexts.Commit);

            DataGridViewRow row = DgvDisponibles.CurrentCell.OwningRow;
            bool marcado = Convert.ToBoolean(row.Cells["ColSeleccionar"].Value);
            string correo = Convert.ToString(row.Cells["ColCorreoDisp"].Value ?? "").Trim();
            string nombre = Convert.ToString(row.Cells["ColNombreDisp"].Value ?? "").Trim();

            if (marcado)
            {
                if (!YaExisteCorreo(correo))
                {
                    _seleccionActual.Add(new DestinatarioCorreo
                    {
                        Nombre    = nombre,
                        Correo    = correo,
                        EsExterno = false
                    });
                }
            }
            else
            {
                _seleccionActual.RemoveAll(d =>
                    !d.EsExterno &&
                    string.Equals(d.Correo, correo, StringComparison.OrdinalIgnoreCase));
            }

            ActualizarPanelSeleccion();
        }

        #endregion

        #region Eventos de Externo

        private void BtAgregarExterno_Click(object sender, EventArgs e)
        {
            AgregarExterno();
        }

        private void TxtCorreoExterno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                AgregarExterno();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void AgregarExterno()
        {
            string correo = TxtCorreoExterno.Text.Trim();
            string nombre = TxtNombreExterno.Text.Trim();

            if (string.IsNullOrEmpty(correo))
            {
                MessageBox.Show("Ingresa un correo electrónico externo.",
                    "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TxtCorreoExterno.Focus();
                return;
            }

            if (!EsEmailValido(correo))
            {
                MessageBox.Show($"El correo '{correo}' no tiene un formato válido.\nEjemplo: usuario@empresa.com",
                    "Correo inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TxtCorreoExterno.Focus();
                return;
            }

            if (YaExisteCorreo(correo))
            {
                MessageBox.Show($"El correo '{correo}' ya está en la lista de destinatarios.",
                    "Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrEmpty(nombre))
                nombre = correo;

            _seleccionActual.Add(new DestinatarioCorreo
            {
                Nombre    = $"{nombre} (Externo)",
                Correo    = correo,
                EsExterno = true
            });

            TxtNombreExterno.Clear();
            TxtCorreoExterno.Clear();
            TxtCorreoExterno.Focus();
            ActualizarPanelSeleccion();
        }

        #endregion

        #region Eventos de botones inferiores

        private void BtAgregarFinal_Click(object sender, EventArgs e)
        {
            Destinatarios = new List<DestinatarioCorreo>(_seleccionActual);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtLimpiar_Click(object sender, EventArgs e)
        {
            _seleccionActual.Clear();

            // Desmarcar todos los checkboxes del grid
            foreach (DataGridViewRow row in DgvDisponibles.Rows)
                row.Cells["ColSeleccionar"].Value = false;

            ActualizarPanelSeleccion();
        }

        #endregion

        #region Métodos Privados

        private void CargarComboProceso()
        {
            CbProceso.SelectedIndexChanged -= CbProceso_SelectedIndexChanged;

            ConexionClass cc = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT COD_PRO, DESCRIPCION FROM Procesos ORDER BY DESCRIPCION",
                    cc.Conexion("Conexion1"));
                cc.AbrirConexion();
                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                cc.CerraConexion();

                DataRow todos = dt.NewRow();
                todos["COD_PRO"]      = 0;
                todos["DESCRIPCION"]  = "-- Todos los procesos --";
                dt.Rows.InsertAt(todos, 0);

                CbProceso.DataSource    = dt;
                CbProceso.ValueMember   = "COD_PRO";
                CbProceso.DisplayMember = "DESCRIPCION";
                CbProceso.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                cc.CerraConexion();
                MessageBox.Show(ex.Message, "Error cargando procesos",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                CbProceso.SelectedIndexChanged += CbProceso_SelectedIndexChanged;
            }
        }

        private void CargarContactosCma(string busqueda)
        {
            int codProceso = 0;
            if (CbProceso.SelectedValue != null)
                int.TryParse(CbProceso.SelectedValue.ToString(), out codProceso);

            // INNER JOIN: solo muestra personal activo que tiene correo registrado
            string sql = @"SELECT d.Apellidos_Nombre,
                                  c.Descripcion  AS Cargo,
                                  p.DESCRIPCION  AS Proceso,
                                  e.correo
                           FROM  Datos_Personal d
                           JOIN  Cargos       c ON d.CARGO        = c.Cod_cargo
                           JOIN  Procesos     p ON c.cod_proceso  = p.COD_PRO
                           JOIN  Correos_Cma  e ON e.id           = d.id
                           WHERE d.Activo = 1
                             AND e.correo <> ''
                             AND (0  = @codProceso OR c.cod_proceso = @codProceso)
                             AND ('' = @q
                                  OR d.Apellidos_Nombre LIKE '%' + @q + '%'
                                  OR c.Descripcion      LIKE '%' + @q + '%'
                                  OR e.correo           LIKE '%' + @q + '%')
                           ORDER BY d.Apellidos_Nombre";

            ConexionClass cc = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sql, cc.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@q",          busqueda ?? "");
                cmd.Parameters.AddWithValue("@codProceso", codProceso);
                cc.AbrirConexion();
                DataTable dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                cc.CerraConexion();

                DgvDisponibles.DataSource = dt;

                // Marcar checkboxes de los que ya están seleccionados
                foreach (DataGridViewRow row in DgvDisponibles.Rows)
                {
                    string c = Convert.ToString(row.Cells["ColCorreoDisp"].Value ?? "").Trim();
                    row.Cells["ColSeleccionar"].Value =
                        !string.IsNullOrEmpty(c) && YaExisteCorreo(c);
                }

                lblDisponibles.Text =
                    $"  Contactos CMA disponibles ({dt.Rows.Count})";
            }
            catch (Exception ex)
            {
                cc.CerraConexion();
                MessageBox.Show(ex.Message, "Error cargando contactos",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PrecargarSeleccion()
        {
            _seleccionActual = new List<DestinatarioCorreo>();
            foreach (var d in _seleccionPrevio)
            {
                _seleccionActual.Add(new DestinatarioCorreo
                {
                    Nombre    = d.Nombre,
                    Correo    = d.Correo,
                    EsExterno = d.EsExterno
                });
            }
        }

        /// <summary>
        /// Actualiza el panel inferior que muestra los destinatarios seleccionados
        /// como una lista textual, y el texto del botón Agregar.
        /// </summary>
        private void ActualizarPanelSeleccion()
        {
            int n = _seleccionActual.Count;

            LblSeleccionados.Text = $"  Seleccionados ({n}):";
            BtAgregarFinal.Text   = n > 0 ? $"Agregar ({n})" : "Agregar";
            BtLimpiar.Visible     = n > 0;

            if (n == 0)
            {
                TxtSeleccionados.Text      = "(ningún destinatario seleccionado)";
                TxtSeleccionados.ForeColor = Color.Gray;
            }
            else
            {
                var partes = _seleccionActual.Select(d =>
                    (d.EsExterno ? ICONO_EXTERNO : ICONO_INTERNO) + " " + d.Correo);
                TxtSeleccionados.Text      = string.Join(";   ", partes);
                TxtSeleccionados.ForeColor = Color.FromArgb(30, 60, 90);
            }
        }

        private bool YaExisteCorreo(string correo)
        {
            return _seleccionActual.Any(d =>
                string.Equals(d.Correo, correo, StringComparison.OrdinalIgnoreCase));
        }

        private bool EsEmailValido(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        #endregion
    }
}
