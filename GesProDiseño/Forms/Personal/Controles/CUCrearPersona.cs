using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using DaoLibrary;
using GesProDiseño.Forms.Personal.Clases;

namespace GesProDiseño.Forms.Personal.Controles
{
    public partial class CUCrearPersona : UserControl
    {
        #region Eventos Públicos
        public event EventHandler PersonaCreada;
        #endregion

        #region Variables Generales
        string sentenciaSql = "";
        #endregion

        #region Instancias de Clase
        CargarControlesGenerales cg = new CargarControlesGenerales();
        SqlPersonal sqlPersonal = new SqlPersonal();
        #endregion

        #region Constructores
        public CUCrearPersona()
        {
            InitializeComponent();
        }
        #endregion

        #region Evento Controles

        #region Formulario
        private void CUCrearPersona_Load(object sender, EventArgs e)
        {
            cg.cargar_combo_general(CbProceso, "COD_PRO", "DESCRIPCION", "Procesos");
        }
        #endregion

        #region Combos
        private void CbProceso_SelectedIndexChanged(object sender, EventArgs e)
        {
            string dato = Convert.ToString(CbProceso.SelectedValue);
            if (!dato.Equals("System.Data.DataRowView"))
            {
                CargarCargos(Convert.ToInt32(CbProceso.SelectedValue));
            }
        }
        #endregion

        #region CheckBoxes
        private void ChkFechaNacimiento_CheckedChanged(object sender, EventArgs e)
        {
            DtFechaNacimiento.Enabled = ChkFechaNacimiento.Checked;
        }

        private void ChkFechaIngreso_CheckedChanged(object sender, EventArgs e)
        {
            DtFechaIngreso.Enabled = ChkFechaIngreso.Checked;
        }
        #endregion

        #region Buttons
        private void TsBtCrear_Click(object sender, EventArgs e)
        {
            if (ValidarControles() > 0)
            {
                MessageBox.Show("Debe ingresar los datos correctamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double cedula = Convert.ToDouble(TxtCedula.Text);

            if (sqlPersonal.ExisteCedula(cedula))
            {
                MessageBox.Show("La cedula ya existe en la base de datos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DateTime? fechaNacimiento = ChkFechaNacimiento.Checked ? (DateTime?)DtFechaNacimiento.Value : null;
            DateTime? fechaIngreso = ChkFechaIngreso.Checked ? (DateTime?)DtFechaIngreso.Value : null;

            bool resultado = sqlPersonal.InsertarPersona(
                TxtNombre.Text.Trim(),
                cedula,
                TxtCelular.Text.Trim(),
                TxtEps.Text.Trim(),
                TxtArp.Text.Trim(),
                TxtAfp.Text.Trim(),
                Convert.ToInt32(CbCargo.SelectedValue),
                TxtDireccion.Text.Trim(),
                TxtContacto.Text.Trim(),
                TxtTelContacto.Text.Trim(),
                TxtContacto2.Text.Trim(),
                TxtTelContacto2.Text.Trim(),
                CbEstadoCivil.Text,
                fechaNacimiento,
                CbRH.Text,
                fechaIngreso
            );

            if (resultado)
            {
                Limpiar();
                PersonaCreada?.Invoke(this, EventArgs.Empty);
            }
        }

        private void TsBtLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }
        #endregion

        #endregion

        #region Cargar Combos
        private void CargarCargos(int codProceso)
        {
            sentenciaSql = @"SELECT Cod_cargo, Descripcion FROM Cargos WHERE cod_proceso=@cod";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@cod", codProceso);
                DataSet ds = new DataSet();
                ConexionClass.AbrirConexion();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds, "Cargos");
                CbCargo.DataSource = ds.Tables[0].DefaultView;
                CbCargo.ValueMember = "Cod_cargo";
                CbCargo.DisplayMember = "Descripcion";
                CbCargo.Text = "";
            }
            catch (Exception)
            {
                ConexionClass.CerraConexion();
            }
        }
        #endregion

        #region Validar Controles
        private int ValidarControles()
        {
            errorProvider1.Clear();
            int contador = 0;

            if (CbProceso.SelectedIndex < 0 || CbProceso.Text == "")
            {
                errorProvider1.SetError(CbProceso, "Debe seleccionar un proceso");
                contador++;
            }

            if (CbCargo.SelectedIndex < 0 || CbCargo.Text == "")
            {
                errorProvider1.SetError(CbCargo, "Debe seleccionar un cargo");
                contador++;
            }

            if (TxtNombre.Text.Trim() == "")
            {
                errorProvider1.SetError(TxtNombre, "Debe ingresar apellidos y nombre");
                contador++;
            }

            if (TxtCedula.Text.Trim() == "")
            {
                errorProvider1.SetError(TxtCedula, "Debe ingresar la cedula");
                contador++;
            }
            else
            {
                double cedula;
                if (!double.TryParse(TxtCedula.Text.Trim(), out cedula))
                {
                    errorProvider1.SetError(TxtCedula, "La cedula debe ser un valor numerico");
                    contador++;
                }
            }

            return contador;
        }
        #endregion

        #region Limpiar Controles
        private void Limpiar()
        {
            CbProceso.Text = "";
            CbCargo.DataSource = null;
            CbCargo.Text = "";
            TxtNombre.Clear();
            TxtCedula.Clear();
            TxtCelular.Clear();
            TxtEps.Clear();
            TxtArp.Clear();
            TxtAfp.Clear();
            TxtDireccion.Clear();
            TxtContacto.Clear();
            TxtTelContacto.Clear();
            TxtContacto2.Clear();
            TxtTelContacto2.Clear();
            CbEstadoCivil.SelectedIndex = -1;
            CbRH.SelectedIndex = -1;
            ChkFechaNacimiento.Checked = false;
            ChkFechaIngreso.Checked = false;
            errorProvider1.Clear();
        }
        #endregion
    }
}
