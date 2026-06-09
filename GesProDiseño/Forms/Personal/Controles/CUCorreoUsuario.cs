using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;
using System.IO;
using GesProDiseño.Forms.Clientes.Controles;
using GesProDiseño.Forms.Personal.Clases;
using GesProDiseño.Forms.Inicio.Clases;
using DaoLibrary;

namespace GesProDiseño.Forms.Personal.Controles
{
    public partial class CUCorreoUsuario : UserControl
    {
        #region Variables Generales

        string sentenciaSql, estado = "";

        #endregion
        #region Instancias de Clase
        CargarControlesGenerales cg = new CargarControlesGenerales();
        #endregion

        #region Constructores
        public CUCorreoUsuario()
        {
            InitializeComponent();
        }
        #endregion


        #region Evento Controles
        #region Combo
        private void CbProceso_SelectedIndexChanged(object sender, EventArgs e)
        {
            ////CbCargo.DataSource = null;

            string dato = Convert.ToString(CbProceso.SelectedValue);
            if (!dato.Equals("System.Data.DataRowView"))
            {
                cargar_combo_general_Id(Convert.ToInt32(CbProceso.SelectedValue));
            }
            PbFotoEmpleado.Image = global::GesProDiseño.Properties.Resources.imagenNodisponible;
            limpiar();
        }
        private void CbCargo_SelectedIndexChanged(object sender, EventArgs e)
        {

            string dato = Convert.ToString(CbCargo.SelectedValue);
            if (!dato.Equals("System.Data.DataRowView"))
            {
                cargar_combo_general_Nombre(Convert.ToInt32(CbCargo.SelectedValue));
            }
            PbFotoEmpleado.Image = global::GesProDiseño.Properties.Resources.imagenNodisponible;
            limpiar1();
        }

        private void CbNombre_SelectedIndexChanged(object sender, EventArgs e)
        {
            limpiar2();
            PbFotoEmpleado.Image = global::GesProDiseño.Properties.Resources.imagenNodisponible;
            string dato = Convert.ToString(CbNombre.SelectedValue);
            if (!dato.Equals("System.Data.DataRowView"))
            {
                ConsultaDatosPersonal(Convert.ToInt32(CbNombre.SelectedValue));
                ConsultaCorreoPersonal(Convert.ToInt32(CbNombre.SelectedValue));
                ConsultaUsuarioLogin(Convert.ToInt32(CbNombre.SelectedValue));
            }

        }
        #endregion

        #region Formulario
        private void CUCorreoUsuario_Load(object sender, EventArgs e)
        {
            cg.cargar_combo_general(CbProceso, "COD_PRO", "DESCRIPCION", "Procesos");
        }
        #endregion


