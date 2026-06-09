using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using DaoLibrary;
using GesProDiseño.Forms.Clientes.Clases;
using GesProDiseño.Forms.Clientes.Controles;

namespace GesProDiseño.Forms.Proyectos
{
    /// <summary>
    /// Formulario modal profesional para crear un nuevo contacto de cliente
    /// directamente desde la pestaña Entrega de Crear Proyectos.
    /// Al guardar exitosamente, devuelve DialogResult.OK y expone los datos
    /// del contacto creado para que el formulario padre lo seleccione.
    /// </summary>
    public partial class FrmCrearContactoProyecto : Form
    {
        #region Variables

        private readonly int _codCliente;
        private readonly string _nombreCliente;

        // Datos del contacto recién creado (disponibles tras DialogResult.OK)
        public string ContactoId       { get; private set; }
        public string ContactoNombre   { get; private set; }
        public string ContactoApellido { get; private set; }
        public string ContactoCargo    { get; private set; }
        public string ContactoTelefono { get; private set; }
        public string ContactoEmail    { get; private set; }

        #endregion

        #region Constructor

        public FrmCrearContactoProyecto(int codCliente, string nombreCliente)
        {
            InitializeComponent();
            _codCliente    = codCliente;
            _nombreCliente = nombreCliente;
        }

        #endregion

        #region Eventos del Form

        private void FrmCrearContactoProyecto_Load(object sender, EventArgs e)
        {
            TxtRazonSocial.Text = _nombreCliente;
        }

        #endregion

        #region Eventos de botones

        private void BtGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            try
            {
                // Imagen por defecto
                byte[] foto;
                using (var ms = new MemoryStream())
                {
                    global::GesProDiseño.Properties.Resources.imagenNodisponible
                        .Save(ms, ImageFormat.Jpeg);
                    foto = ms.ToArray();
                }

                SqlCliente sc = new SqlCliente();
                sc.insertarContacto(
                    _codCliente,
                    TxtNombre.Text.Trim(),
                    TxtApellido.Text.Trim(),
                    TxtTelefono.Text.Trim(),
                    TxtCargo.Text.Trim(),
                    TxtEmail.Text.Trim(),
                    foto,
                    "Activo");

                // Obtener el ID recién insertado
                ContactoId       = ObtenerUltimoIdContacto().ToString();
                ContactoNombre   = TxtNombre.Text.Trim();
                ContactoApellido = TxtApellido.Text.Trim();
                ContactoCargo    = TxtCargo.Text.Trim();
                ContactoTelefono = TxtTelefono.Text.Trim();
                ContactoEmail    = TxtEmail.Text.Trim();

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el contacto:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        #endregion

        #region Validación

        private bool ValidarCampos()
        {
            errorProvider1.Clear();
            bool valido = true;

            if (string.IsNullOrWhiteSpace(TxtNombre.Text))
            {
                errorProvider1.SetError(TxtNombre, "Ingrese el nombre del contacto");
                valido = false;
            }
            if (string.IsNullOrWhiteSpace(TxtApellido.Text))
            {
                errorProvider1.SetError(TxtApellido, "Ingrese el apellido del contacto");
                valido = false;
            }
            if (string.IsNullOrWhiteSpace(TxtCargo.Text))
            {
                errorProvider1.SetError(TxtCargo, "Ingrese el cargo del contacto");
                valido = false;
            }
            if (string.IsNullOrWhiteSpace(TxtTelefono.Text))
            {
                errorProvider1.SetError(TxtTelefono, "Ingrese el teléfono del contacto");
                valido = false;
            }

            string email = TxtEmail.Text.Trim();
            if (string.IsNullOrWhiteSpace(email))
            {
                errorProvider1.SetError(TxtEmail, "Ingrese el correo electrónico");
                valido = false;
            }
            else if (!EsEmailValido(email))
            {
                errorProvider1.SetError(TxtEmail, "El correo no tiene un formato válido.\nEjemplo: correo@empresa.com");
                valido = false;
            }

            if (!valido)
            {
                MessageBox.Show("Complete los campos requeridos correctamente.",
                    "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            return valido;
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

        #region Métodos Privados

        /// <summary>
        /// Obtiene el último id_Contacto insertado para este cliente.
        /// </summary>
        private int ObtenerUltimoIdContacto()
        {
            ConexionClass cc = new ConexionClass();
            try
            {
                string sql = @"SELECT TOP 1 id_Contacto
                               FROM Contactos_Clientes
                               WHERE Cod_cliente = @cod
                               ORDER BY id_Contacto DESC";

                SqlCommand cmd = new SqlCommand(sql, cc.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@cod", _codCliente);
                cc.AbrirConexion();
                object result = cmd.ExecuteScalar();
                cc.CerraConexion();
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch
            {
                cc.CerraConexion();
                return 0;
            }
        }

        #endregion
    }
}