        #region Buttons
        private void TsBtCrear_Click(object sender, EventArgs e)
        {
            if (validarControles() > 0)
            {
                if (estado.Equals("Creado"))
                {
                    MessageBox.Show("El usuario esta creado en la base, puede actualizar los datos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    estado = "";
                }
                else
                {
                    MessageBox.Show("Debe Ingresar los datos correctamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            else
            {
                SqlSentenciaCorreo sc = new SqlSentenciaCorreo();
                sc.insertarCorreousuario(TxtEmail.Text, Convert.ToInt32(CbNombre.SelectedValue));
                if (TxtUsuario.Text != "" && TxtContraseña.Text != "" && TxtRepetirContrasea.Text != "")
                {
                    UsuarioEntity usuario = new UsuarioEntity();
                    usuario.Idusuario = Convert.ToInt32(CbNombre.SelectedValue);
                    usuario.Nombre = TxtUsuario.Text;
                    usuario.Password = TxtContraseña.Text;
                    LoginUser lg = new LoginUser();
                    usuario = lg.Insert(usuario);
                    limpiar();
                }

            }
        }


        private void TsBtLImpiar_Click(object sender, EventArgs e)
        {
            limpiar();
        }
        #endregion
        #endregion



        #region Consulta Sql
        #region Cargar Combos
        public void cargar_combo_general_Id(int cod)
        {
            sentenciaSql = @"select Cod_cargo, Descripcion FROM Cargos WHERE cod_proceso=@cod";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@cod", cod);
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
                //MessageBox.Show(e.Message.ToString(), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }


        public void cargar_combo_general_Nombre(int cod)
        {
            sentenciaSql = @"select id, Apellidos_Nombre FROM Datos_Personal WHERE CARGO=@cod";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@cod", cod);
                DataSet ds = new DataSet();
                ConexionClass.AbrirConexion();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds, "Datos_Personal");
                CbNombre.DataSource = ds.Tables[0].DefaultView;
                CbNombre.ValueMember = "id";
                CbNombre.DisplayMember = "Apellidos_Nombre";
                CbNombre.Text = "";
            }
            catch (Exception)
            {
                ConexionClass.CerraConexion();
                //MessageBox.Show(e.Message.ToString(), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }


        public void ConsultaDatosPersonal(int id)
        {
            sentenciaSql = @"select Foto from Datos_Personal WHERE id=@id";
            byte[] foto;
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@id", id);
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    if (dr["Foto"] != DBNull.Value)
                    {
                        foto = (byte[])dr[0];
                        MemoryStream ms = new MemoryStream(foto);
                        Image img = System.Drawing.Image.FromStream(ms);
                        PbFotoEmpleado.Image = img;
                    }
                    else
                    {
                        PbFotoEmpleado.Image = global::GesProDiseño.Properties.Resources.imagenNodisponible;
                    }
                }
                ConexionClass.CerraConexion();

            }
            catch (Exception)
            {
                MessageBox.Show("Error en la consulta", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ConexionClass.CerraConexion();
            }

        }


        public void ConsultaCorreoPersonal(int id)
        {
            string sentenciaSql1 = @"select id_correo, correo from Correos_Cma WHERE id=@id";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql1, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@id", id);
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    LbIdCorreo.Text = Convert.ToString(dr.GetInt32(0));
                    TxtEmail.Text = dr.GetString(1);
                }
                else
                {
                    LbIdLogin.Text = "0";
                }
                ConexionClass.CerraConexion();

            }
            catch (Exception)
            {
                MessageBox.Show("Error en la consulta", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ConexionClass.CerraConexion();
            }

        }


        public void ConsultaUsuarioLogin(int id)
        {
            string sentenciaSql1 = @"select id_user, Nomusuario from UsuariosGespro WHERE id=@id";
            ConexionClass ConexionClass = new ConexionClass();
            try
            {
                SqlCommand cmd = new SqlCommand(sentenciaSql1, ConexionClass.Conexion("Conexion1"));
                cmd.Parameters.AddWithValue("@id", id);
                ConexionClass.AbrirConexion();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    LbIdLogin.Text = Convert.ToString(dr.GetInt32(0));
                    TxtUsuario.Text = Convert.ToString(dr.GetString(1));
                }
                ConexionClass.CerraConexion();

            }
            catch (Exception)
            {
                MessageBox.Show("Error en la consulta", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ConexionClass.CerraConexion();
            }

        }


        #endregion
        #endregion



        #region ValidarControles

        public int validarControles()
        {
            errorProvider1.Clear();
            LoginUser lg = new LoginUser();
            UsuarioEntity usuario = new UsuarioEntity();
            int contador = 0;

            if (TxtEmail.Text == "")
            {
                errorProvider1.SetError(TxtEmail, "Debe Ingresar un correo");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(TxtEmail, "");
            }

            usuario.Idusuario = Convert.ToInt32(CbNombre.SelectedValue);
            if (lg.AutenticarExistenciaIdUsuario(usuario) == true)
            {
                TsBtCrear.Enabled = false;
                contador += 1;
                estado = "Creado";
            }

            if (CbNombre.Text == "")
            {
                errorProvider1.SetError(CbNombre, "Debe seleccionar un usuario");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(CbNombre, "");
            }

            CuCrearClientes cc = new CuCrearClientes();
            bool email = cc.email_bien_escrito(TxtEmail.Text);
            if (cc.email_bien_escrito(TxtEmail.Text) == false)
            {
                errorProvider1.SetError(TxtEmail, "!!la dirección de correo no es valida¡¡, Ejemplo: correo@cma.com.co");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(TxtEmail, "");
            }

            if (TxtUsuario.Text != "" || TxtContraseña.Text != "" || TxtRepetirContrasea.Text != "")
            {
                if (TxtUsuario.Text == "")
                {
                    errorProvider1.SetError(TxtUsuario, "Debe ingresar usuario");
                    contador += 1;
                }
                else
                {
                    errorProvider1.SetError(TxtUsuario, "");
                }

                usuario.Nombre = TxtUsuario.Text;
                if (lg.AutenticarExistenciaUsuario(usuario) == true)
                {
                    errorProvider1.SetError(TxtUsuario, "El usuario ya esta asignado, debe crear el login con un nombre diferente");
                    contador += 1;
                }
                else
                {
                    errorProvider1.SetError(TxtUsuario, "");
                }

                if (TxtContraseña.Text == "")
                {
                    errorProvider1.SetError(TxtContraseña, "Debe ingresar una contraseña");
                    contador += 1;
                }
                else
                {
                    errorProvider1.SetError(TxtContraseña, "");
                }

                if (TxtRepetirContrasea.Text == "")
                {
                    errorProvider1.SetError(TxtRepetirContrasea, "Debe repetir la contraseña");
                    contador += 1;
                }
                else
                {
                    errorProvider1.SetError(TxtRepetirContrasea, "");
                }

                if (!TxtRepetirContrasea.Text.Equals(TxtContraseña.Text))
                {
                    errorProvider1.SetError(TxtRepetirContrasea, "Los campos de contraseña no coinciden");
                    contador += 1;
                }
                else
                {
                    errorProvider1.SetError(TxtRepetirContrasea, "");
                }

            }
            return contador;
        }

        public int validarControlesActualizacion()
        {
            errorProvider1.Clear();
            LoginUser lg = new LoginUser();
            UsuarioEntity usuario = new UsuarioEntity();
            int contador = 0;

            if (TxtEmail.Text == "")
            {
                errorProvider1.SetError(TxtEmail, "Debe Ingresar un correo");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(TxtEmail, "");
            }

            if (CbNombre.Text == "")
            {
                errorProvider1.SetError(CbNombre, "Debe seleccionar un usuario");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(CbNombre, "");
            }

            CuCrearClientes cc = new CuCrearClientes();
            bool email = cc.email_bien_escrito(TxtEmail.Text);
            if (cc.email_bien_escrito(TxtEmail.Text) == false)
            {
                errorProvider1.SetError(TxtEmail, "!!la dirección de correo no es valida¡¡, Ejemplo: correo@cma.com.co");
                contador += 1;
            }
            else
            {
                errorProvider1.SetError(TxtEmail, "");
            }

            if (TxtUsuario.Text != "" || TxtContraseña.Text != "" || TxtRepetirContrasea.Text != "")
            {
                if (TxtUsuario.Text == "")
                {
                    errorProvider1.SetError(TxtUsuario, "Debe ingresar usuario");
                    contador += 1;
                }
                else
                {
                    errorProvider1.SetError(TxtUsuario, "");
                }

                usuario.Nombre = TxtUsuario.Text;
                usuario.Idusuario = Convert.ToInt32(Convert.ToInt32(CbNombre.SelectedValue));

                if (lg.AutenticarExistenciaUsuarioUpdate(usuario) != Convert.ToString(CbNombre.SelectedValue) && lg.AutenticarExistenciaUsuarioUpdate(usuario) != "0")
                {
                    errorProvider1.SetError(TxtUsuario, "El nombre  ya esta asignado a otro usuario , debe crearlo con un nombre diferente");
                    contador += 1;
                }
                else
                {
                    errorProvider1.SetError(TxtUsuario, "");
                }

                if (TxtContraseña.Text == "")
                {
                    errorProvider1.SetError(TxtContraseña, "Debe ingresar una contraseña");
                    contador += 1;
                }
                else
                {
                    errorProvider1.SetError(TxtContraseña, "");
                }

                if (TxtRepetirContrasea.Text == "")
                {
                    errorProvider1.SetError(TxtRepetirContrasea, "Debe repetir la contraseña");
                    contador += 1;
                }
                else
                {
                    errorProvider1.SetError(TxtRepetirContrasea, "");
                }

                if (!TxtRepetirContrasea.Text.Equals(TxtContraseña.Text))
                {
                    errorProvider1.SetError(TxtRepetirContrasea, "Los campos de contraseña no coinciden");
                    contador += 1;
                }
                else
                {
                    errorProvider1.SetError(TxtRepetirContrasea, "");
                }

            }
            return contador;
        }

        #endregion

        #region LimpiarControles

        public void limpiar()
        {
            CbCargo.Text = "";
            CbNombre.Text = "";
            CbProceso.Text = "";
            TxtEmail.Clear();
            TxtUsuario.Clear();
            TxtRepetirContrasea.Clear();
            TxtContraseña.Clear();
            LbIdLogin.Text = "0";
            TsBtCrear.Enabled = true;
            estado = "";
            PbFotoEmpleado.Image = global::GesProDiseño.Properties.Resources.imagenNodisponible;
        }

        public void limpiar1()
        {
            CbCargo.Text = "";
            CbNombre.Text = "";
            TxtEmail.Clear();
            TxtUsuario.Clear();
            PbFotoEmpleado.Image = global::GesProDiseño.Properties.Resources.imagenNodisponible;
        }


        public void limpiar2()
        {
            CbNombre.Text = "";
            TxtEmail.Text = "";
            PbFotoEmpleado.Image = global::GesProDiseño.Properties.Resources.imagenNodisponible;
        }


        #endregion

        private void TsBtActualizar_Click(object sender, EventArgs e)
        {

            if (validarControlesActualizacion() > 0)
            {
                MessageBox.Show("Debe Ingresar los datos correctamente", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                SqlSentenciaCorreo sc = new SqlSentenciaCorreo();
                sc.ActualizarCorreousuario(Convert.ToInt32(LbIdCorreo.Text), TxtEmail.Text, Convert.ToInt32(CbNombre.SelectedValue));
                if (LbIdLogin.Text == "0" && TxtUsuario.Text != "" && TxtContraseña.Text != "" && TxtRepetirContrasea.Text != "")
                {
                    UsuarioEntity usuario = new UsuarioEntity();
                    usuario.Idusuario = Convert.ToInt32(CbNombre.SelectedValue);
                    usuario.Nombre = TxtUsuario.Text;
                    usuario.Password = TxtContraseña.Text;
                    LoginUser lg = new LoginUser();
                    usuario = lg.Insert(usuario);

                }


                if (LbIdLogin.Text != "0" && TxtUsuario.Text != "" && TxtContraseña.Text != "" && TxtRepetirContrasea.Text != "")
                {
                    UsuarioEntity usuario = new UsuarioEntity();
                    usuario.Id = Convert.ToInt32(LbIdLogin.Text);
                    usuario.Idusuario = Convert.ToInt32(CbNombre.SelectedValue);
                    usuario.Nombre = TxtUsuario.Text;
                    usuario.Password = TxtContraseña.Text;
                    LoginUser lg = new LoginUser();
                    usuario = lg.Update(usuario);
                }

                limpiar();
            }
        }





    }
}
